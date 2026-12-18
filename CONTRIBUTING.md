# Quy định làm việc với Git

## 1. Định dạng commit message

Repo dùng chuẩn [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/), phần mô tả viết bằng tiếng Việt.

```
<type>(<scope>): <mô tả ngắn>

<thân: giải thích vì sao thay đổi, không bắt buộc>

<chân: tham chiếu issue hoặc BREAKING CHANGE, không bắt buộc>
```

### Dòng tiêu đề

- Tối đa khoảng 72 ký tự.
- Mô tả bắt đầu bằng động từ, viết thường chữ đầu, không có dấu chấm cuối câu. Ví dụ: `thêm`, `sửa`, `bỏ`, `cập nhật`, `đổi tên`.
- Mỗi commit chỉ làm một việc. Nếu tiêu đề cần chữ "và" cho hai việc không liên quan, hãy tách thành hai commit.
- `(scope)` không bắt buộc, nhưng nên có.

### Thân commit

- Cách dòng tiêu đề một dòng trống.
- Ngắt dòng khoảng 72 ký tự.
- Giải thích **vì sao** thay đổi. Phần thay đổi **cái gì** đã có trong diff.
- Có thể liệt kê bằng gạch đầu dòng `- `.

### Type

| Type | Dùng khi |
|---|---|
| `feat` | Thêm tính năng gameplay, hệ thống mới, hoặc nội dung mới (asset, cảnh, câu đố) |
| `fix` | Sửa lỗi |
| `docs` | Thêm hoặc sửa tài liệu (`docs/`, README, proposal) |
| `refactor` | Sửa cấu trúc code, không đổi hành vi |
| `perf` | Tối ưu hiệu năng |
| `test` | Thêm hoặc sửa test, test case QA |
| `build` | Cấu hình build Android/Windows, package, Unity settings |
| `ci` | Cấu hình CI (GitHub Actions...) |
| `chore` | Việc vặt không thuộc các loại trên (cấu hình Git, `.gitignore`, dọn file) |
| `revert` | Hoàn tác một commit trước |

### Scope gợi ý

| Scope | Phạm vi |
|---|---|
| `docs` | Tài liệu thiết kế trong `docs/` |
| `proposal` | Proposal nộp môn học |
| `assets` | Asset hình ảnh, UI, âm thanh |
| `story` | Cốt truyện, nhân vật, hội thoại (ink) |
| `puzzle` | Câu đố P01 đến P13 |
| `f13` | Tầng 13 và thanh Tỉnh táo |
| `ui` | Giao diện, HUD, menu |
| `audio` | Nhạc, SFX, mix |
| `save` | Lưu và tải game |
| `git` | Cấu hình Git, Git LFS |

Có thể thêm scope mới khi cần, miễn là ngắn và nhất quán.

### Ví dụ

```
feat(assets): thêm bộ asset duyệt v01
```

```
chore(git): cấu hình Git LFS và bỏ qua file nén

Theo dõi PNG, WAV, PSD bằng Git LFS để lịch sử repo không phình to
khi asset được chỉnh sửa qua nhiều phiên bản.
```

```
fix(puzzle): sửa P06 nhận sai mật mã khi nhập số 0 đầu
```

```
docs(proposal): thêm sơ đồ vòng lặp chơi và tiến trình 5 ca
```

## 2. Nhánh

- `main`: Bản ổn định. Không push thẳng lên `main`. Mọi thay đổi vào qua Pull Request, cần ít nhất 1 người review.
- `core/<mô-tả-ngắn>`: Phần chung cho mọi ca (hệ thống, khung, lưu game). Ví dụ `core/so-ca`.
- `ca/<số>-<mô-tả-ngắn>`: Nội dung một ca, gồm phòng, thoại, nhiệm vụ, câu đố và tầng 13 của ca đó. Ví dụ `ca/2-f13a`.
- `docs/<mô-tả-ngắn>`, `fix/<mô-tả-ngắn>`: Tài liệu và sửa lỗi.
- Mọi nhánh tách từ `main` mới nhất và gộp lại vào `main`.
- `dev`: Không dùng nữa, chỉ giữ để xem lịch sử PR #2 đến #13.

## 3. Review PR

Ai làm phần nào thì mở PR phần đó và gắn người còn lại làm reviewer. Review là chơi thử trong Unity, không chỉ đọc code.

1. Người làm mở PR. Mô tả PR có mục "Cách chơi thử": Mở scene nào, làm theo các bước nào, thấy gì là đúng.
2. Người review lấy nhánh về, chơi thử theo mô tả, góp ý bằng comment trên PR và chọn Request changes.
3. Người làm sửa, push thêm commit vào cùng nhánh, rồi báo người review.
4. Người review chơi lại. Còn lỗi thì quay lại bước 2. Ổn thì Approve và merge vào `main`.

## 4. File lớn và Git LFS

- `*.png`, `*.wav`, `*.psd` được Git LFS theo dõi (xem `.gitattributes`). Cài `git lfs install` trước khi clone.
- Khi thêm loại file nhị phân lớn mới (ví dụ `*.ogg`, `*.mp4`), thêm vào Git LFS **trước** khi commit file đó: `git lfs track "*.ogg"`.
- Không commit file `*.zip` trùng nội dung với thư mục asset; chia sẻ qua Release hoặc Drive.
- Không commit file tạm của Office (`~$*.docx`).

## 5. Đặt tên

- Đặt tên file, asset, nhánh theo ID trong tài liệu (P06, C09, BG02...). Xem quy ước ID ở [docs/00_README.md](docs/00_README.md).
- Đổi ID phải báo cả nhóm và cập nhật tài liệu liên quan trong cùng commit.
