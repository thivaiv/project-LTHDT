# Hệ Thống Quản Lý Nhân Sự & Tính Lương (HRM Solution)

Đồ án cuối kỳ môn Lập trình Hướng đối tượng (OOP) — xây dựng ứng dụng Console quản lý nhân sự, chấm công, nghỉ phép và tính lương bằng **C# (.NET 8.0)**, lưu trữ dữ liệu dạng JSON và đóng gói chạy độc lập (`.exe`).

## 1. Thông tin chung & phân công nhóm

- **Repository:** https://github.com/thivaiv/project-LTHDT (branch chính: `main`)
- **Công nghệ:** C# / .NET 8.0 (`net8.0`), xUnit `2.9.3`, System.Text.Json (lưu trữ file JSON trong `./Data/`)
- **Thành viên 1 (TV1 — Phân hệ HR):**
  - Thiết kế hệ thống phân cấp nhân sự (`Person`, `Employee`, `FullTimeEmployee`, `PartTimeEmployee`, `ContractEmployee`, `Manager`), `Department`, `Contract`.
  - Custom Exceptions (`InvalidEmployeeDataException`), Factory (`EmployeeFactory`), Services (`EmployeeService`, `DepartmentService`, `ContractService`), UI (`HRMenu`) và bộ unit test HR (`TC01`–`TC10`).
- **Thành viên 2 (TV2 — Phân hệ Chấm công, Nghỉ phép & Tính lương):**
  - Thiết kế cấu hình & dữ liệu tập trung (`AppConfig`, `DataContext`), `Shift`, `AttendanceRecord`, `LeaveRequest`, `Payslip`, `PayrollReport`.
  - Custom Exceptions (`AttendanceViolationException`, `PayrollLockedException`), Strategy (`ISalaryStrategy` + 3 chiến lược tính lương), `PayrollService`, UI (`PayrollMenu`), tích hợp `Program.cs`, đóng gói `.exe` và bộ unit test Payroll (`TC11`–`TC20`).

*(Ghi chú: Nhóm có thể điền thêm Họ tên & MSSV cụ thể của TV1, TV2 trước khi nộp bản cứng nếu giảng viên yêu cầu.)*

## 2. Kiến trúc 3 tầng & cây thư mục

Dự án đc tổ chức theo kiến trúc 3 tầng rõ ràng (**Entities/Config** -> **Services/Patterns** -> **UI**), tách biệt project test (`HRM.Tests`) khỏi project chạy chính (`HRM.ConsoleApp`):

```text
HRM_Solution/
├── HRM_Solution.slnx
├── .gitignore
├── README.md
├── docs/
│   ├── QuyUoc_MaDuAn.md                  # Quy ước đặt mã NV, PB, HĐ, PS...
│   ├── ai_prompts.md                     # Tài liệu minh chứng sử dụng AI có trách nhiệm
│   ├── BaoCao_HRM_NoiDung.md             # Nội dung báo cáo đồ án (bản thô Markdown)
│   ├── HRM_Slide_Deck_Pro_17Slides.html  # Slide thuyết trình 17 trang (xuất PNG/SVG & Q&A)
│   ├── Slide_Content_HRM.md              # Đặc tả nội dung slide & tư duy thiết kế
│   ├── KeHoach_BTL_HRM.pdf               # Kế hoạch phân công & lộ trình thực hiện BTL
│   ├── QuyUoc_ThongNhat_2TV.pdf          # Quy ước thống nhất giao tiếp code giữa 2 thành viên
│   └── diagrams/                         # Bộ 9 sơ đồ UML / UseCase / Sequence (PNG + svg/)
├── publish/
│   └── HRM.ConsoleApp.exe                # File chạy độc lập (win-x64)
├── HRM.ConsoleApp/
│   ├── HRM.ConsoleApp.csproj
│   ├── Program.cs                        # Điểm khởi chạy chính, kết nối HRMenu & PayrollMenu
│   ├── Config/
│   │   ├── AppConfig.cs                  # Singleton cấu hình quy tắc lương/thuế/OT (./Data/config.json)
│   │   └── DataContext.cs                # Singleton quản lý dữ liệu JSON & dữ liệu mẫu ban đầu
│   ├── Entities/
│   │   ├── Person.cs
│   │   ├── Employee.cs
│   │   ├── FullTimeEmployee.cs
│   │   ├── PartTimeEmployee.cs
│   │   ├── ContractEmployee.cs
│   │   ├── Manager.cs
│   │   ├── Department.cs
│   │   ├── Contract.cs
│   │   ├── Shift.cs
│   │   ├── AttendanceRecord.cs
│   │   ├── LeaveRequest.cs
│   │   ├── Payslip.cs
│   │   └── PayrollReport.cs
│   ├── Exceptions/
│   │   ├── InvalidEmployeeDataException.cs
│   │   ├── AttendanceViolationException.cs
│   │   └── PayrollLockedException.cs
│   ├── Factories/
│   │   └── EmployeeFactory.cs            # Factory tạo nhân viên theo loại
│   ├── Strategies/
│   │   ├── ISalaryStrategy.cs            # Strategy interface tính lương đa hình
│   │   ├── FullTimeSalaryStrategy.cs
│   │   ├── PartTimeSalaryStrategy.cs
│   │   └── ContractSalaryStrategy.cs
│   ├── Services/
│   │   ├── Interfaces/
│   │   │   ├── IEmployeeService.cs
│   │   │   ├── IDepartmentService.cs
│   │   │   ├── IContractService.cs
│   │   │   └── IPayrollService.cs
│   │   ├── EmployeeService.cs
│   │   ├── DepartmentService.cs
│   │   ├── ContractService.cs
│   │   └── PayrollService.cs
│   └── UI/
│       ├── HRMenu.cs                     # Giao diện console phân hệ HR
│       └── PayrollMenu.cs                # Giao diện console phân hệ Chấm công & Lương
└── HRM.Tests/
    ├── HRM.Tests.csproj
    ├── EmployeeServiceTests.cs           # 10 unit test phân hệ HR (TC01 - TC10)
    └── PayrollServiceTests.cs            # 10 unit test phân hệ Lương/Chấm công (TC11 - TC20)
```

## 3. Tính chất OOP & 3 Design Patterns áp dụng

- **4 tính chất OOP:**
  1. **Đóng gói (Encapsulation):** Đóng gói thuộc tính dữ liệu và ràng buộc kiểm tra hợp lệ ngay trong Entities, Config và Services; ném Exception chuyên biệt khi vi phạm nghiệp vụ.
  2. **Kế thừa (Inheritance):** Cây kế thừa `Person` -> `Employee` -> `FullTimeEmployee` / `PartTimeEmployee` / `ContractEmployee` (và `Manager` kế thừa từ `FullTimeEmployee`).
  3. **Đa hình (Polymorphism):** Ghi đè phương thức tính toán và hiển thị trên từng loại nhân viên, đồng thời áp dụng đa hình động qua `ISalaryStrategy`.
  4. **Trừu tượng (Abstraction):** Tách biệt giao diện hành vi qua `IEmployeeService`, `IDepartmentService`, `IContractService`, `IPayrollService` và `ISalaryStrategy`.
- **3 Design Patterns:**
  1. **Singleton:** `AppConfig.Instance` và `DataContext.Instance` đảm bảo cấu hình nghiệp vụ và kho dữ liệu JSON chỉ có 1 thể hiện duy nhất trong suốt vòng đời ứng dụng.
  2. **Factory:** `EmployeeFactory` tập trung logic khởi tạo đúng lớp con nhân viên theo loại (`FullTime`, `PartTime`, `Contract`, `Manager`).
  3. **Strategy:** `ISalaryStrategy` (`FullTimeSalaryStrategy`, `PartTimeSalaryStrategy`, `ContractSalaryStrategy`) tách riêng công thức tính lương cho từng nhóm nhân viên, dễ mở rộng mà ko cần sửa `PayrollService`.

## 4. Quy tắc nghiệp vụ cốt lõi (BR01 – BR08)

Các thông số mặc định đc tập trung tại `AppConfig` (lưu tại `./Data/config.json`):

1. **BR01 — Chuẩn công & lương cơ bản:** Số ngày công chuẩn mặc định là `26` ngày/tháng (`StandardWorkingDays = 26`).
2. **BR02 — Bảo hiểm bắt buộc:** Áp dụng tỷ lệ trích bảo hiểm `10.5%` (`InsuranceRate = 0.105m`) cho nhân viên chính thức (`FullTimeEmployee`, `Manager`).
3. **BR03 — Trần làm thêm giờ (OT):** Giới hạn số giờ tăng ca tối đa đc tính là `4` giờ/ngày (`MaxOvertimeHoursPerDay = 4.0`).
4. **BR04 — Phạt đi muộn:** Ghi nhận đi muộn sau `8h30` với mức phạt mặc định `50,000` VNĐ/lần (`LatePenaltyAmount = 50000m`).
5. **BR05 — Phép năm có lương:** Tối đa `12` ngày nghỉ phép năm có hưởng lương/năm (`MaxAnnualPaidLeaveDays = 12`).
6. **BR06 — Thuế thu nhập hợp đồng:** Khấu trừ thuế `10%` (`ContractTaxRate = 0.10m`) đối vs nhân viên hợp đồng ngắn hạn (`ContractEmployee`).
7. **BR07 — Dữ liệu hợp lệ & mã định danh:** Kiểm tra hợp lệ đầu vào khi thêm/sửa nhân sự, hợp đồng, chấm công (xem quy ước mã tại [QuyUoc_MaDuAn.md](docs/QuyUoc_MaDuAn.md)).
8. **BR08 — Khóa sổ bảng lương:** Tháng đã đc chốt/khóa sổ (`PayrollReport`) thì ko cho phép chỉnh sửa chấm công hoặc tính lại lương tháng đó (`PayrollLockedException`).

## 5. Hướng dẫn cài đặt, chạy, test & đóng gói

Yêu cầu máy đã cài **.NET 8.0 SDK** (hoặc có thể chạy trực tiếp file [HRM.ConsoleApp.exe](publish/HRM.ConsoleApp.exe) mà ko cần cài .NET 8.0 SDK).

```powershell
# 1. Clone repo và di chuyển vào thư mục solution
git clone https://github.com/thivaiv/project-LTHDT.git
cd project-LTHDT

# 2. Build toàn bộ solution
dotnet build

# 3. Chạy ứng dụng Console
dotnet run --project HRM.ConsoleApp

# 4. Chạy toàn bộ 20 unit tests (xUnit)
dotnet test --nologo

# 5. Đóng gói file .exe độc lập (tạo ngoài repo để ko dính file build vào Git)
dotnet publish HRM.ConsoleApp/HRM.ConsoleApp.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ../HRM_Publish
```

> **Lưu ý dữ liệu:** Khi chạy lần đầu, hệ thống tự tạo thư mục `./Data/` (gồm `config.json`, `employees.json`, `departments.json`, `contracts.json`, `attendances.json`, `leaves.json`, `payroll_reports.json`) vs sẵn 4 nhân viên mẫu (`NV-001` đến `NV-004`).

## 6. Kịch bản Demo 5 bước (Checklist bảo vệ)

1. **Bước 1 — Khởi chạy & xem ds dữ liệu mẫu:** Mở `HRM.ConsoleApp`, chọn `1` (Quản lý Nhân sự) để xem ds nhân viên mẫu (`NV-001` Manager IT, `NV-002` FullTime HR, `NV-003` PartTime IT, `NV-004` Contract ACC) và phòng ban.
2. **Bước 2 — Tạo mới nhân sự qua Factory & kiểm tra Exception:** Thêm 1 nhân viên mới bằng menu HR, thử nhập dữ liệu sai để kiểm chứng `InvalidEmployeeDataException`.
3. **Bước 3 — Chấm công & xử lý đơn nghỉ phép:** Quay lại menu chính (`0`), chọn `2` (Chấm công & Tính lương), ghi nhận công cho nhân viên (kiểm chứng giới hạn OT `4h`/ngày theo BR03, đi muộn sau `8h30` theo BR04), tạo và duyệt đơn nghỉ phép (BR05).
4. **Bước 4 — Tính lương đa hình theo Strategy & khóa sổ:** Chạy tính lương tháng cho các loại nhân viên để thấy kết quả khác nhau giữa `FullTimeSalaryStrategy`, `PartTimeSalaryStrategy` và `ContractSalaryStrategy`; thực hiện khóa sổ tháng đó và thử sửa lại chấm công để kiểm chứng `PayrollLockedException` (BR08).
5. **Bước 5 — Lưu trữ JSON & chạy kiểm thử tự động:** Thoát app (`0`), mở lại để xác nhận dữ liệu vẫn đc lưu trong `./Data/*.json`, sau đó chạy `dotnet test --nologo` để trình bày 20/20 test cases pass.
