# Tài liệu Minh chứng Sử dụng AI có Trách nhiệm

Tài liệu này tổng hợp quá trình nhóm sử dụng công cụ AI hỗ trợ trong suốt quá trình thực hiện đồ án **HRM Solution (.NET 8.0)**, đảm bảo minh bạch, kiểm soát chất lượng mã nguồn và tự chủ kiến thức khi bảo vệ.

## 1. Phạm vi & nguyên tắc sử dụng AI

1. **Tự chủ thiết kế:** Nhóm tự phân tích yêu cầu đề bài OOP, tự chia 2 phân hệ cho TV1 và TV2, chốt cấu trúc 3 tầng, quy ước đặt mã ([QuyUoc_MaDuAn.md](QuyUoc_MaDuAn.md)) và các quy tắc nghiệp vụ `BR01`–`BR08` trước khi triển khai.
2. **AI đóng vai trò hỗ trợ kỹ thuật:** Dùng AI để gợi ý cấu trúc mẫu cho Design Patterns (`Singleton`, `Factory`, `Strategy`), giải thích các cú pháp C# mới (`??`, LINQ, `System.Text.Json`), hỗ trợ viết khung unit test xUnit và rà soát lỗi biên dịch / xung đột khi tích hợp nhánh giữa 2 thành viên.
3. **Kiểm tra & kiểm chứng bắt buộc:** Mọi đoạn code có sự hỗ trợ của AI đều đc thành viên đọc hiểu từng dòng, chỉnh sửa lại comment/thông báo cho sát nghiệp vụ, tự chạy thử qua CLI và kiểm chứng lại bằng 20 unit test (`TC01`–`TC20`).

## 2. Nhật ký các nhóm Prompt tiêu biểu & kết quả kiểm chứng

| Giai đoạn | Mục tiêu hỏi AI | Kết quả áp dụng & cách nhóm kiểm chứng lại |
| :--- | :--- | :--- |
| **1. Khởi tạo & cấu hình** | Thiết kế `AppConfig` và `DataContext` theo Singleton để đọc/ghi JSON bằng đường dẫn tương đối `./Data/`. | Đã kiểm chứng App chạy tạo đúng thư mục `./Data/` trên máy, tự nạp lại dữ liệu mẫu `NV-001`–`NV-004` sau khi tắt và mở lại ứng dụng. |
| **2. Áp dụng Design Patterns** | Triển khai `EmployeeFactory` và tách `ISalaryStrategy` thành 3 chiến lược tính lương (`FullTime`, `PartTime`, `Contract`). | Thành viên tự kiểm tra công thức bảo hiểm `10.5%`, thuế `10%`, trần OT `4h`/ngày và giải thích rõ từng toán tử (như `??`, ép kiểu) trong source code. |
| **3. Tích hợp & xử lý lỗi (.NET / Git)** | Rà soát lỗi lệch Target Framework giữa `net10.0` và `net8.0`, đồng bộ chữ ký hàm giữa `HRMenu`/`PayrollMenu` và các Service của TV1 & TV2 khi merge vào `main`. | Đã thống nhất toàn solution về `net8.0`, xử lý xung đột Git, chạy `dotnet build` ko còn lỗi và hợp nhất flow chạy chung tại `Program.cs`. |
| **4. Kiểm thử tự động (xUnit)** | Xây dựng bộ unit test phủ các ca nghiệp vụ HR (`TC01`–`TC10`) và Payroll (`TC11`–`TC20`), đặc biệt là test ném Exception (`PayrollLockedException`, `AttendanceViolationException`, `InvalidEmployeeDataException`). | Chạy lệnh `dotnet test --nologo` thu đc kết quả **20/20 Passed (0 Failed, 0 Skipped)**. |
| **5. Đóng gói sản phẩm** | Hướng dẫn lệnh `dotnet publish` đóng gói bản single-file `.exe` (win-x64) ngoài thư mục Git để nộp và demo. | Đã test chạy trực tiếp file `HRM.ConsoleApp.exe`, ứng dụng khởi tạo `./Data/` và thoát sạch vs exit code `0`. |

## 3. Cam kết khi bảo vệ đồ án

- Cả 2 thành viên đều nắm rõ luồng chạy từ `Program.cs` -> `UI` -> `Services` -> `Strategies`/`Factories` -> `Entities` -> `DataContext`.
- Ko sử dụng code mù quáng: mọi logic nghiệp vụ `BR01`–`BR08` và các comment giải thích trong source code đều đã đc nhóm tự rà soát, chỉnh sửa và kiểm thử trực tiếp trước khi đẩy lên nhánh `main`.
