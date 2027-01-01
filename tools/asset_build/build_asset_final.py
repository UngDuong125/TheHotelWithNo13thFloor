"""Gom asset_v01 đến asset_v05 vào asset_final/ với tên file thống nhất.

Khi một đợt sau giao lại file đã có ở đợt trước (cùng đường dẫn), bản mới thay bản cũ.

Chạy từ gốc repo:  python tools/asset_build/build_asset_final.py
Script xóa và tạo lại asset_final/ mỗi lần chạy. Không sửa các folder asset_vXX.
Mọi file nguồn phải nằm trong bảng đổi tên hoặc danh sách loại trừ, nếu không script dừng.
"""
import csv
import json
import os
import shutil
import statistics
import subprocess
import sys
from pathlib import Path

from PIL import Image, ImageChops, ImageStat

sys.stdout.reconfigure(encoding="utf-8")

ROOT = Path(__file__).resolve().parents[2]
V1 = ROOT / "asset_v01" / "Hotel_Assets_v01"
V2 = ROOT / "asset_v02"
V3 = ROOT / "asset_v03"
V4 = ROOT / "asset_v04"
V5 = ROOT / "asset_v05"
V5_ADJUSTED = V5 / "Chinh_trong_game"
OUT = ROOT / "asset_final"
SVG2PNG = Path(__file__).with_name("svg2png.mjs")

FOOT_GAP_PX = 16  # Châu và bóng khách v02 đứng cách đáy khung 16 px; Bóng Cháy được dời về cùng mốc
ALPHA_SOLID = 40  # dưới ngưỡng này coi là khói, quầng mờ, không tính là thân hình
ICON_SIZE, ICON_PAD = 128, 8

records = []  # (đích, nguồn, cách xử lý, ghi chú)
used_sources = set()


def rel(p):
    return Path(p).resolve().relative_to(ROOT).as_posix()


def dest(path):
    d = OUT / path
    if any(r[0] == path for r in records):
        sys.exit(f"Trùng tên đích: {path}")
    d.parent.mkdir(parents=True, exist_ok=True)
    return d


def copy(src, path, note=""):
    shutil.copyfile(src, dest(path))
    used_sources.add(rel(src))
    records.append((path, rel(src), "copy", note))


# ---------- Bảng đổi tên ----------

V1_BACKGROUNDS = {
    "BG02_L01_lobby": "bg_L01_lobby",
    "BG04_L02_reception": "bg_L02_reception",
    "BG06_L03_security": "bg_L03_security_room",
    "BG09_L04_elevator": "bg_L04_elevator_cabin",
    "BG11_L05_kitchen": "bg_L05_kitchen",
    "BG15_L08_storage": "bg_L08_storage_room",
    "BG16_corridor_base": "bg_corridor_base",
    "BG26_L13_office": "bg_L13_manager_office",
    "BG29_L14_rooftop": "bg_L14_rooftop",
    "BG31_L15_boiler": "bg_L15_boiler_room",
    "BG36_F13A_loop_base": "bg_F13A_corridor_loop",
    "BG38_F13B_ballroom": "bg_F13B_ballroom",
    "BG45_F13D_altar": "bg_F13D_altar",
}
V1_PORTRAITS = {
    "NPC00_chau_neutral": "portrait_NPC00_chau_neutral",
    "NPC00B_chau_child": "portrait_NPC00B_chau_child_neutral",
    "NPC01_hanh_neutral": "portrait_NPC01_hanh_neutral",
    "NPC02_bao_neutral": "portrait_NPC02_bao_neutral",
    "NPC03_tuan_neutral": "portrait_NPC03_tuan_neutral",
    "NPC04_ngo_neutral": "portrait_NPC04_ngo_neutral",
    "SP03_raincoat": "portrait_NPC05_raincoat_figure",
    "NPC06_thuha_spirit": "portrait_NPC06_thu_ha_spirit",
}
V1_ITEMS = {
    "I02_locket_closed": "I02_old_locket",
    "M01_musicbox_closed": "M01_music_box",
    "M02_pocketwatch": "M02_pocket_watch",
    "M03_ledger": "M03_ledger",
    "M04_camera": "M04_camera",
    "M05_vinyl": "M05_vinyl_record",
    "M06_lighter": "M06_gold_lighter",
    "M07_bowtie": "M07_bow_tie",
    "M08_whistle": "M08_whistle",
    "M09_scarf": "M09_wool_scarf",
    "M10_harmonica": "M10_harmonica",
    "M11_ring": "M11_wedding_ring",
    "M12_familyphoto": "M12_family_photo",
}
V3_ITEM_NAMES = {
    "I01": "staff_card", "I02": "old_locket", "I03": "flashlight", "I04": "storage_key",
    "I05": "master_key", "I06": "basement_key", "I07": "rooftop_key", "I08": "spare_fuse",
    "I09": "cassette_player", "I10": "tape_part_1", "I11": "tape_part_2", "I12": "tape_part_3",
    "I13": "photo_piece_a", "I14": "photo_piece_b", "I15": "photo_piece_c", "I16": "cabinet_key",
    "I17": "crowbar", "I18": "matchbox",
}
V1_DOCUMENTS = {
    "C05_missinglist": "clue_C05_missing_list",
    "C08_letter_thuha": "clue_C08_letter_thu_ha",
    "C18_tuan_note": "clue_C18_tuan_note",
    "M08_morse_note": "clue_M08_morse_note",
}
V1_AUDIO = {
    "am_f13_drone_loop_12s": "Ambience/am_F13_drone_loop",
    "mu_MU03_musicbox_motif_31425": "Music/mu_MU03_music_box_motif",
    "sfx_button_press": "SFX/sfx_button_press",
    "sfx_elevator_chime": "SFX/sfx_elevator_chime",
    "sfx_morse_SOS": "SFX/sfx_morse_sos",
    "sfx_morse_long": "SFX/sfx_morse_long",
    "sfx_morse_short": "SFX/sfx_morse_short",
    "sfx_musicbox_note1": "SFX/sfx_music_box_note_1",
    "sfx_musicbox_note2": "SFX/sfx_music_box_note_2",
    "sfx_musicbox_note3": "SFX/sfx_music_box_note_3",
    "sfx_musicbox_note4": "SFX/sfx_music_box_note_4",
    "sfx_musicbox_note5": "SFX/sfx_music_box_note_5",
    "sfx_radio_static": "SFX/sfx_radio_static",
    "sfx_safe_beep": "SFX/sfx_safe_beep",
    "sfx_ui_confirm": "SFX/sfx_ui_confirm",
    "sfx_ui_error": "SFX/sfx_ui_error",
    "sfx_ui_tap": "SFX/sfx_ui_tap",
}
V2_MAPS = {
    "F13A_corridor": "map_F13A_corridor_loop",
    "F13B_ballroom": "map_F13B_ballroom",
    "F13C_firedoor": "map_F13C_fire_door_hall",
    "F13C_kitchen": "map_F13C_kitchen_2004",
    "F13C_lobby": "map_F13C_lobby_2004",
    "F13D_approach": "map_F13D_lounge_approach",
    "F13D_memorial": "map_F13D_memorial",
    "L06_coldroom": "map_L06_cold_room",
    "L10_F5": "map_L10_floor5_corridor",
    "L15_boiler": "map_L15_boiler_room",
    "L15_old_corridor": "map_L15_old_corridor",
    "L15_stairs": "map_L15_sealed_stairs",
}
V2_PROPS = {
    "candle_off": "prop_candle_off", "candle_on": "prop_candle_on",
    "clock": "prop_wall_clock",
    "closet_closed": "prop_wardrobe_closed", "closet_open": "prop_wardrobe_open",
    "closet_closed_scorched": "prop_wardrobe_closed_scorched",
    "closet_open_scorched": "prop_wardrobe_open_scorched",
    "crate": "prop_crate", "crowbar": "prop_crowbar",
    "fuse_closed": "prop_fuse_box_closed", "fuse_open": "prop_fuse_box_open",
    "gate_open": "prop_stair_gate_open", "gate_welded": "prop_stair_gate_welded",
    "hatch_closed": "prop_floor_hatch_closed", "hatch_open": "prop_floor_hatch_open",
    "tape": "prop_cassette_tape", "target": "prop_crate_target_marker",
    "valve": "prop_boiler_valve",
}
V2_HUD = {
    "hide": "hud_btn_hide", "interact": "hud_btn_interact", "leave": "hud_btn_leave",
    "reset": "hud_btn_reset", "move_up": "hud_btn_move_up", "move_down": "hud_btn_move_down",
    "move_left": "hud_btn_move_left", "move_right": "hud_btn_move_right",
    "sanity_fill": "hud_sanity_bar_fill", "sanity_frame": "hud_sanity_bar_frame",
}
V2_FX = {"water": "fx_water_puddle"}  # các file FX khác chỉ thêm tiền tố fx_
V2_AUDIO = {
    "burned_step": "sfx_burned_shadow_step", "crate_slide": "sfx_crate_slide",
    "hatch_latch": "sfx_hatch_latch", "safe_return": "sfx_safe_return",
    "sanity_loss": "sfx_sanity_loss", "shoe_tile_a": "sfx_step_tile_a",
    "shoe_tile_b": "sfx_step_tile_b", "wardrobe_knock": "sfx_wardrobe_knock",
}
V2_ACTORS = {  # thư mục nguồn -> (thư mục đích, tiền tố tên khung)
    "chau_walk_down": ("Chau", "chau_walk_down"), "chau_walk_up": ("Chau", "chau_walk_up"),
    "chau_walk_left": ("Chau", "chau_walk_left"), "chau_walk_right": ("Chau", "chau_walk_right"),
    "chau_push_down": ("Chau", "chau_push_down"), "chau_push_up": ("Chau", "chau_push_up"),
    "chau_push_left": ("Chau", "chau_push_left"), "chau_push_right": ("Chau", "chau_push_right"),
    "ghost_1": ("Ghosts2004", "ghost2004_a_walk"), "ghost_2": ("Ghosts2004", "ghost2004_b_walk"),
    "ghost_3": ("Ghosts2004", "ghost2004_c_walk"),
    "burned_idle": ("BurnedShadow", "burned_shadow_idle"),
    "burned_patrol": ("BurnedShadow", "burned_shadow_patrol"),
}
PUZZLE_FOLDERS = {
    "P01": "P01_KeyBoard", "P02": "P02_FuseBox", "P03": "P03_LockerCode",
    "P04": "P04_ColdRoomCrates", "P05": "P05_TornPhoto", "P06": "P06_OfficeSafe",
    "P07": "P07_BoilerValves", "P08": "P08_CassetteTapes", "P11": "P11_Clock2004",
    "P12": "P12_RooftopSignal", "P13": "P13_Altar",
}
P06_KEY_NAMES = {"←": "backspace", "✓": "confirm"}  # file key_0..key_11 của v03 không trùng chữ số trên phím

EXCLUDED = {
    # File xem trước hoặc giấy tờ của từng đợt giao, không đưa vào game
    "asset_v01/Hotel_Assets_v01/README.md": "Ghi chú đợt v01",
    "asset_v01/Hotel_Assets_v01/index.html": "Trang duyệt asset v01",
    "asset_v01/Hotel_Assets_v01/manifest.csv": "Manifest v01, thay bằng asset_final/manifest.csv",
    "asset_v01/Hotel_Assets_v01/manifest.json": "Manifest v01",
    "asset_v01/Hotel_Assets_v01/prompts.json": "Prompt tạo ảnh v01",
    "asset_v02/README.md": "Ghi chú đợt v02, nội dung cần thiết chép vào asset_final/README.md",
    "asset_v02/manifest.csv": "Manifest v02",
    "asset_v03/README.md": "Ghi chú đợt v03, nội dung cần thiết chép vào asset_final/README.md",
    "asset_v03/manifest.csv": "Manifest v03",
    "asset_v04/Actors/SP02_burned_patrol_down.png": "Dải khung gốc, đã cắt thành burned_shadow_patrol_down_00 đến 05",
    "asset_v04/Actors/SP02_burned_patrol_up.png": "Dải khung gốc, đã cắt thành burned_shadow_patrol_up_00 đến 05",
    "asset_v05/README.md": "Ghi chú đợt v05",
    "asset_v05/manifest.csv": "Manifest v05",
    "asset_v05/Art/Backgrounds/bg_F13A_corridor_end.png": "Ảnh gốc, đã cắt thành puzzle_P09_corridor_end",
    "asset_v05/Art/Backgrounds/bg_L03_security_room_bao.png": "Ảnh gốc, đã cắt thành char_NPC02_bao_seated",
    "asset_v05/Art/Clues/clue_C05_paper_blank.png": "Giấy trống, đã ghép chữ thành clue_C05_missing_list",
    "asset_v05/Art/UI/ui_shiftlog_check.png": "Đã ghép vào ui_shiftlog_marks",
    "asset_v05/Art/UI/ui_shiftlog_star.png": "Đã ghép vào ui_shiftlog_marks",
}
EXCLUDED_SUFFIX = {"preview.jpg": "Ảnh xem trước câu đố, chỉ để tham khảo",
                   "preview.png": "Ảnh xem trước câu đố, chỉ để tham khảo"}
superseded = {}  # file nguồn bị bản mới hơn thay -> file thay nó


def newest(v3_path):
    """Trả về bản v04 nếu v04 có file cùng đường dẫn tương đối, ghi bản v03 là đã bị thay."""
    v4_path = V4 / Path(v3_path).relative_to(V3)
    if v4_path.exists():
        superseded[rel(v3_path)] = rel(v4_path)
        return v4_path
    return v3_path


V4_CLUES = {
    "cl_C01_calendar_torn": "clue_C01_calendar_torn",
    "cl_C02_blueprint": "clue_C02_blueprint",
    "cl_C03_newspaper": "clue_C03_newspaper",
    "cl_C06_khoa_diary": "clue_C06_khoa_diary",
    "cl_C07_ledger_page": "clue_C07_ledger_page",
}


# ---------- Các bước ----------

def stem_v1(name):
    return name.rsplit("_v01", 1)[0]


def build_v1():
    for f in sorted((V1 / "backgrounds").glob("*.png")):
        copy(f, f"Art/Backgrounds/{V1_BACKGROUNDS[stem_v1(f.stem)]}.png", "Nền cảnh bấm chọn và nền hội thoại")
    for f in sorted((V1 / "characters").glob("*.png")):
        copy(f, f"Art/Characters/Portraits/{V1_PORTRAITS[stem_v1(f.stem)]}.png")
    for f in sorted((V1 / "items").glob("*.png")):
        copy(f, f"Art/Items/Large/item_{V1_ITEMS[stem_v1(f.stem)]}.png", "Ảnh lớn để xem cận cảnh")
    for f in sorted((V1 / "audio").glob("*.wav")):
        copy(f, f"Audio/{V1_AUDIO[f.stem]}.wav")
    copy(V1 / "audio" / "audio_notes.json", "Data/music_box_notes.json", "Tần số và thứ tự 5 nốt nhạc hộp")


def build_svg():
    jobs = []
    for f in sorted((V1 / "ui").glob("*.svg")):
        name = f.stem
        if name.startswith("ui_elevator_"):
            _, _, num, state = name.split("_")
            name = f"ui_elevator_btn_{num}_{state}"
        elif name.startswith("ui_inventory_"):
            name = "ui_inventory_slot_" + name.removeprefix("ui_inventory_")
        jobs.append((f, f"Art/UI/{name}.png"))
    for f in sorted((V1 / "documents").glob("*.svg")):
        jobs.append((f, f"Art/Clues/{V1_DOCUMENTS[f.stem]}.png"))
    spec = []
    tmp = OUT / "_svg_tmp"
    tmp.mkdir()
    for src, path in jobs:
        text = src.read_text(encoding="utf-8")
        w = int(text.split('width="')[1].split('"')[0])
        h = int(text.split('height="')[1].split('"')[0])
        scale = 2 if max(w, h) <= 400 else 1  # nút và icon nhỏ xuất gấp đôi để nét khi phóng
        note = "Chrome headless, font Arial của Windows"
        render_src = src
        if "Georgia" in text:
            # Georgia trên Windows thiếu chữ có hai dấu (Ầ, Ẩ...), Chrome ghép dấu bị lệch
            render_src = tmp / src.name
            render_src.write_text(text.replace("Georgia,serif", "Cambria,'Times New Roman',serif"), encoding="utf-8")
            note = "Chrome headless, thay Georgia bằng Cambria để đủ dấu tiếng Việt"
        spec.append({"src": str(render_src.resolve()), "out": str(dest(path).resolve()), "w": w, "h": h, "scale": scale})
        used_sources.add(rel(src))
        records.append((path, rel(src), f"svg->png x{scale}", note))
    job_file = OUT / "_svg_jobs.json"
    job_file.write_text(json.dumps(spec, ensure_ascii=False), encoding="utf-8")
    subprocess.run(["node", str(SVG2PNG)], check=True)  # svg2png.mjs đọc đúng file job này
    print(f"svg2png: {len(spec)} file")
    job_file.unlink()
    shutil.rmtree(tmp)


def make_icon(src, path, note):
    im = Image.open(src).convert("RGBA")
    im = im.crop(im.getchannel("A").getbbox())
    box = ICON_SIZE - 2 * ICON_PAD
    im.thumbnail((box, box), Image.LANCZOS)
    canvas = Image.new("RGBA", (ICON_SIZE, ICON_SIZE), (0, 0, 0, 0))
    canvas.alpha_composite(im, ((ICON_SIZE - im.width) // 2, (ICON_SIZE - im.height) // 2))
    canvas.save(dest(path))
    used_sources.add(rel(src))
    records.append((path, rel(src), "icon 128", note))


def build_items():
    for f in sorted((V3 / "Items").glob("*.png")):
        copy(f, f"Art/Items/Icons/icon_{f.stem}_{V3_ITEM_NAMES[f.stem]}.png", "Icon túi đồ")
    for f in sorted((V1 / "items").glob("M*.png")):
        make_icon(f, f"Art/Items/Icons/icon_{V1_ITEMS[stem_v1(f.stem)]}.png", "Thu nhỏ từ ảnh lớn v01, cắt viền trong suốt")


def build_v2():
    for f in sorted((V2 / "Maps").glob("*.png")):
        copy(f, f"Art/Maps/{V2_MAPS[f.stem]}.png", "Nền map đi 4 hướng")
    for f in sorted((V2 / "Props").glob("*.png")):
        copy(f, f"Art/Props/{V2_PROPS[f.stem]}.png")
    for f in sorted((V2 / "HUD").glob("*.png")):
        copy(f, f"Art/HUD/{V2_HUD[f.stem]}.png")
    for f in sorted((V2 / "FX").glob("*.png")):
        copy(f, f"Art/FX/{V2_FX.get(f.stem, 'fx_' + f.stem)}.png")
    for f in sorted((V2 / "Signs").glob("*.png")):
        copy(f, f"Art/Signs/sign_{f.stem.replace('-', '_')}.png")
    for f in sorted((V2 / "Audio").glob("*.wav")):
        copy(f, f"Audio/SFX/{V2_AUDIO[f.stem]}.wav")
    for folder, (group, prefix) in V2_ACTORS.items():
        frames = sorted((V2 / "Actors" / folder).glob("*.png"))
        if group != "BurnedShadow":
            for f in frames:
                copy(f, f"Art/Characters/Sprites/{group}/{prefix}_{f.stem}.png")
            continue
        imgs = [Image.open(f).convert("RGBA") for f in frames]
        gaps = [im.height - im.getchannel("A").point(lambda v: 255 if v > ALPHA_SOLID else 0).getbbox()[3] for im in imgs]
        shift = round(statistics.median(gaps)) - FOOT_GAP_PX
        for f, im in zip(frames, imgs):
            # Phần bị đẩy ra khỏi khung chỉ được là khói mờ dưới chân, không được là thân hình
            lost = max(im.getchannel("A").crop((0, im.height - shift, im.width, im.height)).getdata())
            if lost > ALPHA_SOLID:
                sys.exit(f"Dời {f} sẽ cắt mất phần thân (alpha {lost})")
            moved = Image.new("RGBA", im.size, (0, 0, 0, 0))
            moved.alpha_composite(im, (0, shift))
            path = f"Art/Characters/Sprites/{group}/{prefix}_{f.stem}.png"
            moved.save(dest(path))
            used_sources.add(rel(f))
            records.append((path, rel(f), f"dời xuống {shift}px",
                            f"Chân về cách đáy 16 px như Châu, dùng chung pivot (0.5, 0.0625). Cắt khói mờ alpha <= {lost}"))


def write_layout(src_json, out_path, rename):
    data = json.loads(Path(src_json).read_text(encoding="utf-8"))
    for layer in data.get("layers", []):
        layer["file"] = rename[layer["file"]]
    sol = data.get("solution")
    if isinstance(sol, dict) and "photo" in sol:
        sol["photo"] = "../../Clues/clue_C12_staff_photo_2004.png"
    dest(out_path).write_text(json.dumps(data, ensure_ascii=False, indent=2), encoding="utf-8")
    used_sources.add(rel(src_json))
    records.append((out_path, rel(src_json), "json", "Đã đổi tên file trong layers theo tên mới"))


def build_puzzles():
    for pdir in sorted((V3 / "Puzzle").iterdir()):
        pid = pdir.name
        if (V4 / "Puzzle" / pid).exists():
            for old in pdir.iterdir():
                superseded[rel(old)] = f"asset_v04/Puzzle/{pid}/"
            pdir = V4 / "Puzzle" / pid
        folder = f"Art/Puzzles/{PUZZLE_FOLDERS[pid]}"
        layout = json.loads((pdir / "layout.json").read_text(encoding="utf-8"))
        actions = {l["file"]: l.get("action") for l in layout["layers"]}
        rename = {}
        for f in sorted(p for p in pdir.glob("*.png") if p.stem != "preview"):
            name = f.stem
            if pid == "P06" and name.startswith("key_"):
                label = actions[f.name].split(":", 1)[1]
                name = "key_" + P06_KEY_NAMES.get(label, label)
            new = f"puzzle_{pid}_{name}.png"
            rename[f.name] = new
            copy(f, f"{folder}/{new}")
        write_layout(pdir / "layout.json", f"{folder}/puzzle_{pid}_layout.json", rename)
    for f in sorted((V2 / "Puzzle").glob("*")):
        pid = f.name[:3]
        folder = f"Art/Puzzles/{PUZZLE_FOLDERS[pid]}"
        name = f.stem[4:]
        if pid == "P13" and name == "board_13":
            name = "board"
        if f.suffix == ".json":
            copy(f, f"{folder}/puzzle_{pid}_layouts.json", "Ba màn đẩy thùng, tọa độ (cột, hàng)")
        else:
            copy(f, f"{folder}/puzzle_{pid}_{name}.png")


def build_v3_rest():
    copy(V3 / "Clues" / "C12_staff_2004.png", "Art/Clues/clue_C12_staff_photo_2004.png")
    for f in map(newest, sorted((V3 / "Endings").glob("E*/*.png"))):
        e, n = f.stem.split("_")[1:]
        copy(f, f"Art/Endings/{e}/ending_{e}_{n}.png")
    names = {"mu_MU04_floor13_ab": "mu_MU04_floor13"}
    for f in sorted((V3 / "Music").glob("*.ogg")):
        stem = names.get(f.stem, f.stem.replace("mu_MU07_E", "mu_MU07_ending_E"))
        copy(f, f"Audio/Music/{stem}.ogg")
    copy(V3 / "Music" / "Nguon_nhac.txt", "Audio/Music/nguon_nhac.txt", "Ghi nguồn nhạc, đưa vào báo cáo")


def build_v4():
    for f in sorted((V4 / "Clues").glob("*.png")):
        copy(f, f"Art/Clues/{V4_CLUES[f.stem]}.png", "Vùng chữ để trống, chèn chữ trong game")
    for f in sorted((V4 / "Audio" / "P08").glob("*.ogg")):
        copy(f, f"Audio/Voice/{f.stem}.ogg", "Đoạn băng cho P08, phụ đề trong Data/puzzle_P08_tape_transcript.json")
    copy(V4 / "Audio" / "P08" / "transcript.json", "Data/puzzle_P08_tape_transcript.json",
         "Phụ đề 3 đoạn băng, mốc giây tính từ đầu file")


def build_c13():
    """C13: Cận cảnh mặt dây chuyền trong ảnh C12 đặt cạnh I02. Chữ chú thích chèn trong game."""
    path = "Art/Clues/clue_C13_locket_match.png"
    c12 = Image.open(V3 / "Clues" / "C12_staff_2004.png").convert("RGBA")
    crop = c12.crop((413, 397, 613, 597)).resize((440, 440), Image.LANCZOS)  # mặt dây chuyền của bé Châu, tâm (513, 497) trên ảnh 1125 x 750
    locket = Image.open(V1 / "items" / "I02_locket_closed_v01.png").convert("RGBA")
    locket = locket.crop(locket.getchannel("A").getbbox())
    locket.thumbnail((440, 440), Image.LANCZOS)
    canvas = Image.new("RGBA", (1024, 1024), (20, 17, 15, 255))
    gold = (184, 149, 88, 255)
    for x0 in (44, 540):
        frame = Image.new("RGBA", (448, 448), gold)
        frame.paste((33, 30, 25, 255), (3, 3, 445, 445))
        canvas.alpha_composite(frame, (x0 - 4, 284))
    canvas.alpha_composite(crop, (44, 288))
    canvas.alpha_composite(locket, (540 + (440 - locket.width) // 2, 288 + (440 - locket.height) // 2))
    canvas.save(dest(path))
    for src in (V3 / "Clues" / "C12_staff_2004.png", V1 / "items" / "I02_locket_closed_v01.png"):
        used_sources.add(rel(src))
    records.append((path, "asset_v03/Clues/C12_staff_2004.png + asset_v01/Hotel_Assets_v01/items/I02_locket_closed_v01.png",
                    "ghép", "Trái: cắt từ C12. Phải: I02"))


def replace(src, path, note):
    """Như copy, nhưng được thay file đã có từ bước trước."""
    for old in [x for x in records if x[0] == path]:
        records.remove(old)
        if old[1] in used_sources:
            superseded[old[1]] = rel(src)
    copy(src, path, note)


def build_v5():
    """v05 xếp thư mục và đặt tên sẵn như asset_final. Bản trong Chinh_trong_game thay bản gốc cùng đường dẫn."""
    for f in sorted(p for p in V5.rglob("*") if p.is_file()):
        if V5_ADJUSTED not in f.parents and rel(f) not in EXCLUDED:
            replace(f, f.relative_to(V5).as_posix(), "")
    for f in sorted(p for p in V5_ADJUSTED.rglob("*") if p.is_file()):
        replace(f, f.relative_to(V5_ADJUSTED).as_posix(), "Bản đã chỉnh khi gắn vào game")


# ---------- Kiểm tra ----------

def verify():
    problems = []
    sources = set()
    for base in (V1, V2, V3, V4, V5):
        for p in base.rglob("*"):
            if p.is_file():
                sources.add(rel(p))
    for s in sorted(sources - used_sources):
        if s in EXCLUDED or s in superseded or any(s.endswith(k) for k in EXCLUDED_SUFFIX):
            continue
        problems.append(f"File nguồn chưa được xử lý: {s}")
    for path, *_ in records:
        p = OUT / path
        if not p.exists():
            problems.append(f"Thiếu file đích: {path}")
        elif p.suffix == ".png":
            im = Image.open(p)
            im.load()
            if im.mode == "RGBA" and im.getchannel("A").getbbox() is None:
                problems.append(f"Ảnh trống: {path}")
    for lay in OUT.glob("Art/Puzzles/*/puzzle_*_layout.json"):
        data = json.loads(lay.read_text(encoding="utf-8"))
        for layer in data["layers"]:
            if not (lay.parent / layer["file"]).exists():
                problems.append(f"{lay.name} trỏ tới file không có: {layer['file']}")
        sol = data.get("solution")
        if isinstance(sol, dict) and "photo" in sol:
            photo = Image.open((lay.parent / sol["photo"]).resolve()).convert("RGB")
            xs = [l["snap_xy"] for l in data["layers"]]
            ox, oy = min(x for x, _ in xs), min(y for _, y in xs)
            canvas = Image.new("RGBA", photo.size, (255, 0, 255, 255))
            for l in data["layers"]:
                canvas.alpha_composite(Image.open(lay.parent / l["file"]).convert("RGBA"), (l["snap_xy"][0] - ox, l["snap_xy"][1] - oy))
            diff = ImageStat.Stat(ImageChops.difference(canvas.convert("RGB"), photo)).mean
            if max(diff) > 0:
                problems.append(f"P05 ghép không khớp C12: {diff}")
    for f in OUT.glob("Art/Characters/Sprites/*/*.png"):
        a = Image.open(f).getchannel("A").point(lambda v: 255 if v > ALPHA_SOLID else 0)
        gap = a.height - a.getbbox()[3]
        if not FOOT_GAP_PX - 3 <= gap <= FOOT_GAP_PX + 3:
            problems.append(f"Chân không ở mốc {FOOT_GAP_PX} px: {f.name} cách đáy {gap} px")
    return problems


def write_manifest():
    with open(OUT / "manifest.csv", "w", newline="", encoding="utf-8-sig") as fh:
        w = csv.writer(fh)
        w.writerow(["path", "source", "process", "width", "height", "bytes", "note"])
        for path, src, how, note in sorted(records):
            p = OUT / path
            wd = ht = ""
            if p.suffix == ".png":
                wd, ht = Image.open(p).size
            w.writerow([path, src, how, wd, ht, p.stat().st_size, note])


def main():
    if OUT.exists():
        shutil.rmtree(OUT)
    OUT.mkdir()
    build_v1()
    build_svg()
    build_items()
    build_v2()
    build_puzzles()
    build_v3_rest()
    build_v4()
    build_c13()
    build_v5()
    shutil.copyfile(Path(__file__).with_name("asset_final_README.md"), OUT / "README.md")
    write_manifest()
    problems = verify()
    print(f"asset_final: {len(records)} file")
    for old_src, new_src in sorted(superseded.items()):
        print(f"Đã thay: {old_src} -> {new_src}")
    for p in problems:
        print("LỖI:", p)
    sys.exit(1 if problems else 0)


if __name__ == "__main__":
    main()
