// Xuất SVG ra PNG nền trong suốt bằng Chrome headless (máy không có cairosvg, Inkscape).
// Do build_asset_final.py gọi, không nhận tham số. Danh sách việc đọc từ asset_final/_svg_jobs.json: [{ "src": "<đường dẫn tuyệt đối .svg>", "out": "<.png>", "w": 360, "h": 80, "scale": 2 }]
import { spawn } from 'node:child_process';
import { readFileSync, writeFileSync, mkdirSync, mkdtempSync, rmSync } from 'node:fs';
import { dirname, join, resolve, sep } from 'node:path';
import { tmpdir } from 'node:os';
import { fileURLToPath, pathToFileURL } from 'node:url';

const CHROME = process.env.CHROME_PATH || 'C:/Program Files/Google/Chrome/Application/chrome.exe';
const PORT = 9334;
const REPO = resolve(dirname(fileURLToPath(import.meta.url)), '..', '..');

// Chỉ đọc và ghi trong repo, để một đường dẫn sai trong jobs.json không ghi đè file ở nơi khác
function insideRepo(p) {
  const full = resolve(p);
  if (!full.toLowerCase().startsWith((REPO + sep).toLowerCase())) {
    console.error('svg2png: Đường dẫn nằm ngoài repo, dừng.');
    process.exit(2);
  }
  return full;
}

const JOB_FILE = join(REPO, 'asset_final', '_svg_jobs.json');
const jobs = JSON.parse(readFileSync(JOB_FILE, 'utf8')).map(j => ({
  ...j, src: insideRepo(j.src), out: insideRepo(j.out),
}));
const profile = mkdtempSync(join(tmpdir(), 'svg2png-'));
const chrome = spawn(CHROME, ['--headless=new', `--remote-debugging-port=${PORT}`, `--user-data-dir=${profile}`,
  '--hide-scrollbars', '--force-color-profile=srgb', 'about:blank'], { stdio: 'ignore' });
const sleep = ms => new Promise(r => setTimeout(r, ms));

let ws, id = 0;
const pending = new Map();
const waiters = [];
const send = (method, params = {}) => new Promise(res => { const i = ++id; pending.set(i, res); ws.send(JSON.stringify({ id: i, method, params })); });
const once = name => new Promise(res => waiters.push({ name, res }));

async function connect() {
  for (let i = 0; i < 40; i++) {
    try {
      const list = await (await fetch(`http://127.0.0.1:${PORT}/json`)).json();
      const page = list.find(t => t.type === 'page');
      if (page) return page.webSocketDebuggerUrl;
    } catch {}
    await sleep(250);
  }
  throw new Error('Không kết nối được Chrome');
}

let failed = 0;
try {
  ws = new WebSocket(await connect());
  await new Promise(r => (ws.onopen = r));
  ws.onmessage = m => {
    const d = JSON.parse(m.data);
    if (d.id && pending.has(d.id)) { pending.get(d.id)(d); pending.delete(d.id); }
    if (d.method) for (let i = waiters.length - 1; i >= 0; i--) if (waiters[i].name === d.method) { waiters[i].res(d); waiters.splice(i, 1); }
  };
  await send('Page.enable');
  await send('Emulation.setDefaultBackgroundColorOverride', { color: { r: 0, g: 0, b: 0, a: 0 } });
  for (const j of jobs) {
    await send('Emulation.setDeviceMetricsOverride', { width: j.w, height: j.h, deviceScaleFactor: j.scale, mobile: false });
    const loaded = once('Page.loadEventFired');
    await send('Page.navigate', { url: pathToFileURL(j.src).href });
    await Promise.race([loaded, sleep(5000)]);
    await sleep(80);
    const r = await send('Page.captureScreenshot', { format: 'png', clip: { x: 0, y: 0, width: j.w, height: j.h, scale: 1 } });
    // Không in đường dẫn hay nội dung lỗi ra log. Script Python kiểm tra file đích nào bị thiếu.
    if (!r.result?.data) { failed++; continue; }
    mkdirSync(dirname(j.out), { recursive: true });
    writeFileSync(j.out, Buffer.from(r.result.data, 'base64'));
  }
} finally {
  try { await send('Browser.close'); } catch {}
  await sleep(300);
  chrome.kill();
  try { rmSync(profile, { recursive: true, force: true }); } catch {}
}
process.exit(failed ? 1 : 0);
