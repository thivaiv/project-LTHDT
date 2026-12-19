# Đặc Tả Thiết Kế OOP — Hệ Thống Quản Lý Nhân Sự & Tính Lương (HRM Solution)

Nền tảng: **C# / .NET 8.0** | Repo: https://github.com/thivaiv/project-LTHDT (nhánh `main`).

---

## 1. Bài Toán, Mục Tiêu & Phạm Vi (Ngắn Gọn)

- **Bài toán:** Doanh nghiệp có nhiều nhóm nhân sự khác biệt cơ chế trả lương (`FullTimeEmployee`, `Manager`, `PartTimeEmployee`, `ContractEmployee`), dễ sai sót khi kiểm soát trần `OT`, đi muộn, ngày phép năm và khóa sổ lương.
- **Mục tiêu:** Thiết kế kiến trúc **3 tầng**, áp dụng **4 tính chất OOP** + **3 Design Patterns** (`Singleton`, `Factory`, `Strategy`), lưu trữ JSON & CSV cục bộ (`./Data/*.json`, `swipe_logs.csv`), kiểm thử tự động xUnit (`26/26 Passed`) và đóng gói chạy độc lập (`publish/HRM.ConsoleApp.exe`).
- **Phạm vi:** 3 phân hệ giao diện tích hợp trong `Program.cs` — **HR Admin** (`HRMenu`: `UC01`–`UC03`, TV1), **Cổng Nhân viên** (`EmployeeMenu`: quét thẻ & nộp đơn `UC05`–`UC06`, TV2) và **Tiền lương** (`PayrollMenu`: đồng bộ CSV, duyệt phép, tính lương, khóa sổ `UC04`–`UC08`, TV2), tuân thủ 8 quy tắc nghiệp vụ `BR01`–`BR08`.

---

## 2. Tác Nhân & Quy Trình Nghiệp Vụ

| Tác nhân | Giao diện | Trách nhiệm chính |
| :--- | :--- | :--- |
| **HR Staff** | `HRMenu` | Tạo/cập nhật/ngừng hoạt động NV (`UC01`), quản lý phòng ban & điều chuyển (`UC02`), quản lý hợp đồng (`UC03`). |
| **Employee** | `EmployeeMenu` | Tự quét thẻ `Check-in`/`Check-out` (`UC05`), xem lịch sử công cá nhân, nộp & theo dõi đơn nghỉ phép (`UC06`). |
| **Manager** | `HRMenu`, `PayrollMenu` | Xem nhân sự phòng ban mình phụ trách (`UC02`), duyệt/từ chối đơn xin nghỉ phép (`UC06`). |
| **Payroll / Accountant** | `PayrollMenu` | Đồng bộ máy chấm công `swipe_logs.csv` (`UC05`), tính bảng lương đa hình (`UC07`), khóa sổ tháng & xuất phiếu lương (`UC08`). |

**Luồng nghiệp vụ khép kín 5 bước:** Khởi tạo `AppConfig` + `DataContext` -> Tiếp nhận NV & gắn phòng ban/hợp đồng (`HRMenu`) -> NV tự quét thẻ & nộp phép (`EmployeeMenu`) / Kế toán đồng bộ `swipe_logs.csv` & duyệt phép (`PayrollMenu`) -> Chạy tính lương đa hình theo từng loại NV -> Khóa sổ (`LOCKED`) & in phiếu lương (`Payslip`).

---

## 3. Use Cases (`UC01` – `UC08`)

```mermaid
flowchart LR
    HR["HR Staff"]
    EMP["Employee"]
    MGR["Manager"]
    ACC["Payroll / Accountant"]

    subgraph HRM["Hệ Thống HRM Solution (.NET 8.0)"]
        UC01["UC01: Quản lý hồ sơ Nhân viên"]
        UC02["UC02: Quản lý Phòng ban & Điều chuyển"]
        UC03["UC03: Quản lý Hợp đồng lao động"]
        UC04["UC04: Cấu hình & Lưu trữ JSON/CSV"]
        UC05["UC05: Chấm công (Quét thẻ & Import CSV)"]
        UC06["UC06: Nộp & Duyệt đơn nghỉ phép"]
        UC07["UC07: Tính bảng lương đa hình"]
        UC08["UC08: Khóa sổ & Xuất phiếu lương"]
    end

    HR --> UC01
    HR --> UC02
    HR --> UC03
    EMP --> UC05
    EMP --> UC06
    MGR --> UC02
    MGR --> UC06
    ACC --> UC05
    ACC --> UC07
    ACC --> UC08

    UC01 -.->|"SaveHRData"| UC04
    UC05 -.->|"Đọc trần OT & SavePayrollData"| UC04
    UC07 -.->|"Include công & phép"| UC05
    UC07 -.->|"Include ngày phép đã duyệt"| UC06
    UC08 -.->|"Chốt từ PayrollReport"| UC07
```

| Mã UC | Nghiệp vụ cốt lõi | Rule & Exception kiểm soát |
| :--- | :--- | :--- |
| **UC01** | Thêm, sửa, cho nghỉ việc, tìm & lọc NV | **BR01:** Mã `^NV-\d{3}$`, >= 18 tuổi, Email chuẩn, số tiền/tỷ lệ >= 0 -> `InvalidEmployeeDataException`. |
| **UC02** | Tạo phòng, xem ds phòng, gắn NV, bổ nhiệm quản lý, điều chuyển | **BR07:** Tối đa 1 `Manager`/phòng ban -> `InvalidOperationException`. |
| **UC03** | Thêm, gia hạn +1 năm, chấm dứt hợp đồng | **BR02:** Quản lý trạng thái hiệu lực `Contract.IsActive`. |
| **UC04** | Đọc/ghi cấu hình, 6 tập JSON & `swipe_logs.csv` | `AppConfig` + `DataContext` (`Singleton`) lưu tại `./Data/*.json`. |
| **UC05** | Quét thẻ `CheckIn`/`CheckOut`, đồng bộ `swipe_logs.csv` & xem lịch sử | **BR03:** `CheckOut > CheckIn`, cấm Check-in trùng/Check-out trước Check-in (`AttendanceViolationException`), max `8h` chuẩn + trần `OT 4h/ngày`, muộn > `08:30`, chặn NV ngừng hoạt động. |
| **UC06** | NV nộp đơn (`EmployeeMenu`) & Manager duyệt/từ chối (`PayrollMenu`) | **BR04:** `ANNUAL`/`SICK`/`UNPAID`; `EndDate >= StartDate`; tối đa `12` ngày phép có lương/năm. |
| **UC07** | Tính bảng lương tháng toàn công ty | **BR05:** FullTime/Manager chuẩn `26` ngày, `OT x1.5`, trừ BH `10.5%`, phạt `50,000`/lần muộn. **BR06:** Contract trừ thuế `10%`. |
| **UC08** | Khóa sổ bảng lương & in phiếu lương | **BR08:** Chuyển `DRAFT` -> `LOCKED`; mọi thao tác quét thẻ/import CSV/duyệt đơn/tính lại ném `PayrollLockedException`. |

---

## 4. Sơ Đồ Tuần Tự Cho 4 Luồng Chính

### 4.1. Luồng 1 — Thêm mới nhân viên (`UC01`)

**Tư duy thiết kế:** Đẩy toàn bộ việc tạo lớp con và kiểm tra `BR01` vào `EmployeeFactory` để `HRMenu` ko phụ thuộc vào chi tiết constructor của 4 loại nhân viên, đồng thời kiểm tra phòng ban tồn tại trước khi lưu.

```mermaid
sequenceDiagram
    actor HR as "HR Staff"
    participant UI as "HRMenu"
    participant Fac as "EmployeeFactory"
    participant Dept as "DepartmentService"
    participant Emp as "EmployeeService"
    participant Ctx as "DataContext"

    HR->>UI: Nhập thông tin NV & chọn loại
    UI->>Fac: CreateEmployee(type, EmployeeData)
    Fac->>Fac: Validate(data) [BR01]
    alt Dữ liệu ko hợp lệ (tuổi < 18, sai mã NV, sai email...)
        Fac-->>UI: Ném InvalidEmployeeDataException
        UI-->>HR: Hiển thị thông báo lỗi
    else Hợp lệ
        Fac-->>UI: Trả về Employee (FullTime / PartTime / Contract / Manager)
        UI->>Dept: AddEmployee(emp.DepartmentId, emp)
        Dept->>Ctx: SaveHRData()
        UI->>Emp: Add(emp)
        Emp->>Emp: Validate & kiểm tra trùng Id
        Emp->>Ctx: Thêm vào Employees & SaveHRData()
        UI-->>HR: "Đã thêm nhân viên."
    end
```

### 4.2. Luồng 2 — Quét thẻ Chấm công & Đồng bộ CSV (`UC05`)

**Tư duy thiết kế:** Tách rõ 2 điểm vào thực tế: nhân viên tự quét thẻ `CheckIn`/`CheckOut` tại `EmployeeMenu` và kế toán đồng bộ lô `swipe_logs.csv` (`ImportSwipeLogs`, tính idempotent) tại `PayrollMenu`. Chặn khóa sổ (`BR08`) và nhân viên ngừng hoạt động ở tầng Service; `AttendanceRecord.RecordCheckOut()` tự rollback nếu `CalculateWorkHours()` vi phạm `BR03`.

```mermaid
sequenceDiagram
    actor Emp as "Employee"
    participant EUI as "EmployeeMenu"
    actor Acc as "Accountant"
    participant PUI as "PayrollMenu"
    participant Svc as "PayrollService"
    participant Att as "AttendanceRecord"
    participant Cfg as "AppConfig"
    participant Ctx as "DataContext"

    Emp->>EUI: Quét thẻ Check-in (date, checkIn)
    EUI->>Svc: CheckIn(empId, date, checkIn)
    Svc->>Svc: EnsurePayrollNotLocked [BR08] & kiểm tra IsActive
    Svc->>Att: new AttendanceRecord(id, empId, date, checkIn) [CheckOut=null]
    Svc->>Ctx: Thêm vào Attendances & SavePayrollData()
    EUI-->>Emp: Xác nhận Check-in & cảnh báo đi muộn (>08:30)

    Emp->>EUI: Quét thẻ Check-out (date, checkOut)
    EUI->>Svc: CheckOut(empId, date, checkOut)
    Svc->>Att: RecordCheckOut(checkOut) -> CalculateWorkHours() [BR03]
    alt CheckOut <= CheckIn
        Att->>Att: Rollback CheckOut & ném AttendanceViolationException
    else Hợp lệ
        Att->>Cfg: Đọc MaxOvertimeHoursPerDay (4.0)
        Att->>Att: Tính ActualHours (<= 8h) & OtHours (<= 4h)
        Svc->>Ctx: SavePayrollData()
        EUI-->>Emp: In kết quả công chuẩn & OT
    end

    Acc->>PUI: Chọn đồng bộ máy chấm công (swipe_logs.csv)
    PUI->>Svc: ImportSwipeLogs(filePath)
    Svc->>Svc: Parse từng dòng IN/OUT, bỏ qua trùng (Idempotent), gom lỗi
    Svc->>Ctx: SavePayrollData()
    PUI-->>Acc: Trả về SwipeImportResult (Imported / Skipped / Errors)
```

### 4.3. Luồng 3 — Nộp & Phê duyệt đơn xin nghỉ phép (`UC06`)

**Tư duy thiết kế:** Nhân viên tự nộp đơn qua `EmployeeMenu`, còn Manager duyệt/từ chối qua `PayrollMenu`. Tách thao tác chuyển trạng thái (`Approve()`, `Reject()`) thành hành vi nội tại của `LeaveRequest` (Encapsulation) và luôn gọi `EnsurePayrollNotLocked()` khi duyệt đơn để tránh làm thay đổi ngày phép của kỳ lương đã chốt.

```mermaid
sequenceDiagram
    actor Emp as "Employee"
    participant EUI as "EmployeeMenu"
    actor Mgr as "Manager"
    participant PUI as "PayrollMenu"
    participant Svc as "PayrollService"
    participant Req as "LeaveRequest"
    participant Ctx as "DataContext"

    Emp->>EUI: Nhập đơn nghỉ (StartDate, EndDate, LeaveType, Reason)
    EUI->>Svc: SubmitLeaveRequest(...)
    Svc->>Svc: EnsurePayrollNotLocked(monthYear) & kiểm tra NV
    Svc->>Req: new LeaveRequest(...) [EndDate >= StartDate, Status = Pending]
    Svc->>Ctx: Thêm vào LeaveRequests & SavePayrollData()
    EUI-->>Emp: Trả về mã đơn LR-...

    Mgr->>PUI: Xem ds đơn Pending & chọn duyệt/từ chối
    PUI->>Svc: ReviewLeaveRequest(requestId, isApproved)
    Svc->>Svc: EnsurePayrollNotLocked(monthYear)
    alt isApproved == true
        Svc->>Req: Approve() -> Status = Approved
    else isApproved == false
        Svc->>Req: Reject() -> Status = Rejected
    end
    Svc->>Ctx: SavePayrollData()
    PUI-->>Mgr: Cập nhật trạng thái thành công
```

### 4.4. Luồng 4 — Tính bảng lương tháng đa hình & Khóa sổ (`UC07` & `UC08`)

**Tư duy thiết kế:** `PayrollService` đóng vai trò điều phối (Context trong Strategy Pattern), chọn đúng `ISalaryStrategy` theo kiểu thực tế của nhân viên và gom `Payslip` vào `PayrollReport` trạng thái `DRAFT` trước khi chốt sang `LOCKED`.

```mermaid
sequenceDiagram
    actor Acc as "Accountant"
    participant UI as "PayrollMenu"
    participant Svc as "PayrollService"
    participant Rep as "PayrollReport"
    participant Strat as "ISalaryStrategy"
    participant Cfg as "AppConfig"
    participant Ctx as "DataContext"

    Acc->>UI: Chọn tính bảng lương (MM/yyyy)
    UI->>Svc: GenerateMonthlyPayroll(monthYear)
    Svc->>Svc: EnsurePayrollNotLocked(monthYear) [BR08]
    Svc->>Rep: Tạo hoặc reset PayrollReport (Status = "DRAFT")
    loop Với mỗi Employee có IsActive == true
        Svc->>Ctx: Lọc Attendances & LeaveRequests trong tháng
        Svc->>Svc: Ánh xạ sang Strategy (FullTime / PartTime / Contract)
        Svc->>Strat: CalculateSalary(emp, attendances, leaves, monthYear)
        Strat->>Cfg: Đọc InsuranceRate, StandardWorkingDays, ContractTaxRate...
        Strat-->>Svc: Trả về Payslip
        Svc->>Rep: AddPayslip(slip) & cộng TotalPayout
    end
    Svc->>Ctx: SavePayrollData()
    UI-->>Acc: In bảng lương & Tổng quỹ lương

    Acc->>UI: Chọn khóa sổ (MM/yyyy)
    UI->>Svc: LockPayroll(monthYear)
    Svc->>Rep: Lock() -> Status = "LOCKED"
    Svc->>Ctx: SavePayrollData()
    UI-->>Acc: Xác nhận tháng đã LOCKED
```

---

## 5. Kiến Trúc Phân Tầng (3-Layer Architecture)

```mermaid
flowchart TD
    subgraph L1["Tầng 1: UI Layer"]
        P["Program.cs"] --> M1["HRMenu"]
        P --> M2["EmployeeMenu"]
        P --> M3["PayrollMenu"]
    end

    subgraph L2["Tầng 2: Business Logic & Patterns"]
        SI["Interfaces: IEmployeeService, IDepartmentService, IContractService, IPayrollService"]
        S1["EmployeeService / DepartmentService / ContractService"]
        S2["PayrollService (+ SwipeImportResult)"]
        F["EmployeeFactory"]
        ST["ISalaryStrategy: FullTime / PartTime / Contract"]
        M1 --> SI
        M1 --> F
        M2 --> SI
        M3 --> SI
        SI -.-> S1
        SI -.-> S2
        S2 --> ST
    end

    subgraph L3["Tầng 3: Entities, Exceptions & Data/Config"]
        E["13 Entities + LeaveStatus"]
        EX["3 Custom Exceptions"]
        CFG["AppConfig & DataContext (Singletons)"]
        JSON[("./Data/*.json & swipe_logs.csv")]
        S1 --> E
        S1 --> EX
        S2 --> E
        S2 --> EX
        ST --> E
        ST --> CFG
        CFG --> JSON
    end

    T["HRM.Tests (xUnit: TC01 - TC26)"] --> L2
```

**Tư duy tách tầng & Interface:**
- **Phụ thuộc qua Interface (DIP):** `HRMenu`, `EmployeeMenu` và `PayrollMenu` chỉ gọi `IEmployeeService`, `IDepartmentService`, `IPayrollService` chứ ko phụ thuộc cài đặt cụ thể -> 2 thành viên làm song song HR và Payroll mà ko xung đột.
- **Tách nghiệp vụ khỏi UI:** `Console.WriteLine` và nhập liệu chỉ nằm ở tầng UI; toàn bộ rule `BR01`–`BR08` và ném Exception nằm ở tầng Logic/Entities nên `HRM.Tests` test thẳng đc 26 test cases (`TC01`–`TC26`) mà ko cần giả lập bàn phím.

---

## 6. Entities & Properties Cốt Lõi

| Lớp / Enum | Thuộc tính cốt lõi (`Properties`) | Hành vi domain (`Methods`) |
| :--- | :--- | :--- |
| **`Person`** *(abstract)* | `Id`, `FullName`, `DOB`, `Email`, `Phone` | `GetAge()`, `GetBasicInfo()` |
| **`Employee`** *(abstract : `Person`, JSON `$type`)* | `BaseSalary`, `JoinDate`, `DepartmentId`, `IsActive` | `virtual CalculateBasePay()`, `virtual DisplayInfo()`, `Deactivate()`, `ChangeDepartment(string)` |
| **`FullTimeEmployee`** *(: `Employee`)* | `Allowance`, `InsuranceRate` | `override CalculateBasePay()`, `override DisplayInfo()` |
| **`PartTimeEmployee`** *(: `Employee`)* | `HourlyRate` | `override DisplayInfo()` |
| **`ContractEmployee`** *(: `Employee`)* | `ContractValue`, `TaxRate`, `Contract?` | `override CalculateBasePay()`, `override DisplayInfo()` |
| **`Manager`** *(: `FullTimeEmployee`)* | `BonusResponsibility` | `ApproveLeave()`, `AssignRole()` |
| **`Department`** | `DepartmentId`, `DepartmentName`, `ManagerId`, `Employees` (`IReadOnlyCollection<Employee>`) | `AddEmployee()`, `RemoveEmployee()`, `AssignManager()` (`BR07`) |
| **`Contract`** | `ContractId`, `Type`, `StartDate`, `EndDate`, `IsActive` | `Renew()` (+1 năm), `Terminate()` |
| **`Shift`** | `ShiftId`, `ShiftName`, `StartTime`, `EndTime`, `Coefficient` | `IsNightShift()` |
| **`AttendanceRecord`** | `RecordId`, `EmployeeId`, `Date`, `CheckIn`, `CheckOut?` (`TimeOnly?`), `ActualHours`, `OtHours` | `RecordCheckOut()`, `CalculateWorkHours()` (`BR03`), `IsLate()` (`> 08:30`) |
| **`LeaveRequest`** & **`LeaveStatus`** | `RequestId`, `EmployeeId`, `StartDate`, `EndDate`, `LeaveType`, `Reason`, `Status`, `IsPaidLeave` | `GetLeaveDays()`, `Approve()`, `Reject()` |
| **`Payslip`** | `SlipId`, `EmployeeId`, `MonthYear`, `GrossSalary`, `Deductions`, `NetSalary`, `ActualWorkDays`, `TotalOtHours` | `PrintReceipt()` |
| **`PayrollReport`** | `ReportId`, `MonthYear`, `TotalPayout`, `Status` (`DRAFT`/`LOCKED`), `Payslips` | `AddPayslip()`, `Lock()`, `IsLocked()` (`BR08`) |

---

## 7. Sơ Đồ UML Class

### 7.1. UML Class — Nhóm Entities & Quan hệ OOP

```mermaid
classDiagram
    class Person {
        <<abstract>>
        +string Id
        +string FullName
        +DateOnly DOB
        +string Email
        +string Phone
        +GetAge() int
        +GetBasicInfo() string
    }

    class Employee {
        <<abstract>>
        +decimal BaseSalary
        +DateOnly JoinDate
        +string DepartmentId
        +bool IsActive
        +CalculateBasePay()* decimal
        +DisplayInfo()* void
        +Deactivate() void
        +ChangeDepartment(string) void
    }

    class FullTimeEmployee {
        +decimal Allowance
        +decimal InsuranceRate
        +CalculateBasePay() decimal
        +DisplayInfo() void
    }

    class PartTimeEmployee {
        +decimal HourlyRate
        +DisplayInfo() void
    }

    class ContractEmployee {
        +decimal ContractValue
        +decimal TaxRate
        +Contract? Contract
        +CalculateBasePay() decimal
        +DisplayInfo() void
    }

    class Manager {
        +decimal BonusResponsibility
        +ApproveLeave() void
        +AssignRole() void
    }

    class Department {
        -List~Employee~ _employees
        +string DepartmentId
        +string DepartmentName
        +string ManagerId
        +IReadOnlyCollection~Employee~ Employees
        +AddEmployee(Employee) void
        +RemoveEmployee(string) void
        +AssignManager(Manager) void
    }

    class Contract {
        +string ContractId
        +string Type
        +DateOnly StartDate
        +DateOnly EndDate
        +bool IsActive
        +Renew() void
        +Terminate() void
    }

    class AttendanceRecord {
        +string RecordId
        +string EmployeeId
        +DateOnly Date
        +TimeOnly CheckIn
        +TimeOnly? CheckOut
        +double ActualHours
        +double OtHours
        +RecordCheckOut(TimeOnly) void
        +CalculateWorkHours() void
        +IsLate() bool
    }

    class LeaveStatus {
        <<enumeration>>
        Pending
        Approved
        Rejected
    }

    class LeaveRequest {
        +string RequestId
        +string EmployeeId
        +DateOnly StartDate
        +DateOnly EndDate
        +string LeaveType
        +LeaveStatus Status
        +bool IsPaidLeave
        +GetLeaveDays() int
        +Approve() void
        +Reject() void
    }

    class Payslip {
        +string SlipId
        +string EmployeeId
        +string MonthYear
        +decimal GrossSalary
        +decimal Deductions
        +decimal NetSalary
        +double ActualWorkDays
        +double TotalOtHours
        +PrintReceipt() string
    }

    class PayrollReport {
        +string ReportId
        +string MonthYear
        +decimal TotalPayout
        +string Status
        +List~Payslip~ Payslips
        +AddPayslip(Payslip) void
        +Lock() void
        +IsLocked() bool
    }

    class Shift {
        +string ShiftId
        +string ShiftName
        +TimeOnly StartTime
        +TimeOnly EndTime
        +double Coefficient
        +IsNightShift() bool
    }

    Person <|-- Employee
    Employee <|-- FullTimeEmployee
    Employee <|-- PartTimeEmployee
    Employee <|-- ContractEmployee
    FullTimeEmployee <|-- Manager

    Department "1" o-- "*" Employee : Aggregation
    Department "1" --> "0..1" Manager : ManagerId
    ContractEmployee "1" --> "0..1" Contract : Association
    PayrollReport "1" *-- "*" Payslip : Composition
    LeaveRequest --> LeaveStatus : Enum
    Employee "1" --> "*" AttendanceRecord
    Employee "1" --> "*" LeaveRequest
    Employee "1" --> "*" Payslip
```

### 7.2. UML Class — Services, Patterns, Config & Exceptions

```mermaid
classDiagram
    class AppConfig {
        <<Singleton>>
        +AppConfig Instance$
        +decimal InsuranceRate
        +double MaxOvertimeHoursPerDay
        +int MaxAnnualPaidLeaveDays
        +decimal ContractTaxRate
        +decimal LatePenaltyAmount
        +int StandardWorkingDays
        +LoadConfig() void
        +SaveConfig() void
    }

    class DataContext {
        <<Singleton>>
        +DataContext Instance$
        +List~Employee~ Employees
        +List~Department~ Departments
        +List~Contract~ Contracts
        +List~AttendanceRecord~ Attendances
        +List~LeaveRequest~ LeaveRequests
        +List~PayrollReport~ PayrollReports
        +SaveHRData() void
        +SavePayrollData() void
    }

    class EmployeeFactory {
        <<static / Factory>>
        +CreateEmployee(string, object)$ Employee
        -Validate(EmployeeData)$ void
    }

    class ISalaryStrategy {
        <<interface>>
        +CalculateSalary(Employee, List~AttendanceRecord~, List~LeaveRequest~, string) Payslip
    }

    class FullTimeSalaryStrategy
    class PartTimeSalaryStrategy
    class ContractSalaryStrategy

    class IEmployeeService { <<interface>> }
    class IDepartmentService { <<interface>> }
    class IContractService { <<interface>> }
    class IPayrollService {
        <<interface>>
        +CheckIn(...) AttendanceRecord
        +CheckOut(...) AttendanceRecord
        +ImportSwipeLogs(string) SwipeImportResult
        +GenerateMonthlyPayroll(string) PayrollReport
        +LockPayroll(string) void
    }

    class EmployeeService
    class DepartmentService
    class ContractService
    class PayrollService

    class InvalidEmployeeDataException
    class AttendanceViolationException
    class PayrollLockedException

    ISalaryStrategy <|.. FullTimeSalaryStrategy
    ISalaryStrategy <|.. PartTimeSalaryStrategy
    ISalaryStrategy <|.. ContractSalaryStrategy

    IEmployeeService <|.. EmployeeService
    IDepartmentService <|.. DepartmentService
    IContractService <|.. ContractService
    IPayrollService <|.. PayrollService

    PayrollService --> ISalaryStrategy
    PayrollService --> DataContext
    PayrollService ..> PayrollLockedException
    EmployeeService --> DataContext
    DepartmentService --> DataContext
    ContractService --> DataContext
    EmployeeFactory ..> InvalidEmployeeDataException
```

---

## 8. Áp Dụng Design Patterns & Tư Duy Thiết Kế (Trọng Tâm Bảo Vệ)

### 8.1. Bảng 3 Design Patterns đã triển khai

| Pattern | Áp dụng ở đâu | Vấn đề nếu ko dùng | Lợi ích tư duy thiết kế |
| :--- | :--- | :--- | :--- |
| **Singleton** | `AppConfig`, `DataContext` (`private` ctor + `Lazy<T>`) | Mỗi Service tự đọc/ghi JSON riêng -> lệch dữ liệu giữa HR vs Payroll, ghi đè file. | Đảm bảo **Single Source of Truth**, khởi tạo lười an toàn đa luồng (`Lazy<T>`). |
| **Factory** | `EmployeeFactory.CreateEmployee()` + `EmployeeData` | UI (`HRMenu`) phải tự `new` 4 lớp con và lặp code validate `BR01` ở nhiều nơi. | Tách logic khởi tạo + kiểm tra hợp lệ khỏi UI/Service; thêm loại NV mới ko vỡ UI. |
| **Strategy** | `ISalaryStrategy` (`FullTimeSalaryStrategy`, `PartTimeSalaryStrategy`, `ContractSalaryStrategy`) | `PayrollService` phình to với khối `if/else` dài tính bảo hiểm, thuế, OT lẫn lộn. | Đạt **SRP** & **Open/Closed (OCP)**: thêm loại hình tính lương mới chỉ cần tạo thêm 1 class thực thi `ISalaryStrategy`. |

### 8.2. Bộ câu hỏi "Tư duy thiết kế" hay bị giảng viên hỏi vặn

1. **Tại sao `Manager` kế thừa `FullTimeEmployee` thay vì kế thừa trực tiếp `Employee`?**
   - **Trả lời:** Vì `Manager` về bản chất vẫn là nhân viên toàn thời gian (hưởng lương cơ bản, `Allowance`, trừ bảo hiểm `InsuranceRate` theo `BR05`), chỉ mở rộng thêm `BonusResponsibility` và quyền quản lý (`ApproveLeave`, `AssignRole`). Kế thừa `FullTimeEmployee` giúp tái sử dụng trọn vẹn thuộc tính và đảm bảo chuẩn **Liskov Substitution Principle (LSP)**: nơi nào xử lý `FullTimeEmployee` (kể cả `FullTimeSalaryStrategy`) đều nhận `Manager` chạy mượt ko cần viết strategy trùng lặp.
2. **Tại sao `Employee` đã có `virtual CalculateBasePay()` mà lại cần thêm `ISalaryStrategy`?**
   - **Trả lời:** `CalculateBasePay()` là thu nhập cơ bản tĩnh gắn vs bản thân thực thể `Employee` (dùng cho đa hình cấp Entity). Trong khi đó, tính lương thực tế cuối tháng (`CalculateSalary`) phụ thuộc dữ liệu ngoài Entity gồm `Attendances` (`ActualHours`, `OtHours`, đi muộn), `LeaveRequests` (giới hạn `12` ngày phép) và `AppConfig`. Nếu nhồi hết vào `Employee`, Entity sẽ bị phình to và phụ thuộc ngược vào tầng Config/Service -> vi phạm **SRP**.
3. **Tại sao tách `AppConfig` ra `./Data/config.json` thay vì gắn hằng số `const` trong code?**
   - **Trả lời:** Các tham số như `InsuranceRate` (`10.5%`), `MaxOvertimeHoursPerDay` (`4h`), `StandardWorkingDays` (`26`), `LatePenaltyAmount` (`50,000`) thay đổi theo chính sách công ty hoặc luật lao động. Đưa vào Singleton `AppConfig` đọc/ghi JSON giúp đổi quy tắc mà ko cần sửa code hay biên dịch lại.
4. **Tại sao tạo 3 Custom Exceptions (`InvalidEmployeeDataException`, `AttendanceViolationException`, `PayrollLockedException`) thay vì ném `Exception` thường?**
   - **Trả lời:** Giúp phân biệt rõ lỗi nghiệp vụ domain (`BR01`, `BR03`, `BR08`) vs lỗi kỹ thuật hệ thống (như `NullReferenceException` hay lỗi I/O), đồng thời tầng UI hoặc unit test bắt đúng loại lỗi (`Assert.Throws<...>`) thay vì bắt chung chung.
5. **Tại sao các HR Service (`EmployeeService`, `DepartmentService`, `ContractService`) có tới 2 constructor?**
   - **Trả lời:** Constructor nhận `DataContext` dùng khi chạy ứng dụng thực tế để lưu chung xuống JSON; còn constructor rỗng (`new EmployeeService()`) dùng bộ list nội bộ trong RAM giúp **xUnit (`TC01`–`TC10`) chạy hoàn toàn độc lập**, ko đụng file JSON thật trên đĩa (`HRM.Tests`: **26/26 Passed**).
