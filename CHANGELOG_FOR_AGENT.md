# Antigravity Session Changelog — Đồng bộ Docs & Diagrams (HRM Solution)

> **Ngày cập nhật:** 19/12/2026  
> **Phạm vi:** Đồng bộ toàn bộ tài liệu (`.md`, `.docx`) và sơ đồ (`.drawio`, `.svg`, `.png`) khớp 100% với mã nguồn C# (.NET 8.0) mới nhất trên nhánh `main`.

---

## 1. Tóm tắt thay đổi trong mã nguồn đã dùng làm chuẩn (Ground Truth)

1. **Kiến trúc 3 menu giao diện (`Program.cs`):**
   - `1. Phân hệ Nhân sự (HR Admin)` -> `HRMenu` (10 chức năng, bổ sung mục `10. Hiển thị danh sách phòng ban`, helper `PrintQuickDepartments()` & `SelectEmployeeId()` chọn theo STT/mã NV).
   - `2. Cổng Nhân viên (Employee / Self-Service)` -> **`EmployeeMenu`** *(file mới `HRM.ConsoleApp/UI/EmployeeMenu.cs`)*: nhân viên đang hoạt động (`IsActive == true`) tự quét thẻ `Check-in`, `Check-out`, xem lịch sử công cá nhân, nộp & theo dõi đơn nghỉ phép.
   - `3. Phân hệ Tiền lương (Accountant / Manager)` -> `PayrollMenu` (6 chức năng gọn: `1. Đồng bộ dữ liệu máy chấm công (Import swipe_logs.csv)`, `2. Xem lịch sử công`, `3. Duyệt/từ chối đơn nghỉ phép`, `4. Tính bảng lương tháng`, `5. Khóa sổ bảng lương`, `6. Xem và in phiếu lương`).
2. **4 Tác nhân (Actors):** `HR Staff` (`HRMenu`), `Employee` (`EmployeeMenu`), `Manager` (`HRMenu`, `PayrollMenu`), `Payroll / Accountant` (`PayrollMenu`).
3. **`AttendanceRecord.cs`:**
   - Đổi `CheckOut` sang nullable **`TimeOnly?`**, bổ sung constructor chỉ nhận `CheckIn` (`CheckOut = null`, `ActualHours = 0`, `OtHours = 0`).
   - Thêm hàm **`RecordCheckOut(TimeOnly checkOut)`**: gọi `CalculateWorkHours()` và tự rollback `CheckOut = previousCheckOut` nếu vi phạm `BR03` (`AttendanceViolationException`).
4. **`IPayrollService.cs` & `PayrollService.cs`:**
   - Thêm record **`SwipeImportResult(int Imported, int Skipped, List<string> Errors)`**.
   - Thêm 4 phương thức: `CheckIn(...)`, `CheckOut(...)`, `GenerateSampleSwipeLogs(...)` (tạo `./Data/swipe_logs.csv`), và `ImportSwipeLogs(string filePath)` (xử lý idempotent, gom lỗi từng dòng).
5. **Kiểm thử tự động (`HRM.Tests`):** Tăng từ `20` lên **`26` unit tests** (`TC01`–`TC10` ở `EmployeeServiceTests.cs`, `TC11`–`TC26` ở `PayrollServiceTests.cs`, thêm 6 ca `TC21`–`TC26` kiểm thử quét thẻ & import CSV).
6. **File đóng gói:** `publish/HRM.ConsoleApp.exe` (~`64.45 MB` / `67,576,441` bytes).

---

## 2. Danh sách các file đã sửa / tạo mới

### A. Tài liệu Markdown & Word
| File | Thay đổi chính |
| :--- | :--- |
| `README.md` | Cập nhật 3 menu UI (thêm `EmployeeMenu.cs`), `26` unit tests (`TC01`–`TC26`), `SwipeImportResult`, `./Data/swipe_logs.csv`, kịch bản demo 5 bước mới; bỏ tham chiếu các file cũ đã xóa (`ai_prompts.md`, `HRM_Slide_Deck_Pro_17Slides.html`, `QuyUoc_ThongNhat_2TV.pdf`). |
| `docs/BaoCao_HRM_NoiDung.md` | Đồng bộ toàn bộ báo cáo bản Markdown: 4 tác nhân, 3 menu UI, `AttendanceRecord.CheckOut?` & `RecordCheckOut()`, `ImportSwipeLogs`, bảng kiểm thử `TC01`–`TC26`, kích thước `.exe` `64.45 MB`, và cập nhật lại đường dẫn chèn ảnh trỏ tới `docs/diagrams/*.png`. |
| `docs/BaoCao_HRM.docx` | Chỉnh sửa trực tiếp XML & media (giữ nguyên toàn bộ style/font/layout Word): cập nhật văn bản (`26/26 Passed`, 4 tác nhân, 3 menu, `64.45 MB`), thêm hàng tác nhân `Employee` vào Bảng 1.1, cập nhật UC05/UC06, `Program.cs`, `AttendanceRecord`, thêm 6 dòng `TC21`–`TC26` vào Bảng 4.1, và thay mới 6 ảnh sơ đồ nhúng bên trong (`image1`, `image2`, `image3`, `image5`, `image6`, `image9`) kèm hiệu chỉnh tỷ lệ khung hình chuẩn. |
| `docs/Slide_Content_HRM.md` | Đồng bộ 4 tác nhân, 3 menu, toàn bộ khối Mermaid (Use Case, Sequence chấm công/nghỉ phép, Kiến trúc 3 tầng, UML Class Entities & Services) và mốc `26/26 Passed`. |
| `docs/diagrams/README_DanhSach_Hinh.md` | Cập nhật danh sách 6 sơ đồ SVG vector, mô tả `SD3` mới (`CheckIn`/`CheckOut` & `ImportSwipeLogs`) và mốc `26/26 Passed`. |
| `ANTIGRAVITY_CHANGELOG.md` | *(Tạo mới)* Nhật ký bàn giao cho các phiên Antigravity tiếp theo. |

### B. Sơ đồ (`.drawio`, `.svg`, `.png`)
| File | Thay đổi chính |
| :--- | :--- |
| `docs/diagrams/OOP_UMLdiagram.drawio` | Cập nhật class `AttendanceRecord`: `- TimeOnly? CheckOut`, thêm `+ RecordCheckOut(TimeOnly): void`, sửa kiểu trả về `+ CalculateWorkHours(): void`. |
| `docs/diagrams/SequenceDiagrams_HRM.drawio` | Cập nhật sơ đồ tuần tự `SD3` (cả `mermaidData` lẫn các `<UserObject>` hiển thị) sang `EmployeeMenu / PayrollMenu`, `CheckIn / CheckOut / ImportSwipeLogs`, `FindActiveEmployeeForSwipe`, `RecordCheckOut`. |
| `docs/diagrams/svg/01_Hinh_1_1_UseCase_UML.svg` & `.png` | Thêm tác nhân thứ 4 `Employee` (`EmployeeMenu`) nối `UC05`/`UC06`; cập nhật `UC05` (`CheckIn/Out • Import CSV • OT max 4h`) và `UC04` (`JSON/CSV`). |
| `docs/diagrams/svg/02_Hinh_2_1_KienTruc_3Tang.svg` & `.png` | Thêm `EmployeeMenu` ở Tầng 1 UI, cập nhật `./Data/*.json / .csv`, cập nhật badge `HRM.Tests` thành `26 / 26 Passed (TC01 – TC26)`. |
| `docs/diagrams/svg/03a_Hinh_2_2a_UML_Class_Entities.svg` & `.png` | Cập nhật `AttendanceRecord` (`+TimeOnly? CheckOut`, `+RecordCheckOut(TimeOnly) : void`). |
| `docs/diagrams/svg/03b_Hinh_2_2b_UML_Class_Services_Patterns.svg` & `.png` | Bổ sung `CheckIn / CheckOut(...)` và `ImportSwipeLogs(string) : SwipeImportResult` vào `IPayrollService`. |
| `docs/diagrams/svg/03_Hinh_2_2_UML_Class_Full.svg` & `.png` | Đồng bộ `AttendanceRecord`, `IPayrollService` và `PayrollService` trong sơ đồ tổng thể. |
| `docs/diagrams/svg/06_Hinh_2_6_Sequence_3_ChamCong.svg` & `.png` | *(Tạo mới SVG & render PNG `2x`)* Vẽ lại toàn bộ luồng `SD3` gồm Luồng A (`EmployeeMenu`: `CheckIn` -> `CheckOut` -> `RecordCheckOut` / rollback `BR03`) và Luồng B (`PayrollMenu`: `ImportSwipeLogs` / `swipe_logs.csv` idempotent). |

---

## 3. Ghi chú kỹ thuật cho các phiên Antigravity sau

- **Cách render lại `.png` từ `.svg`:** Các file `.svg` trong `docs/diagrams/svg/` được render sang `.png` nền trắng (`2x` cho hình <= `2400px`, `1.5x` cho `03_Hinh_2_2_UML_Class_Full`) bằng Chrome/Edge headless (`--headless=new --force-device-scale-factor=2 --screenshot=...`).
- **Ánh xạ ảnh nhúng trong `docs/BaoCao_HRM.docx` (`word/media/`):**
  - `image1.png` = Hình 1.1 (Use Case) | `image2.png` = Hình 2.1 (Kiến trúc 3 tầng) | `image3.png` = Hình 2.2 (UML Full)
  - `image4.png` = Hình 2.2a (HR Entities — chưa đổi) | `image5.png` = Hình 2.2b (Payroll Entities — crop `2x` từ `03_Hinh_2_2_UML_Class_Full.svg`) | `image6.png` = Hình 2.2c (Services & Patterns)
  - `image7.png` = Hình 2.3 (SD1) | `image8.png` = Hình 2.4 (SD2) | `image9.png` = Hình 2.5 (SD3 Chấm công — đã thay mới) | `image10.png` = Hình 2.6 (SD4).
- **Việc thủ công còn lại (nếu nộp báo cáo bản cuối):** Chụp mới ảnh màn hình Chương 4 (`dotnet test` hiển thị `26/26 Passed` và demo `EmployeeMenu` / `PayrollMenu`) để chèn vào Word; mở `BaoCao_HRM.docx` trong Word và bấm **Update Field** trên Mục lục (TOC) nếu số trang dịch chuyển sau khi thêm 6 dòng `TC21`–`TC26`.

---

## Cập nhật sơ đồ đen trắng draw.io & đối chiếu BaoCao_HRM (2026-12-19)
- Đổi tên `ANTIGRAVITY_CHANGELOG.md` → `CHANGELOG_FOR_AGENT.md`.
- Sửa `docs/diagrams/OOP_UMLdiagram.drawio`: sửa 4 lỗi chính tả (`Deactivate`, `BonusResponsibility`, `- string ManagerId`, `0..*`), giữ nguyên `Person (Abstract Class)`.
- Sửa `docs/diagrams/SequenceDiagrams_HRM.drawio`: tắt toàn bộ 31 `shadow=1` → `shadow=0`, cập nhật nhãn trả về bước 13–15 của SD3 (`AttendanceRecord / SwipeImportResult`, `Hiển thị giờ làm, OT, đi muộn / Kết quả CSV`).
- Tạo mới `docs/diagrams/HRM_Diagrams_BW.drawio` (5 tab thuần đen trắng: Hình 1.1 Use Case 4 tác nhân, Hình 2.1 Kiến trúc 3 lớp khớp 2 project `HRM.ConsoleApp` + `HRM.Tests`, Hình 2.2a/2.2b/2.2c).
- Thay toàn bộ 10 ảnh đen trắng vào `docs/BaoCao_HRM_BW.docx` (đúng tỷ lệ khung hình, sửa lỗi viết tắt `?c` → `???c`, kiểm tra ZIP/XML hợp lệ; chờ đóng Word để ghi đè sang `docs/BaoCao_HRM.docx`).
