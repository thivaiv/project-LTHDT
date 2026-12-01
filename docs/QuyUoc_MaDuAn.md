# Quy Ước Mã & Ký Hiệu Dự Án HRM

Tài liệu này tổng hợp các quy ước đặt mã định danh, trạng thái và định dạng dữ liệu dùng chung cho cả 2 phân hệ (TV 1 và TV 2) để đảm bảo tính đồng nhất toàn hệ thống.

---

## 1. Quy Ước Tiền Tố Mã Thực Thể (Entity ID)

| Tiền Tố | Đối Tượng Áp Dụng | Cấu Trúc Chuẩn | Ví Dụ Thực Tế | Phân Hệ |
| :---: | :--- | :--- | :--- | :---: |
| **`NV-`** | Nhân viên (`Employee`) | `NV-XXX` (3 chữ số, theo BR01) | `NV-001`, `NV-002` | TV 1 |
| **`HD-`** | Hợp đồng (`Contract`) | `HD-XXX` | `HD-001`, `HD-002` | TV 1 |
| **`S-`** | Ca làm việc (`Shift`) | `S1`, `S2`... | `S1` (ca ngày), `S2` (ca đêm) | TV 2 |
| **`ATT-`** | Bản ghi chấm công (`AttendanceRecord`) | `ATT-{MaNV}-{yyyyMMdd}` | `ATT-NV-001-20261130` | TV 2 |
| **`LR-`** | Đơn xin nghỉ phép (`LeaveRequest`) | `LR-{MaNV}-{STT}` | `LR-NV-001-001` | TV 2 |
| **`PS-`** | Phiếu lương (`Payslip`) | `PS-{MaNV}-{MMyyyy}` | `PS-NV-001-112026` | TV 2 |
| **`PR-`** | Báo cáo lương tháng (`PayrollReport`) | `PR-{MMyyyy}` | `PR-112026` | TV 2 |
| *(Viết tắt)* | Phòng ban (`Department`) | Chữ in hoa ngắn gọn | `IT`, `HR`, `ACC` | TV 1 |

---

## 2. Quy Ước Loại & Trạng Thái Nghiệp Vụ

| Nhóm | Giá Trị Chuẩn | Ý Nghĩa |
| :--- | :--- | :--- |
| **Loại nghỉ phép (`LeaveType`)** | `ANNUAL` | Nghỉ phép năm (hưởng nguyên lương, tối đa 12 ngày/năm - BR04). |
| | `SICK` | Nghỉ ốm. |
| | `UNPAID` | Nghỉ ko lương. |
| **Trạng thái đơn nghỉ (`LeaveStatus`)** | `Pending` | Đang chờ quản lý xét duyệt. |
| | `Approved` | Đã đc phê duyệt. |
| | `Rejected` | Bị từ chối. |
| **Trạng thái sổ lương (`PayrollReport.Status`)** | `DRAFT` | Bản nháp, vẫn đc phép chấm công và sửa dữ liệu. |
| | `LOCKED` | Đã khóa sổ, chặn mọi thao tác chỉnh sửa trong tháng (BR08). |

---

## 3. Quy Ước Định Dạng Dữ Liệu

- **Ngày (`DateOnly`):** Nhập/xuất theo chuẩn `dd/MM/yyyy` (vd: `01/12/2026`).
- **Giờ (`TimeOnly`):** Nhập/xuất theo chuẩn 24 giờ `HH:mm` (vd: `08:30`, `17:30`).
- **Kỳ lương (`MonthYear`):** Định dạng chuỗi `MM/yyyy` (vd: `11/2026`).
- **Tiền tệ:** Toàn bộ dùng kiểu `decimal`, đơn vị tính là `VND`.
