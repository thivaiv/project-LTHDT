# BÁO CÁO ĐỒ ÁN CUỐI KỲ MÔN LẬP TRÌNH HƯỚNG ĐỐI TƯỢNG

**Đề tài:** Hệ Thống Quản Lý Nhân Sự & Tính Lương (HRM Solution — C# / .NET 8.0)  
**Mã nguồn & Lịch sử GitHub:** https://github.com/thivaiv/project-LTHDT (nhánh chính: `main`)

---

## Lời Mở Đầu

Trong bối cảnh vận hành doanh nghiệp hiện đại, công tác quản lý hồ sơ nhân sự, cơ cấu phòng ban, hợp đồng lao động, chấm công hàng ngày và tính toán tiền lương hàng tháng đóng vai trò xương sống giúp bộ máy tổ chức hoạt động ổn định và minh bạch. Tuy nhiên, nếu chỉ xử lý thủ công bằng các bảng tính Excel rời rạc, bộ phận Nhân sự (HR) và Kế toán (Payroll) rất dễ gặp tình trạng dữ liệu phân tán, sai lệch công thức giữa các loại hình hợp đồng hoặc ko kiểm soát chặt đc việc chỉnh sửa dữ liệu sau khi đã chốt bảng lương.

Xuất phát từ bài toán thực tế đó và bám sát yêu cầu đồ án cuối kỳ môn Lập trình Hướng đối tượng (OOP), nhóm thực hiện xây dựng ứng dụng **HRM Solution** trên nền tảng **C# / .NET 8.0**. Đồ án tập trung vận dụng bài bản 4 tính chất cốt lõi của OOP (Đóng gói, Kế thừa, Đa hình, Trừu tượng), kết hợp kiến trúc phân tầng 3 lớp, các nguyên lý SOLID và 3 Design Patterns (`Singleton`, `Factory`, `Strategy`) nhằm tạo ra 1 hệ thống rõ ràng, dễ mở rộng và dễ kiểm thử tự động. Toàn bộ mã nguồn đc quản lý tập trung trên GitHub, đóng gói chạy độc lập dạng single-file `.exe` cùng bộ 26 ca kiểm thử tự động xUnit đạt tỷ lệ pass tuyệt đối.

Nhóm gồm 2 thành viên phối hợp phát triển song song dựa trên các Interface thống nhất, đc phân chia trách nhiệm cụ thể như **Bảng 1.0**:

| Thành viên | Phân hệ phụ trách | Nhóm Use Case | Thành phần mã nguồn chính | Bộ kiểm thử |
| :--- | :--- | :--- | :--- | :--- |
| **Thành viên 1 (TV1)** | Quản lý Nhân sự, Phòng ban & Hợp đồng (HR) | `UC01` – `UC03` | `Person`, `Employee`, `FullTimeEmployee`, `PartTimeEmployee`, `ContractEmployee`, `Manager`, `Department`, `Contract`, `InvalidEmployeeDataException`, `EmployeeFactory`, `EmployeeService`, `DepartmentService`, `ContractService`, `HRMenu` | `EmployeeServiceTests` (`TC01` – `TC10`) |
| **Thành viên 2 (TV2)** | Cấu hình, Lưu trữ JSON, Cổng tự phục vụ Nhân viên, Chấm công, Nghỉ phép & Tính lương (Payroll) | `UC04` – `UC08` | `AppConfig`, `DataContext`, `Shift`, `AttendanceRecord`, `LeaveRequest`, `LeaveStatus`, `Payslip`, `PayrollReport`, `AttendanceViolationException`, `PayrollLockedException`, `ISalaryStrategy` (3 chiến lược), `SwipeImportResult`, `PayrollService`, `EmployeeMenu`, `PayrollMenu`, `Program.cs` | `PayrollServiceTests` (`TC11` – `TC26`) |

**Bảng 1.0:** Phân công nhiệm vụ và phạm vi mã nguồn giữa 2 thành viên trong nhóm.

*(Ghi chú: Nhóm có thể điền thêm Họ tên và MSSV cụ thể của TV1, TV2 vào bảng trên hoặc trang bìa khi xuất bản Word nộp giảng viên.)*

---

## Chương 1: Phân Tích Bài Toán Và Yêu Cầu Hệ Thống

### 1.1. Bài toán thực tế, mục tiêu và phạm vi hệ thống

#### 1.1.1. Đặt vấn đề và hiện trạng bài toán

Ở các doanh nghiệp vừa và nhỏ, dữ liệu nhân sự thường đc quản lý qua nhiều file riêng lẻ giữa phòng Nhân sự và phòng Kế toán. Điều này dẫn tới 3 bất cập lớn cần giải quyết bằng phần mềm hướng đối tượng:

1. **Đa dạng loại hình nhân sự vs công thức trả lương khác nhau:** Một công ty cùng lúc có nhân viên toàn thời gian (`FullTimeEmployee`), cấp quản lý có phụ cấp trách nhiệm (`Manager`), nhân viên bán thời gian tính theo giờ (`PartTimeEmployee`) và nhân viên hợp đồng ngắn hạn trừ thuế khoán (`ContractEmployee`). Nếu ko mô hình hóa bằng kế thừa và đa hình, logic tính lương dễ trở thành khối lệnh rẽ nhánh phức tạp, khó bảo trì.
2. **Thiếu liên kết giữa dữ liệu gốc và nghiệp vụ phát sinh hàng tháng:** Việc tiếp nhận nhân viên mới, điều chuyển phòng ban hay gia hạn hợp đồng thuộc trách nhiệm HR, nhưng lại ảnh hưởng trực tiếp tới dữ liệu tính lương của Kế toán (ví dụ: nhân viên đã ngừng hoạt động `IsActive == false` thì ko đc đưa vào bảng lương tháng mới).
3. **Khó kiểm soát các quy tắc ràng buộc nghiệp vụ:** Thực tế đòi hỏi kiểm soát nghiêm ngặt độ tuổi lao động, định dạng mã định danh, số giờ làm thêm tối đa mỗi ngày (`OT`), đi muộn sau `08:30`, giới hạn số ngày nghỉ phép có lương trong năm, đặc biệt là cơ chế khóa sổ (`LOCKED`) nhằm ngăn chặn sửa đổi dữ liệu công/phép sau khi đã chi trả lương.

#### 1.1.2. Mục tiêu của đồ án

Để giải quyết triệt để bài toán trên, đồ án hướng tới 4 mục tiêu trọng tâm:

1. **Mô hình hóa chuẩn OOP:** Thiết kế hệ thống thực thể (`Entities`) rõ ràng, tận dụng tối đa Đóng gói, Kế thừa, Đa hình và Trừu tượng hóa; bảo đảm tính toàn vẹn dữ liệu ngay trong từng lớp miền nghiệp vụ.
2. **Kiến trúc phân tầng và áp dụng Design Patterns:** Tổ chức mã nguồn theo kiến trúc 3 tầng (**UI** -> **Business Logic / Patterns** -> **Domain Entities / Data & Config**), áp dụng thành thạo 3 mẫu thiết kế `Singleton`, `Factory` và `Strategy` cùng các nguyên lý SOLID (đặc biệt là **SRP**, **OCP**, **LSP**, **DIP**).
3. **Lưu trữ bền vững ko phụ thuộc hệ quản trị CSDL nặng:** Sử dụng `System.Text.Json` (hỗ trợ đa hình kiểu với `[JsonPolymorphic]`) để đọc/ghi đồng bộ cấu hình và 6 tập dữ liệu tại thư mục tương đối `./Data/*.json`, kèm cơ chế tự tạo dữ liệu mẫu ở lần chạy đầu tiên.
4. **Đảm bảo chất lượng bằng kiểm thử tự động & đóng gói hoàn chỉnh:** Viết 26 ca kiểm thử tự động bằng **xUnit 2.9.3** phủ kín các phân hệ (bao gồm luồng tự quét thẻ `CheckIn`/`CheckOut` và import CSV máy chấm công) cùng toàn bộ ngoại lệ nghiệp vụ, đồng thời đóng gói thành file thực thi đơn `publish/HRM.ConsoleApp.exe` chạy độc lập trên Windows mà ko cần cài đặt trước .NET SDK.

#### 1.1.3. Phạm vi hệ thống

- **Về chức năng:** Hệ thống tích hợp trọn vẹn 8 nhóm Use Case (`UC01` – `UC08`) trong 1 ứng dụng Console hợp nhất tại `Program.cs` với 3 giao diện theo vai trò: phân hệ Nhân sự (`HRMenu`: quản lý nhân viên, phòng ban, bổ nhiệm quản lý, điều chuyển, hợp đồng), Cổng Nhân viên (`EmployeeMenu`: tự quét thẻ Check-in/Check-out, xem lịch sử công, nộp và theo dõi đơn nghỉ phép) và phân hệ Tiền lương (`PayrollMenu`: đồng bộ dữ liệu máy chấm công `swipe_logs.csv`, duyệt đơn nghỉ phép, tính bảng lương đa hình, khóa sổ và xuất phiếu lương).
- **Về quy tắc nghiệp vụ:** Đáp ứng đầy đủ 8 quy tắc nghiệp vụ cốt lõi (`BR01` – `BR08`), kiểm soát bằng 3 Custom Exceptions chuyên biệt và các tham số động đọc từ `./Data/config.json`.
- **Về giới hạn kỹ thuật:** Đồ án tập trung vào thiết kế hướng đối tượng, kiến trúc phần mềm và độ tin cậy của tầng nghiệp vụ nên sử dụng giao diện dòng lệnh Console (hỗ trợ tiếng Việt UTF-8 đầy đủ) và lưu trữ JSON cục bộ thay cho giao diện Web/Desktop hay SQL Server. Nhờ tách bạch tầng UI khỏi Interface nghiệp vụ, ứng dụng hoàn toàn sẵn sàng thay thế tầng giao diện hoặc cơ sở dữ liệu ở các phiên bản mở rộng sau này.

---

### 1.2. Tác nhân hệ thống và quy trình nghiệp vụ

#### 1.2.1. Danh sách tác nhân (Actors)

Qua khảo sát bài toán quản lý nhân sự và tiền lương, hệ thống xác định 4 tác nhân chính tương tác trực tiếp với ứng dụng qua 3 giao diện phân hệ, đc tổng hợp ở **Bảng 1.1**:

| STT | Tác nhân (Actor) | Vai trò tổ chức | Nhóm chức năng thực hiện | Phân hệ sử dụng |
| :---: | :--- | :--- | :--- | :--- |
| 1 | **Chuyên viên Nhân sự (`HR Staff`)** | Quản trị hồ sơ nhân sự và cơ cấu tổ chức | Thêm mới, cập nhật, cho nghỉ việc nhân viên (`UC01`); tạo phòng ban, xem ds phòng ban, điều chuyển nhân sự giữa các phòng (`UC02`); tạo, gia hạn và chấm dứt hợp đồng lao động (`UC03`). | `HRMenu` |
| 2 | **Nhân viên (`Employee`)** | Người lao động đang hoạt động (`IsActive == true`) | Tự quét thẻ `Check-in` đầu ca và `Check-out` cuối ca, xem lịch sử chấm công cá nhân (`UC05`); tự nộp đơn xin nghỉ phép và theo dõi trạng thái duyệt đơn (`UC06`). | `EmployeeMenu` |
| 3 | **Quản lý / Trưởng phòng (`Manager`)** | Điều hành phòng ban và phê duyệt nhân sự trực thuộc | Theo dõi ds nhân sự trong phòng ban mình phụ trách (`UC02`); xem ds đơn đang chờ (`Pending`) và thực hiện phê duyệt (`Approved`) hoặc từ chối (`Rejected`) đơn xin nghỉ phép (`UC06`). | `HRMenu`, `PayrollMenu` |
| 4 | **Kế toán / Chuyên viên Tiền lương (`Payroll / Accountant`)** | Quản trị dữ liệu chấm công và quyết toán lương | Đồng bộ hàng loạt dữ liệu máy chấm công từ file `swipe_logs.csv`, tra cứu lịch sử công (`UC05`); tính bảng lương tháng cho toàn bộ nhân viên đang làm việc (`UC07`); chốt khóa sổ bảng lương (`LOCKED`) và xuất phiếu lương chi tiết (`UC08`). | `PayrollMenu` |

**Bảng 1.1:** Danh sách tác nhân và phạm vi tương tác trong hệ thống HRM Solution.

*(Lưu ý: Hệ thống cấu hình và lưu trữ tập trung `UC04` đóng vai trò tác nhân hệ thống / dịch vụ nền đc kích hoạt tự động bởi các nghiệp vụ của `HR Staff`, `Employee`, `Manager` và `Payroll / Accountant`.)*

#### 1.2.2. Quy trình nghiệp vụ khép kín 5 giai đoạn

Toàn bộ vòng đời dữ liệu từ lúc tuyển dụng đến khi quyết toán lương hàng tháng đc vận hành theo chuỗi 5 giai đoạn liên kết chặt chẽ:

1. **Giai đoạn 1 — Khởi tạo cấu hình và nạp ngữ cảnh dữ liệu:** Khi khởi chạy `Program.cs`, `AppConfig.Instance` tự động đọc tệp `./Data/config.json` (hoặc sinh tệp mặc định nếu chưa có) để nạp các tham số như tỷ lệ bảo hiểm `10.5%`, trần tăng ca `4.0` giờ/ngày, tối đa `12` ngày phép năm có lương, thuế hợp đồng `10%`, mức phạt đi muộn `50,000` VNĐ và chuẩn `26` ngày công/tháng. Song song đó, `DataContext.Instance` nạp 6 tệp JSON dữ liệu hoặc khởi tạo sẵn 3 phòng ban mẫu (`IT`, `HR`, `ACC`) cùng 4 nhân viên mẫu (`NV-001` đến `NV-004`).
2. **Giai đoạn 2 — Quản trị hồ sơ nhân sự, phòng ban và hợp đồng:** Chuyên viên Nhân sự sử dụng `HRMenu` để tạo phòng ban mới, tiếp nhận nhân viên qua `EmployeeFactory` (tự động kiểm tra định dạng mã, tuổi >= 18, email và các giá trị tài chính), gắn nhân viên vào phòng ban tương ứng, bổ nhiệm tối đa 1 `Manager` cho mỗi phòng (`BR07`) và theo dõi vòng đời hợp đồng lao động (`Contract`).
3. **Giai đoạn 3 — Ghi nhận chấm công và xử lý đơn xin nghỉ phép:** Hàng ngày, nhân viên đang làm việc vào `EmployeeMenu` để tự quét thẻ `CheckIn` đầu ca (lưu bản ghi với `CheckOut = null`) và `CheckOut` cuối ca; ngoài ra kế toán có thể đồng bộ hàng loạt log quét thẻ từ máy chấm công (`./Data/swipe_logs.csv`) qua `PayrollMenu`. Khi có giờ ra, hệ thống kiểm tra `CheckOut > CheckIn` (`BR03`), tách tối đa `8.0` giờ công chính, cắt trần giờ làm thêm tối đa `4.0` giờ/ngày và đánh dấu đi muộn nếu `CheckIn > 08:30`. Đồng thời, nhân viên tự nộp đơn xin nghỉ phép (`ANNUAL`, `SICK`, `UNPAID`) trên `EmployeeMenu` ở trạng thái `Pending` để `Manager` xem xét duyệt hoặc từ chối trên `PayrollMenu` (`BR04`).
4. **Giai đoạn 4 — Tính toán bảng lương tháng đa hình:** Vào cuối kỳ lương `MM/yyyy`, kế toán chạy chức năng tính bảng lương. Hệ thống lọc toàn bộ nhân viên đang làm việc (`IsActive == true`), tổng hợp dữ liệu chấm công và các đơn nghỉ phép có lương đã duyệt của từng người trong tháng, rồi áp dụng đúng chiến lược `ISalaryStrategy` (`FullTimeSalaryStrategy`, `PartTimeSalaryStrategy` hoặc `ContractSalaryStrategy`) để tạo `Payslip` và gom vào `PayrollReport` ở trạng thái bản nháp (`DRAFT`).
5. **Giai đoạn 5 — Chốt khóa sổ bảng lương và xuất phiếu lương:** Sau khi đối soát số liệu, kế toán thực hiện thao tác khóa sổ (`LockPayroll`), chuyển trạng thái `PayrollReport` từ `DRAFT` sang `LOCKED` (`BR08`). Kể từ thời điểm này, mọi hành động quét thẻ chấm công, import log CSV, nộp/duyệt đơn nghỉ phép hoặc tính lại bảng lương trong tháng đã khóa đều bị chặn bởi `PayrollLockedException`. Kế toán đồng thời xuất phiếu lương chi tiết (`PrintReceipt`) gửi từng nhân viên.

---

### 1.3. Biểu đồ và đặc tả Use Cases (UC01 – UC08)

Để trực quan hóa ranh giới hệ thống, sự phân quyền giữa 3 tác nhân và các mối quan hệ phụ thuộc (`«include»`) giữa nhóm nghiệp vụ Nhân sự với nhóm Tiền lương, **Hình 1.1** minh họa biểu đồ Use Case chuẩn UML của toàn hệ thống.

**[Chèn Hình 1.1: Sơ đồ Use Case chuẩn UML (4 tác nhân, UC01–UC08) — `docs/diagrams/01_Hinh_1_1_UseCase_UML.png`]**

Chi tiết tiền điều kiện, luồng xử lý chính và cơ chế kiểm soát ngoại lệ của từng Use Case đc đặc tả đầy đủ tại **Bảng 1.2**:

| Mã UC | Tên Use Case | Tác nhân | Tiền điều kiện & Luồng xử lý chính | Ngoại lệ / Hậu điều kiện & Service |
| :---: | :--- | :--- | :--- | :--- |
| **UC01** | Quản lý hồ sơ nhân viên | `HR Staff` | Phòng ban (`DepartmentId`) đã tồn tại. Người dùng chọn loại NV (`fulltime`, `parttime`, `contract`, `manager`), nhập thông tin; hệ thống gọi `EmployeeFactory.CreateEmployee()`, gắn vào phòng ban, thêm vào `Employees` và lưu JSON. Hỗ trợ sửa, cho nghỉ việc (`Deactivate`), tìm theo tên và lọc theo phòng. | Sai mã `^NV-\d{3}$`, dưới 18 tuổi, sai email, số âm hoặc trùng mã -> ném `InvalidEmployeeDataException`. Phụ trách: `IEmployeeService`, `EmployeeFactory`. |
| **UC02** | Quản lý phòng ban & Điều chuyển | `HR Staff`, `Manager` | `HR Staff` tạo phòng ban (`DepartmentId`, `DepartmentName`), gắn nhân viên, bổ nhiệm `Manager` thuộc phòng ban đó hoặc điều chuyển nhân viên từ phòng nguồn sang phòng đích (`TransferEmployee`). | Nếu phòng ban đã có quản lý khác -> ném `InvalidOperationException` (`BR07`). Cập nhật đồng thời `Employee.DepartmentId` và ds phòng, gọi `SaveHRData()`. Phụ trách: `IDepartmentService`. |
| **UC03** | Quản lý hợp đồng lao động | `HR Staff` | Tạo mới `Contract` (`ContractId`, `Type`, `StartDate`, `EndDate`), gia hạn thêm 1 năm (`Renew()`) hoặc chấm dứt hiệu lực (`Terminate()` chuyển `IsActive = false`). | Trùng mã hợp đồng -> ném `ArgumentException`. Thay đổi trạng thái đc lưu ngay qua `SaveHRData()`. Phụ trách: `IContractService`. |
| **UC04** | Cấu hình & Lưu trữ JSON | Hệ thống (tự động) | Khi khởi tạo ứng dụng, `AppConfig.Instance` nạp `./Data/config.json`; `DataContext.Instance` nạp 6 file JSON hoặc sinh dữ liệu mẫu. Các Service gọi `SaveHRData()` / `SavePayrollData()` sau mỗi cập nhật. | Đảm bảo 1 thể hiện duy nhất (`Singleton` với `Lazy<T>`), tránh xung đột đọc/ghi tệp giữa phân hệ HR và Payroll. |
| **UC05** | Ghi nhận chấm công, Import log & Lịch sử công | `Employee`, `Payroll / Accountant` | Nhân viên đang làm việc (`IsActive == true`) và kỳ lương tháng đó chưa khóa sổ. Nhân viên tự quét thẻ `CheckIn` / `CheckOut` trên `EmployeeMenu`; kế toán có thể đồng bộ hàng loạt log máy chấm công từ `swipe_logs.csv` (`ImportSwipeLogs`, xử lý idempotent) và xem lịch sử công trên `PayrollMenu`. Tầng Service cũng cung cấp `LogAttendance()` cho kịch bản ghi cặp vào/ra trực tiếp. | Tháng đã `LOCKED` -> ném `PayrollLockedException`; nhân viên đã nghỉ việc -> ném `InvalidOperationException`; quét trùng `CheckIn`/`CheckOut`, `CheckOut` khi chưa `CheckIn`, hoặc `CheckOut <= CheckIn` -> ném `AttendanceViolationException`; `OT > 4h` bị cắt trần về `4.0` (`BR03`). Phụ trách: `IPayrollService`. |
| **UC06** | Nộp & Duyệt đơn xin nghỉ phép | `Employee`, `Manager` | Nhân viên đang làm việc và tháng nghỉ chưa bị khóa sổ. Nhân viên tự nộp đơn trên `EmployeeMenu` (chọn loại `ANNUAL`, `SICK`, `UNPAID`, lý do, khoảng ngày `EndDate >= StartDate`, mặc định `Pending`) và xem trạng thái đơn cá nhân. `Manager` duyệt danh sách `Pending` trên `PayrollMenu` và chọn `Approve()` hoặc `Reject()`. | Nếu `EndDate < StartDate` -> ném `ArgumentException`; tháng đã khóa -> ném `PayrollLockedException`. Lưu xuống `leaves.json`. Phụ trách: `IPayrollService`. |
| **UC07** | Tính bảng lương tháng đa hình | `Payroll / Accountant` | Định dạng kỳ lương hợp lệ `MM/yyyy` và tháng đó chưa `LOCKED`. Hệ thống lọc nhân viên `IsActive == true`, lấy công/phép trong tháng, chọn `ISalaryStrategy` tương ứng để tính `Payslip` và cộng dồn `TotalPayout` vào `PayrollReport` (`DRAFT`). | Nếu chạy lại khi còn `DRAFT`, hệ thống xóa `Payslips` cũ trong báo cáo và tính lại sạch sẽ; nếu đã `LOCKED` -> ném `PayrollLockedException`. Phụ trách: `IPayrollService`, `ISalaryStrategy`. |
| **UC08** | Khóa sổ & Xuất phiếu lương | `Payroll / Accountant` | Có dữ liệu `PayrollReport` của tháng (nếu chưa có, hệ thống tự gọi `GenerateMonthlyPayroll()` trước). Kế toán thực hiện `LockPayroll()` chuyển trạng thái sang `LOCKED`, hoặc `ExportPayslip()` để in biên lai chi tiết `PrintReceipt()`. | Sau khi khóa (`BR08`), mọi chỉnh sửa chấm công/duyệt đơn/tính lại đều ném `PayrollLockedException`. Phụ trách: `IPayrollService`, `PayrollReport`, `Payslip`. |

**Bảng 1.2:** Bảng đặc tả chi tiết 8 Use Cases (`UC01` – `UC08`) của hệ thống HRM Solution.

---

### 1.4. Quy tắc nghiệp vụ (BR01 – BR08) và quy ước mã nguồn chung

#### 1.4.1. Danh mục 8 quy tắc nghiệp vụ cốt lõi (BR01 – BR08)

Toàn bộ các ràng buộc miền nghiệp vụ ko chỉ đc mô tả trên tài liệu mà đc hiện thực hóa trực tiếp bằng code và kiểm chứng bởi bộ unit test. **Bảng 1.3** tổng hợp 8 quy tắc nghiệp vụ cùng tham số cấu hình và cơ chế kiểm soát tương ứng:

| Mã Rule | Tên quy tắc | Mô tả chi tiết và ngưỡng thông số | Nơi cài đặt & Kiểm soát trong code |
| :---: | :--- | :--- | :--- |
| **BR01** | Toàn vẹn dữ liệu nhân viên | Mã nhân viên bắt buộc khớp biểu thức chính quy `^NV-\d{3}$` (vd: `NV-001`), họ tên và mã phòng ban ko rỗng, email đúng định dạng, độ tuổi khi gia nhập >= 18 (`DOB.AddYears(18) <= JoinDate`), lương/phụ cấp/đơn giá/hợp đồng >= 0, các tỷ lệ bảo hiểm/thuế nằm trong `[0, 1]`. | `EmployeeFactory.Validate()`, `EmployeeService.Validate()` -> ném `InvalidEmployeeDataException`. |
| **BR02** | Vòng đời hợp đồng lao động | Hợp đồng phải có mã định danh ko rỗng, ko trùng lặp; hỗ trợ gia hạn thời hạn hợp đồng thêm đúng `1` năm (`AddYears(1)`) hoặc chấm dứt hiệu lực (`IsActive = false`). | `Contract.Renew()`, `Contract.Terminate()`, `ContractService`. |
| **BR03** | Chuẩn giờ làm, quét thẻ, trần OT & đi muộn | Giờ `CheckOut` bắt buộc lớn hơn `CheckIn`. Nhân viên tự quét thẻ chỉ đc `CheckIn` 1 lần/ngày, phải `CheckIn` trước mới đc `CheckOut` (tối đa 1 lần/ngày) và nhân viên đã nghỉ việc (`IsActive == false`) ko đc quét thẻ. Thời lượng làm việc tới `8.0` giờ đc tính vào `ActualHours`; phần vượt quá `8.0` giờ là tăng ca (`OtHours`) nhưng bị giới hạn trần tối đa **`4.0` giờ/ngày** (`AppConfig.MaxOvertimeHoursPerDay`). Giờ vào sau **`08:30`** bị đánh dấu đi muộn (`IsLate()`). | `AttendanceRecord.CalculateWorkHours()`, `RecordCheckOut()`, `IsLate()`, `PayrollService.CheckIn()/CheckOut()`, `AppConfig.Instance` -> ném `AttendanceViolationException` / `InvalidOperationException`. |
| **BR04** | Chế độ & trần nghỉ phép năm | Hỗ trợ 3 loại nghỉ: `ANNUAL` (phép năm có lương), `SICK` (nghỉ ốm) và `UNPAID` (ko lương). Ngày kết thúc ko đc trước ngày bắt đầu. Tổng số ngày nghỉ có lương đã duyệt (`Approved` & `IsPaidLeave == true`) đc cộng vào ngày công hưởng lương nhưng ko vượt quá **`12` ngày/năm** (`AppConfig.MaxAnnualPaidLeaveDays`). | `LeaveRequest`, `FullTimeSalaryStrategy`, `AppConfig.Instance`. |
| **BR05** | Lương chuẩn, bảo hiểm & phạt muộn | Nhân viên chính thức (`FullTimeEmployee`, `Manager`) áp dụng chuẩn **`26` ngày công/tháng** (`StandardWorkingDays`), ngày làm có `ActualHours >= 4.0` tính 1 công, hệ số tăng ca **`1.5x`**, trích bảo hiểm bắt buộc **`10.5%`** (`InsuranceRate = 0.105m`) trên lương cơ bản, phạt **`50,000` VNĐ/lần** đi muộn (`LatePenaltyAmount`). | `FullTimeSalaryStrategy`, `AppConfig.Instance`. |
| **BR06** | Thuế thu nhập hợp đồng | Nhân viên hợp đồng (`ContractEmployee`) hưởng thanh toán theo giá trị hợp đồng (`ContractValue`) và bị khấu trừ thuế thu nhập tạm tính **`10%`** (`ContractTaxRate = 0.10m`). Lương thực lĩnh ko đc phép âm (`Math.Max(0m, ...)`). | `ContractSalaryStrategy`, `AppConfig.Instance`. |
| **BR07** | Giới hạn trưởng phòng | Mỗi phòng ban (`Department`) chỉ đc bổ nhiệm tối đa **`1` quản lý (`Manager`)**, đồng thời người đc bổ nhiệm bắt buộc phải thuộc đúng phòng ban đó. | `Department.AssignManager()`, `DepartmentService.AssignManager()` -> ném `InvalidOperationException` / `ArgumentException`. |
| **BR08** | Khóa sổ bảng lương tháng | Sổ lương tháng (`PayrollReport`) khởi tạo ở trạng thái `DRAFT`; khi kế toán chốt sổ sẽ chuyển sang `LOCKED`. Tháng đã `LOCKED` chặn tuyệt đối mọi thao tác quét thẻ `CheckIn`/`CheckOut`, import log CSV, ghi đè chấm công, nộp/duyệt đơn nghỉ phép hoặc chạy lại bảng lương tháng đó. | `PayrollReport.Lock()`, `PayrollService.EnsurePayrollNotLocked()` -> ném `PayrollLockedException`. |

**Bảng 1.3:** Tổng hợp 8 quy tắc nghiệp vụ cốt lõi (`BR01` – `BR08`) và cơ chế cài đặt thực tế.

#### 1.4.2. Quy ước mã định danh và định dạng dùng chung

Để 2 phân hệ HR (TV1) và Payroll (TV2) giao tiếp nhất quán khi lưu JSON và hiển thị trên Console, nhóm thống nhất chuẩn quy ước mã định danh (`docs/QuyUoc_MaDuAn.md`) như **Bảng 1.4**:

| Nhóm quy ước | Ký hiệu / Tiền tố | Định dạng chuẩn | Ví dụ thực tế | Ý nghĩa / Ghi chú |
| :--- | :---: | :--- | :--- | :--- |
| Mã Nhân viên (`Employee`) | `NV-` | `NV-XXX` (3 chữ số) | `NV-001`, `NV-004` | Kiểm tra chặt bằng Regex `^NV-\d{3}$` (`BR01`). |
| Mã Hợp đồng (`Contract`) | `HD-` | `HD-XXX` | `HD-001`, `HD-002` | Định danh duy nhất cho hợp đồng lao động. |
| Mã Phòng ban (`Department`) | *(Viết tắt)* | Chữ in hoa ngắn | `IT`, `HR`, `ACC` | Khởi tạo sẵn 3 phòng ban mẫu khi trống dữ liệu. |
| Mã Ca làm việc (`Shift`) | `S-` | `S1`, `S2`... | `S1` (ngày), `S2` (đêm) | Hỗ trợ phân biệt ca đêm và hệ số `Coefficient`. |
| Mã Chấm công (`AttendanceRecord`) | `ATT-` | `ATT-{MaNV}-{yyyyMMdd}` | `ATT-NV-001-20261202` | Đảm bảo mỗi nhân viên chỉ có 1 bản ghi/ngày. |
| Mã Đơn nghỉ (`LeaveRequest`) | `LR-` | `LR-{MaNV}-{STT}` | `LR-NV-001-001` | Trạng thái enum: `Pending`, `Approved`, `Rejected`. |
| Mã Phiếu lương (`Payslip`) | `PS-` | `PS-{MaNV}-{MMyyyy}` | `PS-NV-001-122026` | Sinh tự động cho mỗi nhân viên trong kỳ lương. |
| Mã Sổ lương (`PayrollReport`) | `PR-` | `PR-{MMyyyy}` | `PR-122026` | Trạng thái chuỗi: `DRAFT` hoặc `LOCKED`. |
| Ngày / Giờ / Kỳ lương / Tiền tệ | — | `dd/MM/yyyy` / `HH:mm` / `MM/yyyy` / `decimal` | `01/12/2026`, `08:30`, `12/2026`, `VND` | Toàn bộ số tiền dùng kiểu `decimal` để tránh sai số dấu phẩy động. |

**Bảng 1.4:** Quy ước đặt mã định danh, trạng thái và định dạng dữ liệu toàn dự án.

---

## Chương 2: Thiết Kế Hướng Đối Tượng Và Kiến Trúc Hệ Thống

### 2.1. Kiến trúc phân tầng (3-Layer Architecture)

Để tách biệt phần giao diện tương tác dòng lệnh khỏi các quy tắc nghiệp vụ phức tạp và cơ chế lưu trữ tệp, hệ thống **HRM Solution** đc tổ chức theo kiến trúc **3 tầng** với nguyên tắc phụ thuộc 1 chiều từ trên xuống (**Top-down Dependency**). Song song đó, tầng giao diện và tầng nghiệp vụ giao tiếp thông qua **4 Interface chuẩn (`IEmployeeService`, `IDepartmentService`, `IContractService`, `IPayrollService`)** nhằm áp dụng triệt để nguyên lý **Dependency Inversion Principle (DIP)**.

**[Chèn Hình 2.1: Sơ đồ kiến trúc phân tầng 3 lớp (3 menu UI) và kết nối `HRM.Tests` (26/26) — `docs/diagrams/02_Hinh_2_1_KienTruc_3Tang.png`]**

Chức năng và ranh giới trách nhiệm của từng tầng đc phân định rõ như sau:

1. **Tầng 1 — Tầng Giao diện (`UI Layer`: `Program.cs`, `HRMenu.cs`, `EmployeeMenu.cs`, `PayrollMenu.cs`):**
   - Đóng vai trò tiếp nhận thao tác từ bàn phím (hỗ trợ chọn nhanh theo STT hoặc nhập mã, hiển thị sẵn danh sách phòng ban và các kỳ lương đang có dữ liệu), kiểm tra định dạng nhập cơ bản (ngày `dd/MM/yyyy`, giờ `HH:mm`, số `decimal`) và trình bày kết quả ra màn hình Console có mã hóa UTF-8.
   - Bắt mọi ngoại lệ domain ném lên từ tầng Logic trong khối `try-catch` để thông báo lỗi thân thiện cho người dùng mà ko làm sập ứng dụng.
   - Đặc biệt, tại `Program.cs` (đóng vai trò **Composition Root**), hệ thống khởi tạo thể hiện duy nhất `DataContext.Instance`, tiêm vào các Service và truyền qua Interface tới cả 3 menu (`HRMenu`, `EmployeeMenu`, `PayrollMenu`):

```csharp
// khởi tạo dữ liệu chung cho cả 2 phân hệ
var context = DataContext.Instance;
IEmployeeService employeeService = new EmployeeService(context);
IDepartmentService departmentService = new DepartmentService(context);
IPayrollService payrollService = new PayrollService(context);

var hrMenu = new HRMenu(employeeService, departmentService);
var employeeMenu = new EmployeeMenu(employeeService, payrollService);
var payrollMenu = new PayrollMenu(payrollService);
```

2. **Tầng 2 — Tầng Nghiệp vụ & Mẫu thiết kế (`Business Logic & Patterns Layer`):**
   - Chứa 4 Service Interfaces (`Services/Interfaces/` kèm record `SwipeImportResult`), 4 lớp triển khai (`EmployeeService`, `DepartmentService`, `ContractService`, `PayrollService`), lớp khởi tạo `EmployeeFactory` (`Factories/`) và hệ thống chiến lược tính lương `ISalaryStrategy` (`Strategies/`).
   - Toàn bộ luồng kiểm soát quy tắc `BR01` – `BR08` đều tập trung tại tầng này và tầng Domain Entities. Nhờ tách sạch `Console.WriteLine` ra khỏi tầng Service, dự án kiểm thử `HRM.Tests` có thể gọi trực tiếp tầng Logic để chạy 26 unit test hoàn toàn tự động mà ko cần giả lập nhập liệu bàn phím.
   - Việc tách Interface ngay từ đầu cũng giúp 2 thành viên TV1 và TV2 phát triển song song 2 phân hệ trên Git mà ko gây xung đột cấu trúc khi ghép vào `Program.cs`.

3. **Tầng 3 — Tầng Thực thể, Ngoại lệ & Dữ liệu/Cấu hình (`Entities, Exceptions & Data/Config Layer`):**
   - Bao gồm 13 lớp thực thể miền nghiệp vụ (`Entities/`), enum `LeaveStatus`, 3 lớp ngoại lệ tùy biến (`Exceptions/`) và 2 lớp `Singleton` là `AppConfig` và `DataContext` (`Config/`).
   - Lớp `DataContext` và `AppConfig` chịu trách nhiệm đọc/ghi toàn bộ dữ liệu xuống 7 tệp JSON trong thư mục tương đối `./Data/` thông qua `System.Text.Json`.

---

### 2.2. Thiết kế thực thể (Entities) và thuộc tính

#### 2.2.1. Nhóm thực thể Nhân sự, Tổ chức và Hợp đồng (Phân hệ HR — TV1)

Phân hệ HR gồm 8 lớp thực thể, đc thiết kế với tính đóng gói cao (hầu hết setter để `private set` hoặc `protected set` kèm `[JsonInclude]` để vừa bảo vệ dữ liệu khỏi bị sửa bừa bãi bên ngoài, vừa cho phép `System.Text.Json` khôi phục từ file JSON). Chi tiết thuộc tính và hành vi từng lớp đc trình bày ở **Bảng 2.1**:

| Tên lớp (Class) | Kế thừa / Đặc điểm | Properties chính (Kiểu dữ liệu C#) | Methods chính & Vai trò nghiệp vụ |
| :--- | :--- | :--- | :--- |
| **`Person`** | `abstract class` | `Id` (`string`), `FullName` (`string`), `DOB` (`DateOnly`), `Email` (`string`), `Phone` (`string`) | `GetAge()` (tính tuổi theo ngày hiện tại), `GetBasicInfo()` (trả về `"{Id} - {FullName}"`). |
| **`Employee`** | `abstract class : Person` (gắn `[JsonPolymorphic]`) | `BaseSalary` (`decimal`), `JoinDate` (`DateOnly`), `DepartmentId` (`string`), `IsActive` (`bool`) | `virtual CalculateBasePay()`, `virtual DisplayInfo()`, `Deactivate()` (`IsActive = false`), `ChangeDepartment(string)`. |
| **`FullTimeEmployee`** | `class : Employee` | `Allowance` (`decimal`), `InsuranceRate` (`decimal`) | `override CalculateBasePay()` (`BaseSalary + Allowance - BaseSalary * InsuranceRate`), `override DisplayInfo()`. |
| **`PartTimeEmployee`** | `class : Employee` | `HourlyRate` (`decimal`) | `override DisplayInfo()` (in thông tin nhân viên bán thời gian). |
| **`ContractEmployee`** | `class : Employee` | `ContractValue` (`decimal`), `TaxRate` (`decimal`), `Contract` (`Contract?`) | `override CalculateBasePay()` (`ContractValue * (1 - TaxRate)`), `override DisplayInfo()`. |
| **`Manager`** | `class : FullTimeEmployee` | `BonusResponsibility` (`decimal`) | `ApproveLeave()`, `AssignRole()` (kế thừa trọn thuộc tính lương/bảo hiểm của nhân viên toàn thời gian). |
| **`Department`** | `class` | `DepartmentId` (`string`), `DepartmentName` (`string`), `ManagerId` (`string`), `Employees` (`IReadOnlyCollection<Employee>`) | `AddEmployee(Employee)`, `RemoveEmployee(string)`, `AssignManager(Manager)` (kiểm tra `BR07` chặn bổ nhiệm trùng quản lý khác). |
| **`Contract`** | `class` | `ContractId` (`string`), `Type` (`string`), `StartDate` (`DateOnly`), `EndDate` (`DateOnly`), `IsActive` (`bool`) | `Renew()` (`EndDate.AddYears(1)`), `Terminate()` (`IsActive = false`). |

**Bảng 2.1:** Danh sách thực thể, thuộc tính và phương thức phân hệ Nhân sự (HR).

#### 2.2.2. Nhóm thực thể Chấm công, Nghỉ phép và Tiền lương (Phân hệ Payroll — TV2)

Phân hệ Chấm công và Tiền lương gồm 5 lớp thực thể và 1 kiểu liệt kê `LeaveStatus`. Các lớp này ko chỉ chứa dữ liệu thuần túy (Anemic Model) mà đóng gói luôn các phép kiểm tra bất biến quan trọng như `CalculateWorkHours()`, `GetLeaveDays()` và `Lock()`. Chi tiết đc tổng hợp tại **Bảng 2.2**:

| Tên lớp / Enum | Vai trò nghiệp vụ | Properties chính (Kiểu dữ liệu C#) | Methods chính & Logic đóng gói |
| :--- | :--- | :--- | :--- |
| **`Shift`** | Ca làm việc và hệ số ca | `ShiftId` (`string`), `ShiftName` (`string`), `StartTime` (`TimeOnly`), `EndTime` (`TimeOnly`), `Coefficient` (`double` = `1.0`) | `IsNightShift()` (trả về `true` nếu `StartTime.Hour >= 22` hoặc `EndTime.Hour <= 6`). |
| **`AttendanceRecord`** | Bản ghi chấm công ngày | `RecordId` (`string`), `EmployeeId` (`string`), `Date` (`DateOnly`), `CheckIn` (`TimeOnly`), `CheckOut` (`TimeOnly?`), `ActualHours` (`double`), `OtHours` (`double`) | Hỗ trợ 2 constructor (đủ vào/ra và chỉ mới `CheckIn` với `CheckOut = null`); `RecordCheckOut(TimeOnly)` (ghi nhận giờ ra kèm rollback nếu vi phạm `BR03`); `CalculateWorkHours()` (kiểm tra `CheckOut > CheckIn`, tách max `8.0h` chuẩn, cắt trần `OT` theo `AppConfig`); `IsLate()` (`CheckIn > 08:30`). |
| **`LeaveStatus`** | `enum` trạng thái đơn | `Pending`, `Approved`, `Rejected` | Đại diện 3 trạng thái vòng đời đơn xin nghỉ phép. |
| **`LeaveRequest`** | Đơn xin nghỉ phép | `RequestId` (`string`), `EmployeeId` (`string`), `StartDate` (`DateOnly`), `EndDate` (`DateOnly`), `LeaveType` (`string`: `ANNUAL`/`SICK`/`UNPAID`), `Reason` (`string`), `Status` (`LeaveStatus`), `IsPaidLeave` (`bool`) | Constructor chặn `endDate < startDate`; `GetLeaveDays()` (`EndDate.DayNumber - StartDate.DayNumber + 1`), `Approve()`, `Reject()`. |
| **`Payslip`** | Phiếu lương tháng cá nhân | `SlipId` (`string`), `EmployeeId` (`string`), `MonthYear` (`string`), `GrossSalary` (`decimal`), `Deductions` (`decimal`), `NetSalary` (`decimal`), `ActualWorkDays` (`double`), `TotalOtHours` (`double`) | `PrintReceipt()` (định dạng chuỗi biên lai tiếng Việt có dấu gồm công, OT, Gross, Khấu trừ và Thực lĩnh). |
| **`PayrollReport`** | Sổ lương tổng hợp tháng | `ReportId` (`string`), `MonthYear` (`string`), `TotalPayout` (`decimal`), `Status` (`string`: `"DRAFT"`/`"LOCKED"`), `Payslips` (`List<Payslip>`) | `AddPayslip(Payslip)` (thêm phiếu và cộng dồn `TotalPayout`), `Lock()` (`Status = "LOCKED"`), `IsLocked()`. |

**Bảng 2.2:** Danh sách thực thể, thuộc tính và phương thức phân hệ Chấm công & Tính lương (Payroll).

#### 2.2.3. Cơ chế lưu trữ đa hình JSON với `[JsonPolymorphic]`

Một điểm kỹ thuật đáng chú ý khi thiết kế `DataContext.Employees` (`List<Employee>`) là trong C#, `System.Text.Json` mặc định chỉ tuần tự hóa các thuộc tính khai báo ở lớp cha trừu tượng `Employee` nếu ko có cấu hình phân biệt kiểu con. Khi nạp lại từ file `employees.json`, hệ thống sẽ mất thông tin lớp con như `HourlyRate` hay `BonusResponsibility`, dẫn tới lỗi khi `PayrollService` chọn chiến lược tính lương.

Để giải quyết triệt để vấn đề này, nhóm sử dụng tính năng **Polymorphic Serialization** tích hợp sẵn trong .NET 8 trên lớp `Employee`:

```csharp
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(FullTimeEmployee), "fulltime")]
[JsonDerivedType(typeof(PartTimeEmployee), "parttime")]
[JsonDerivedType(typeof(ContractEmployee), "contract")]
[JsonDerivedType(typeof(Manager), "manager")]
public abstract class Employee : Person { ... }
```

Nhờ gắn thẻ phân biệt `"$type"`, mỗi bản ghi trong `employees.json` sẽ mang định danh kiểu tương ứng (`"fulltime"`, `"parttime"`, `"contract"`, `"manager"`). Khi khởi động lại ứng dụng, `DataContext.LoadHRData()` tự động khôi phục đúng thể hiện lớp con trong bộ nhớ, bảo đảm tính đa hình hoạt động xuyên suốt trước và sau khi tắt chương trình.

---

### 2.3. Biểu đồ lớp (UML Class Diagrams) và tư duy thiết kế quan hệ

Vì hệ thống có tổng cộng 30 lớp/record/interface/enum, việc dồn toàn bộ vào 1 sơ đồ duy nhất sẽ làm chữ quá nhỏ và rối mắt. Do đó, nhóm tách biểu đồ lớp thành 2 sơ đồ bổ trợ lẫn nhau: **Hình 2.2** mô tả nhóm thực thể miền nghiệp vụ và cây kế thừa; **Hình 2.3** mô tả tầng dịch vụ, các mẫu thiết kế, cấu hình và ngoại lệ.

**[Chèn Hình 2.2: Sơ đồ UML Class 1 — Hệ thống Entities & Quan hệ OOP — `docs/diagrams/03a_Hinh_2_2a_UML_Class_Entities.png`]**

**[Chèn Hình 2.3: Sơ đồ UML Class 2 — Services, Design Patterns, Config & Exceptions — `docs/diagrams/03b_Hinh_2_2b_UML_Class_Services_Patterns.png`]**

Qua 2 sơ đồ lớp trên, nhóm thể hiện rõ tư duy thiết kế các mối quan hệ chuẩn UML sau:

1. **Kế thừa (`Inheritance` — mũi tên tam giác rỗng nét liền `<|--`):** Thiết lập cấu trúc phân cấp 3 tầng `Person` -> `Employee` -> `FullTimeEmployee` / `PartTimeEmployee` / `ContractEmployee`, đồng thời cho `Manager` kế thừa `FullTimeEmployee`. Cách phân cấp này giúp tách thông tin con người cơ bản (`Person`) khỏi thông tin công việc (`Employee`), và tái sử dụng trọn vẹn thuộc tính lương/bảo hiểm cho `Manager` mà ko lặp code.
2. **Kết tập (`Aggregation` — hình thoi rỗng `o--`) giữa `Department` và `Employee`:** Một phòng ban chứa danh sách nhiều nhân viên (`Department.Employees`). Tuy nhiên vòng đời của `Employee` ko bị hủy theo phòng ban: khi điều chuyển nhân viên (`TransferEmployee`) hoặc xóa phòng ban, đối tượng `Employee` vẫn tồn tại độc lập trong `DataContext.Employees` và đc gắn sang phòng ban mới.
3. **Hợp thành (`Composition` — hình thoi đặc `*--`) giữa `PayrollReport` và `Payslip`:** Ngược lại với phòng ban, mỗi `Payslip` là kết quả tính toán gắn liền với kỳ lương của `PayrollReport` chứa nó. Khi `PayrollService` chạy lại bảng lương tháng ở trạng thái `DRAFT`, lệnh `report.Payslips.Clear()` xóa toàn bộ phiếu lương cũ để tính mới; phiếu lương ko có ý nghĩa tồn tại độc lập ngoài báo cáo tháng.
4. **Thực thi giao diện (`Realization` — nét đứt tam giác rỗng `<|..`):** 3 lớp chiến lược (`FullTimeSalaryStrategy`, `PartTimeSalaryStrategy`, `ContractSalaryStrategy`) thực thi `ISalaryStrategy`; 4 lớp dịch vụ (`EmployeeService`, `DepartmentService`, `ContractService`, `PayrollService`) thực thi 4 Interface dịch vụ tương ứng. Đây là nền tảng cho tính đa hình động và nguyên lý **DIP**.
5. **Phụ thuộc (`Dependency` — nét đứt mũi tên thường `..>`):** Thể hiện quan hệ sử dụng hoặc phát sinh ngoại lệ như `EmployeeFactory ..> InvalidEmployeeDataException`, `PayrollService ..> PayrollLockedException`, `PayrollService ..> AttendanceViolationException` (thông qua `AttendanceRecord`) và các Strategy đọc tham số từ `AppConfig`.

---

### 2.4. Biểu đồ tuần tự (Sequence Diagrams) cho 4 luồng nghiệp vụ chính

#### 2.4.1. Luồng 1 — Thêm mới nhân viên qua Factory & Validation (`UC01`)

Luồng này minh họa sự phối hợp giữa tầng UI (`HRMenu`), mẫu khởi tạo (`EmployeeFactory`), 2 dịch vụ HR (`DepartmentService`, `EmployeeService`) và kho dữ liệu tập trung (`DataContext`).

**[Chèn Hình 2.4: Sơ đồ tuần tự 1 — Thêm nhân viên (`EmployeeFactory` & `BR01`) — `docs/diagrams/04_Hinh_2_4_Sequence_1_ThemNhanVien.png`]**

- **Diễn giải luồng chạy:**
  1. Người dùng (`HR Staff`) chọn chức năng thêm nhân viên trên `HRMenu`, nhập loại nhân viên (`fulltime`, `parttime`, `contract`, `manager`) cùng các thuộc tính tương ứng để đóng gói vào record `EmployeeData`.
  2. `HRMenu` gọi phương thức tĩnh `EmployeeFactory.CreateEmployee(type, data)`. Bên trong, `Validate(data)` kiểm tra mã `^NV-\d{3}$`, họ tên, phòng ban, email, tuổi >= 18 và giá trị tiền/tỷ lệ ko âm (`BR01`). Nếu vi phạm, hệ thống ném `InvalidEmployeeDataException` trả ngay về tầng UI để hiển thị lỗi.
  3. Khi đối tượng `Employee` hợp lệ đc trả về, `HRMenu` gọi `DepartmentService.AddEmployee(emp.DepartmentId, emp)` để kiểm tra phòng ban có tồn tại và cập nhật ds nhân sự của phòng, lưu JSON qua `SaveHRData()`.
  4. Tiếp theo, `HRMenu` gọi `EmployeeService.Add(emp)` để kiểm tra trùng mã `Id`, thêm vào danh sách chung `DataContext.Employees` và gọi `SaveHRData()`.
- **Tư duy thiết kế:** Thay vì để `HRMenu` tự viết câu lệnh `switch-case` với `new FullTimeEmployee(...)`, `new Manager(...)`, việc đẩy toàn bộ vào `EmployeeFactory` giúp tầng UI ko bị phụ thuộc vào chữ ký constructor chi tiết của 4 lớp con và tránh lặp lại mã kiểm tra `BR01`.

#### 2.4.2. Luồng 2 — Ghi nhận chấm công tự quét thẻ & Đồng bộ máy chấm công (`UC05`)

Luồng chấm công cho thấy cách hệ thống bảo vệ kỳ lương đã khóa sổ trước khi cho phép ghi nhận vào/ra và tính toán giờ công, giờ làm thêm (`OT`).

**[Chèn Hình 2.5: Sơ đồ tuần tự 2 — Quét thẻ Chấm công & Đồng bộ CSV (`CheckIn`/`CheckOut`, `ImportSwipeLogs`, `BR03`/`BR08`) — `docs/diagrams/06_Hinh_2_6_Sequence_3_ChamCong.png`]**

- **Diễn giải luồng chạy:**
  1. **Quét thẻ 2 bước trên `EmployeeMenu`:** Nhân viên đang hoạt động chọn thẻ của mình (theo STT hoặc mã NV), sau đó chọn mục `1` (`CheckIn`) đầu ca và mục `2` (`CheckOut`) cuối ca. `PayrollService.CheckIn(...)` kiểm tra `EnsurePayrollNotLocked(monthYear)` (`BR08`), kiểm tra `FindActiveEmployeeForSwipe()` (chặn nhân viên đã nghỉ việc bằng `InvalidOperationException`) và chặn quét trùng `CheckIn` trong ngày (`AttendanceViolationException`), rồi tạo `AttendanceRecord` với `CheckOut = null` và lưu `attendances.json`.
  2. Khi tan ca, `PayrollService.CheckOut(...)` kiểm tra khóa sổ, kiểm tra đã có bản ghi `CheckIn` và chưa `CheckOut`, rồi gọi `existing.RecordCheckOut(checkOut)`. Bên trong, `CalculateWorkHours()` (`BR03`) kiểm tra `CheckOut > CheckIn` (nếu sai sẽ rollback lại `CheckOut` cũ và ném `AttendanceViolationException`), tách tối đa `8.0` giờ vào `ActualHours` và đọc `AppConfig.Instance.MaxOvertimeHoursPerDay` (`4.0`) để cắt trần `OtHours`, sau đó lưu `attendances.json` và hiển thị kết quả kèm `record.IsLate()` (`CheckIn > 08:30`).
  3. **Đồng bộ hàng loạt trên `PayrollMenu`:** Kế toán chọn mục `1` (`Import swipe_logs.csv`, hoặc nhấn Enter để `GenerateSampleSwipeLogs()` tự tạo file mẫu `./Data/swipe_logs.csv`). `PayrollService.ImportSwipeLogs(path)` duyệt từng dòng `EmployeeId,Date,Time,Action` (`IN`/`OUT`), gọi lại chính `CheckIn()`/`CheckOut()`, tự bỏ qua bản ghi đã tồn tại (idempotent — đếm vào `Skipped`) và gom các dòng lỗi (`BR03`, tháng `LOCKED`, sai cột...) vào `SwipeImportResult.Errors` mà ko làm dừng cả mẻ đọc. (Ngoài ra, tầng Service vẫn giữ `LogAttendance()` phục vụ ghi đè trực tiếp 1 cặp vào/ra trong kiểm thử tự động.)
- **Tư duy thiết kế:** Đặt hàm `CalculateWorkHours()` và `RecordCheckOut()` (kèm rollback trong `catch`) ngay trong `AttendanceRecord` tuân theo nguyên lý **Information Expert** — thực thể sở hữu dữ liệu `CheckIn`/`CheckOut` tự chịu trách nhiệm giữ cho `ActualHours`/`OtHours` luôn nhất quán ở mọi nơi khởi tạo và mọi luồng nhập (tự quét thẻ, import CSV hay unit test).

#### 2.4.3. Luồng 3 — Nộp & Phê duyệt đơn xin nghỉ phép (`UC06`)

Luồng nghỉ phép tách bạch rõ 2 giai đoạn tương tác của 2 tác nhân khác nhau (`Employee` tự nộp đơn trên `EmployeeMenu` và `Manager` xét duyệt trên `PayrollMenu`), đồng thời bảo toàn tính bất biến trạng thái đơn.

**[Chèn Hình 2.6: Sơ đồ tuần tự 3 — Bổ nhiệm trưởng phòng / Nghỉ phép (`BR07` & `BR04`) — `docs/diagrams/05_Hinh_2_5_Sequence_2_BoNhiemManager.png`]**

- **Diễn giải luồng chạy:**
  1. **Giai đoạn nộp đơn:** Nhân viên sau khi quét thẻ vào `EmployeeMenu` chọn mục `4` (`Nộp đơn xin nghỉ phép`), nhập khoảng ngày nghỉ (`StartDate`, `EndDate`), chọn loại nghỉ (`ANNUAL`, `SICK`, `UNPAID`) và lý do. `PayrollService.SubmitLeaveRequest(...)` kiểm tra khóa sổ tháng bắt đầu và sự tồn tại của nhân viên, rồi khởi tạo `LeaveRequest` (kiểm tra `EndDate >= StartDate`, mặc định `Status = LeaveStatus.Pending`), thêm vào `LeaveRequests` và lưu `leaves.json`. Nhân viên có thể theo dõi trạng thái đơn đã nộp tại mục `5` (`GetLeaveRequests`).
  2. **Giai đoạn phê duyệt:** Quản lý chọn mục `3` tại `PayrollMenu`, xem ds các đơn đang ở trạng thái `LeaveStatus.Pending`, chọn đơn theo STT hoặc mã đơn (`LR-...`) và quyết định Duyệt (`1`) hoặc Từ chối (`2`). `PayrollService.ReviewLeaveRequest(requestId, isApproved)` kiểm tra lại khóa sổ tháng của đơn nghỉ đó (`EnsurePayrollNotLocked`), sau đó gọi phương thức `Approve()` hoặc `Reject()` trên `LeaveRequest` và lưu JSON.
- **Tư duy thiết kế:** Việc kiểm tra `EnsurePayrollNotLocked()` ở cả bước nộp lẫn bước duyệt đơn ngăn chặn tình huống duyệt bổ sung đơn nghỉ có lương cho 1 tháng đã chốt sổ — điều có thể làm sai lệch `paidLeaveDays` giữa dữ liệu gốc và bảng lương đã khóa.

#### 2.4.4. Luồng 4 — Tính bảng lương tháng đa hình & Khóa sổ (`UC07` & `UC08`)

Đây là luồng nghiệp vụ trọng tâm thể hiện sức mạnh của **Strategy Pattern** kết hợp với cấu hình **Singleton**.

**[Chèn Hình 2.7: Sơ đồ tuần tự 4 — Tính lương đa hình & Khóa sổ (`ISalaryStrategy` & `BR08`) — `docs/diagrams/07_Hinh_2_7_Sequence_4_TinhLuong_KhoaSo.png`]**

- **Diễn giải luồng chạy:**
  1. Kế toán chọn mục `4` tại `PayrollMenu` và nhập kỳ lương `MM/yyyy` (hệ thống tự gợi ý các kỳ đang có dữ liệu qua `ReadMonthYear`). `PayrollService.GenerateMonthlyPayroll(monthYear)` gọi `EnsurePayrollNotLocked(monthYear)` (`BR08`) và kiểm tra định dạng tháng/năm hợp lệ.
  2. Service kiểm tra `PayrollReports`: nếu chưa có báo cáo cho tháng đó thì tạo mới ở trạng thái `"DRAFT"`; nếu đã có ở trạng thái `"DRAFT"` thì xóa ds `Payslips` cũ và đặt lại `TotalPayout = 0` để tính lại sạch sẽ.
  3. Service duyệt qua từng nhân viên đang làm việc (`IsActive == true`), lọc ds `Attendances` và `LeaveRequests` đúng tháng/năm của người đó, rồi dùng biểu thức `switch` ánh xạ sang `ISalaryStrategy` phù hợp (`FullTimeSalaryStrategy`, `PartTimeSalaryStrategy`, `ContractSalaryStrategy`).
  4. Mỗi chiến lược gọi `CalculateSalary(...)`, tự đọc các tham số từ `AppConfig.Instance` (`InsuranceRate`, `StandardWorkingDays`, `MaxAnnualPaidLeaveDays`, `ContractTaxRate`, `LatePenaltyAmount`) để trả về `Payslip`. `PayrollReport.AddPayslip(slip)` cộng dồn vào `TotalPayout`, sau đó gọi `SavePayrollData()`.
  5. Khi kế toán chọn mục `5` để khóa sổ (`HandleLockPayroll`), `PayrollService.LockPayroll(monthYear)` gọi `report.Lock()` chuyển trạng thái sang `"LOCKED"` và lưu xuống `payroll_reports.json`. (Nếu tháng đó chưa tính bảng lương, hệ thống tự gọi `GenerateMonthlyPayroll()` trước rồi mới khóa sổ.) Kế toán chọn mục `6` (`HandleExportPayslip`) để in phiếu lương chi tiết cho từng nhân viên.
- **Tư duy thiết kế:** `PayrollService` chỉ đóng vai trò **Context** điều phối vòng lặp và lưu trữ, hoàn toàn ko biết chi tiết công thức tính bảo hiểm `10.5%` hay thuế `10%` bên trong từng chiến lược. Nhờ vậy, mã nguồn tính lương sạch sẽ, dễ kiểm thử độc lập và mở rộng tự nhiên theo nguyên lý Open/Closed.

---

## Chương 3: Ứng Dụng Các Nguyên Lý OOP, SOLID Và Design Patterns

### 3.1. Vận dụng 4 tính chất OOP trong mã nguồn

Thay vì dùng các lớp dữ liệu rỗng chỉ có `get; set;` công khai, dự án hiện thực hóa trọn vẹn cả **4 tính chất cốt lõi của Lập trình Hướng đối tượng**:

1. **Tính Đóng gói (Encapsulation):**
   - Toàn bộ thuộc tính nhạy cảm của nhóm thực thể HR (`Person.Id`, `Employee.IsActive`, `Department.ManagerId`, `Contract.EndDate`) sử dụng `private set` hoặc `protected set` (kèm `[JsonInclude]` cho bộ phân giải JSON), ngăn chặn việc gán đè trạng thái tùy tiện từ bên ngoài.
   - Các thay đổi trạng thái bắt buộc phải đi qua phương thức miền nghiệp vụ có kiểm soát ràng buộc, tiêu biểu như `Employee.Deactivate()`, `Department.AssignManager(manager)` (kiểm tra `BR07`), `AttendanceRecord.RecordCheckOut(checkOut)` & `CalculateWorkHours()` (kiểm tra `CheckOut > CheckIn`, rollback trạng thái nếu lỗi và cắt trần `OT` theo `BR03`), `LeaveRequest.Approve()` / `Reject()` và `PayrollReport.Lock()` (`BR08`).
   - Đặc biệt, `Department` giấu danh sách nội bộ `private readonly List<Employee> _employees = [];` và chỉ phơi bày ra ngoài thuộc tính chỉ đọc `IReadOnlyCollection<Employee> Employees => _employees.AsReadOnly();` để tránh caller bên ngoài gọi `.Add()` hoặc `.Clear()` bỏ qua quy tắc của phòng ban.

2. **Tính Kế thừa (Inheritance):**
   - Xây dựng hệ thống phân cấp 3 tầng nhất quán: `Person` (trừu tượng hóa thông tin cá nhân: `Id`, `FullName`, `DOB`, `Email`, `Phone`, `GetAge()`) -> `Employee` (trừu tượng hóa nhân sự: `BaseSalary`, `JoinDate`, `DepartmentId`, `IsActive`) -> 3 nhóm lao động chính (`FullTimeEmployee`, `PartTimeEmployee`, `ContractEmployee`), và tiếp tục mở rộng `Manager` kế thừa `FullTimeEmployee`.
   - Ngoài ra, 3 lớp ngoại lệ nghiệp vụ (`InvalidEmployeeDataException`, `AttendanceViolationException`, `PayrollLockedException`) cùng kế thừa lớp `Exception` chuẩn của .NET để tích hợp mượt với cơ chế `try-catch` và `Assert.Throws<T>`.

3. **Tính Đa hình (Polymorphism):**
   - **Đa hình tĩnh/động qua ghi đè (`virtual` / `override`):** Lớp `Employee` định nghĩa `public virtual decimal CalculateBasePay() => BaseSalary;` và `public virtual void DisplayInfo()`. Các lớp con (`FullTimeEmployee`, `PartTimeEmployee`, `ContractEmployee`) ghi đè lại bằng từ khóa `override` để tính thu nhập cơ bản và hiển thị đúng loại hình lao động khi duyệt danh sách `List<Employee>`.
   - **Đa hình hành vi qua Interface (`ISalaryStrategy`):** Khi chạy bảng lương cuối tháng, `PayrollService` gọi cùng 1 lời gọi `strategy.CalculateSalary(emp, empAttendances, empLeaves, monthYear)`, nhưng hành vi thực thi tự động thay đổi tùy thuộc nhân viên thuộc loại `FullTimeEmployee`/`Manager`, `PartTimeEmployee` hay `ContractEmployee`.
   - **Đa hình khi lưu/nạp JSON:** Nhờ cặp attribute `[JsonPolymorphic]` và `[JsonDerivedType]` trên `Employee`, danh sách hỗn hợp nhiều loại nhân viên trong bộ nhớ đc tuần tự hóa xuống `employees.json` và khôi phục lại đúng kiểu động ban đầu.

4. **Tính Trừu tượng (Abstraction):**
   - Ở tầng Entity, cả `Person` và `Employee` đều khai báo là `abstract class` vì ngoài đời thực ko có nhân viên "chung chung" ko thuộc loại hợp đồng nào; mọi thực thể cụ thể đều phải khởi tạo thông qua các lớp con hoặc `EmployeeFactory`.
   - Ở tầng Service & Strategy, toàn bộ hành vi nghiệp vụ đc trừu tượng hóa thành 5 giao diện (`IEmployeeService`, `IDepartmentService`, `IContractService`, `IPayrollService`, `ISalaryStrategy`), giúp tầng giao diện Console và bộ kiểm thử chỉ cần làm việc với hợp đồng hành vi mà ko cần biết chi tiết cài đặt bên dưới.

---

### 3.2. Triển khai 3 Design Patterns

#### 3.2.1. Singleton Pattern (`AppConfig` và `DataContext`)

- **Bài toán đặt ra:** Hệ thống có 3 giao diện phân hệ (`HRMenu`, `EmployeeMenu` và `PayrollMenu`) cùng truy xuất vào danh sách nhân viên, chấm công, nghỉ phép và cấu hình lương. Nếu mỗi menu hoặc service tự tạo riêng 1 đối tượng đọc/ghi JSON, dữ liệu trên RAM sẽ ko đồng bộ và dễ xảy ra lỗi xung đột ghi đè file trong `./Data/`.
- **Cách cài đặt trong mã nguồn:** Cả `AppConfig` và `DataContext` đều khai báo `public sealed class`, đặt hàm tạo ở phạm vi `private` để chặn khởi tạo bằng từ khóa `new` từ bên ngoài, đồng thời dùng `Lazy<T>` của .NET để đảm bảo khởi tạo lười (lazy initialization) và an toàn đa luồng (thread-safe).

```csharp
// cấu hình singleton đọc/ghi từ file config.json
public sealed class AppConfig
{
    private static readonly Lazy<AppConfig> _instance = new(() => new AppConfig());
    public static AppConfig Instance => _instance.Value;

    private AppConfig()
    {
        var dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        Directory.CreateDirectory(dataDir);
        _configPath = Path.Combine(dataDir, "config.json");
        LoadConfig();
    }

    public decimal InsuranceRate { get; set; } = 0.105m;      // bảo hiểm 10.5% (br05)
    public double MaxOvertimeHoursPerDay { get; set; } = 4.0; // max ot 4h/ngày (br03)
    public int MaxAnnualPaidLeaveDays { get; set; } = 12;     // max 12 ngày phép/năm (br04)
    public decimal ContractTaxRate { get; set; } = 0.10m;     // thuế contract 10% (br06)
    public decimal LatePenaltyAmount { get; set; } = 50000m;  // phạt đi muộn
    public int StandardWorkingDays { get; set; } = 26;        // ngày công chuẩn/tháng
}
```

- **Lợi ích thiết kế:** Đảm bảo nguyên lý **Single Source of Truth** cho toàn bộ ứng dụng — mọi thay đổi nhân sự bên `HRMenu` đều hiện ngay ở `EmployeeMenu` và `PayrollMenu`, mọi lượt quét thẻ ở `EmployeeMenu` đều đồng bộ tức thì sang `PayrollMenu`, đồng thời tách toàn bộ tham số chính sách ra `config.json` để có thể tinh chỉnh mà ko cần sửa code.

#### 3.2.2. Factory Pattern (`EmployeeFactory` và `EmployeeData`)

- **Bài toán đặt ra:** 4 lớp con nhân viên (`FullTimeEmployee`, `PartTimeEmployee`, `ContractEmployee`, `Manager`) có danh sách tham số constructor khác nhau (ví dụ: `PartTimeEmployee` cần `HourlyRate`, `ContractEmployee` cần `ContractValue` & `TaxRate`, còn `Manager` cần thêm `BonusResponsibility`). Nếu để tầng UI tự `new` trực tiếp, mã kiểm tra hợp lệ `BR01` sẽ bị phân tán và UI bị gắn chặt vào 4 lớp con.
- **Cách cài đặt trong mã nguồn:** Nhóm sử dụng `sealed record EmployeeData` làm DTO đóng gói tham số đầu vào (với giá trị mặc định sạch sẽ cho từng loại) và lớp tĩnh `EmployeeFactory` để tập trung 2 việc: chuẩn hóa/kiểm tra `BR01` qua `Validate(data)`, rồi dùng biểu thức `switch` trả về đúng thể hiện lớp con theo chuỗi `employeeType`.

```csharp
public static class EmployeeFactory {
    public static Employee CreateEmployee(string employeeType, object employeeData) {
        if (employeeData is not EmployeeData data) {
            throw new ArgumentException("Employee data must be an EmployeeData instance.", nameof(employeeData));
        }

        Validate(data);

        return employeeType.Trim().ToLowerInvariant() switch {
            "fulltime" => new FullTimeEmployee(data.Id, data.FullName, data.DOB, data.Email, data.Phone,
                data.BaseSalary, data.JoinDate, data.DepartmentId, data.Allowance, data.InsuranceRate, data.IsActive),
            "parttime" => new PartTimeEmployee(data.Id, data.FullName, data.DOB, data.Email, data.Phone,
                data.BaseSalary, data.JoinDate, data.DepartmentId, data.HourlyRate, data.IsActive),
            "contract" => new ContractEmployee(data.Id, data.FullName, data.DOB, data.Email, data.Phone,
                data.BaseSalary, data.JoinDate, data.DepartmentId, data.ContractValue, data.TaxRate, data.Contract, data.IsActive),
            "manager" => new Manager(data.Id, data.FullName, data.DOB, data.Email, data.Phone,
                data.BaseSalary, data.JoinDate, data.DepartmentId, data.Allowance, data.InsuranceRate,
                data.BonusResponsibility, data.IsActive),
            _ => throw new ArgumentException("Unsupported employee type.", nameof(employeeType))
        };
    }
}
```

- **Lợi ích thiết kế:** Giảm sự phụ thuộc (decoupling) giữa `HRMenu` và các lớp con `Employee`; tập trung toàn bộ quy tắc đầu vào `BR01` (Regex `^NV-\d{3}$`, >= 18 tuổi, Email hợp lệ, giá trị ko âm) vào 1 điểm duy nhất giúp unit test `TC02`, `TC03`, `TC09`, `TC10` kiểm chứng trực tiếp rất gọn.

#### 3.2.3. Strategy Pattern (`ISalaryStrategy` và 3 chiến lược tính lương)

- **Bài toán đặt ra:** Công thức tính thu nhập tổng (`GrossSalary`), các khoản khấu trừ (`Deductions`) và số ngày công chuẩn khác nhau hoàn toàn giữa nhân viên toàn thời gian, bán thời gian và hợp đồng. Nếu viết tất cả vào 1 hàm `Calculate()` dài hàng trăm dòng bằng `if / else` trong `PayrollService`, mỗi lần thay đổi chính sách lương sẽ có nguy cơ làm hỏng công thức của các nhóm khác.
- **Cách cài đặt trong mã nguồn:** Định nghĩa giao diện chung `ISalaryStrategy` và tách thành 3 lớp chiến lược độc lập: `FullTimeSalaryStrategy`, `PartTimeSalaryStrategy` và `ContractSalaryStrategy`. `PayrollService` giữ tham chiếu tới 3 chiến lược và điều phối động trong `GenerateMonthlyPayroll()`.

```csharp
// chọn đúng công thức tính lương theo loại nhân viên
ISalaryStrategy strategy = emp switch
{
    FullTimeEmployee => _fullTimeStrategy,
    PartTimeEmployee => _partTimeStrategy,
    ContractEmployee => _contractStrategy,
    _ => _fullTimeStrategy
};

var payslip = strategy.CalculateSalary(emp, empAttendances, empLeaves, monthYear);
report.AddPayslip(payslip);
```

Chi tiết công thức toán học bên trong 3 chiến lược đc đối chiếu ở **Bảng 3.1**:

| Chiến lược (`ISalaryStrategy`) | Nhóm áp dụng | Công thức tính Thu nhập tổng (`GrossSalary`) | Công thức Khấu trừ (`Deductions`) & Thực lĩnh (`NetSalary`) |
| :--- | :--- | :--- | :--- |
| **`FullTimeSalaryStrategy`** | `FullTimeEmployee` và `Manager` | `dailyRate = BaseSalary / 26`; `hourlyRate = dailyRate / 8`; `actualDays` (số ngày `ActualHours >= 4.0`) + `paidLeaveDays` (tối đa `12` ngày/năm); `Gross = dailyRate * (actualDays + paidLeaveDays) + Allowance + BonusResponsibility (nếu là Manager) + hourlyRate * totalOtHours * 1.5` | `Deductions = BaseSalary * InsuranceRate (10.5%) + lateCount * 50,000`; `Net = Max(0, Round(Gross - Deductions))` |
| **`PartTimeSalaryStrategy`** | `PartTimeEmployee` | `Gross = totalWorkHours * HourlyRate + totalOtHours * HourlyRate * 1.5` (`HourlyRate` mặc định `30,000` nếu null) | `Deductions = 0` (ko trích bảo hiểm bắt buộc); `Net = Round(Gross)` |
| **`ContractSalaryStrategy`** | `ContractEmployee` | `Gross = ContractValue` (trọn gói theo giá trị hợp đồng) | `Deductions = Gross * TaxRate (10%)` (`BR06`); `Net = Max(0, Round(Gross - Deductions))` |

**Bảng 3.1:** Đối chiếu công thức tính lương trong 3 lớp chiến lược `ISalaryStrategy`.

- **Lợi ích thiết kế (OCP & SRP):** Mỗi chiến lược chỉ chịu trách nhiệm cho đúng 1 công thức tính lương (**Single Responsibility**). Khi doanh nghiệp cần bổ sung đối tượng mới — ví dụ Thực tập sinh (`InternEmployee`) hưởng trợ cấp cố định trừ thuế hoặc tính theo ca — lập trình viên chỉ cần thêm lớp `InternEmployee : Employee`, thêm 1 case ở `EmployeeFactory` và tạo mới `InternSalaryStrategy : ISalaryStrategy` mà **ko sửa 1 dòng nào** trong `FullTimeSalaryStrategy`, `PartTimeSalaryStrategy` hay `ContractSalaryStrategy` (**Open/Closed Principle**).

---

### 3.3. Thiết kế xử lý ngoại lệ và 5 quyết định tư duy thiết kế trọng tâm

#### 3.3.1. Hệ thống 3 Custom Exceptions

Thay vì trả về mã lỗi rời rạc (`-1`, `false`) hoặc ném chung chung `new Exception(...)`, nhóm định nghĩa 3 lớp ngoại lệ miền nghiệp vụ riêng biệt tại `HRM.ConsoleApp/Exceptions/` (**Bảng 3.2**):

| Tên lớp Ngoại lệ | Kế thừa | Quy tắc kích hoạt | Nơi phát sinh & Ý nghĩa kiểm soát |
| :--- | :---: | :--- | :--- |
| **`InvalidEmployeeDataException`** | `Exception` (sealed) | `BR01` | Phát sinh tại `EmployeeFactory.Validate()` và `EmployeeService.Validate()` (cùng trường hợp trùng mã NV) khi dữ liệu nhân sự sai định dạng mã `NV-XXX`, dưới 18 tuổi, sai Email hoặc số âm. |
| **`AttendanceViolationException`** | `Exception` | `BR03` | Phát sinh tại `AttendanceRecord.CalculateWorkHours()` (khi `CheckOut <= CheckIn`) và tại `PayrollService.CheckIn()`/`CheckOut()` (khi quét trùng `CheckIn`/`CheckOut` trong ngày hoặc `CheckOut` khi chưa `CheckIn`). |
| **`PayrollLockedException`** | `Exception` | `BR08` | Phát sinh tại `PayrollService.EnsurePayrollNotLocked()` khi cố quét thẻ `CheckIn`/`CheckOut`, import `swipe_logs.csv`, ghi đè chấm công, nộp/duyệt đơn nghỉ hoặc chạy lại bảng lương cho tháng đã chuyển sang trạng thái `LOCKED`. |

**Bảng 3.2:** Tổng hợp 3 lớp ngoại lệ nghiệp vụ tùy biến trong hệ thống.

#### 3.3.2. Phân tích 5 quyết định tư duy thiết kế cốt lõi

Trong quá trình thiết kế và bảo vệ kiến trúc OOP, nhóm đưa ra 5 quyết định kỹ thuật có chủ đích nhằm giữ mã nguồn sạch và bám chuẩn SOLID:

1. **Tại sao `Manager` kế thừa `FullTimeEmployee` thay vì kế thừa trực tiếp `Employee`?**  
   Về bản chất nghiệp vụ, trưởng phòng/quản lý vẫn là nhân viên chính thức toàn thời gian hưởng lương cơ bản, phụ cấp (`Allowance`) và đóng bảo hiểm `10.5%` theo `BR05`, chỉ mở rộng thêm phụ cấp trách nhiệm (`BonusResponsibility`) cùng quyền duyệt nghỉ phép/phân công (`ApproveLeave()`, `AssignRole()`). Việc kế thừa từ `FullTimeEmployee` giúp tái sử dụng trọn vẹn thuộc tính sẵn có và đáp ứng nguyên lý **Liskov Substitution Principle (LSP)**: ở `PayrollService`, biểu thức `FullTimeEmployee => _fullTimeStrategy` tự động khớp luôn cho `Manager`, và bên trong `FullTimeSalaryStrategy` chỉ cần cộng thêm `employee is Manager manager ? manager.BonusResponsibility : 0m` mà ko cần viết thêm 1 lớp `ManagerSalaryStrategy` trùng lặp 90% code.

2. **Tại sao `Employee` đã có `virtual CalculateBasePay()` mà vẫn cần tách riêng `ISalaryStrategy`?**  
   `CalculateBasePay()` chỉ tính mức thu nhập cơ bản tĩnh gắn liền với bản thân thực thể `Employee` (dùng minh họa đa hình ở tầng Entity). Trong khi đó, công thức tính lương cuối tháng (`CalculateSalary`) phụ thuộc nhiều dữ liệu ngoại vi nằm ngoài `Employee` như danh sách chấm công (`ActualHours`, `OtHours`, số lần đi muộn), đơn nghỉ phép có lương (`paidLeaveDays`) và cấu hình động từ `AppConfig`. Nếu nhồi toàn bộ logic đó vào trong `Employee`, thực thể sẽ bị phình to và phụ thuộc ngược vào tầng Config/Service, vi phạm nghiêm trọng **SRP**. Tách ra `ISalaryStrategy` giữ cho Entity gọn nhẹ và phần tính lương dễ thay đổi độc lập.

3. **Tại sao đưa `AppConfig` ra tệp `./Data/config.json` thay vì khai báo hằng số `const` trong code?**  
   Các ngưỡng chính sách như `InsuranceRate` (`0.105m`), `MaxOvertimeHoursPerDay` (`4.0`), `MaxAnnualPaidLeaveDays` (`12`), `ContractTaxRate` (`0.10m`), `LatePenaltyAmount` (`50000m`) và `StandardWorkingDays` (`26`) mang tính nghiệp vụ và có thể thay đổi theo quy định từng năm của doanh nghiệp. Lưu vào `./Data/config.json` qua Singleton `AppConfig` cho phép người quản trị điều chỉnh tham số mà ko phải sửa mã nguồn hay biên dịch lại file `.exe`.

4. **Tại sao tạo 3 Custom Exceptions riêng thay vì dùng `ArgumentException` hoặc `Exception` chung?**  
   Ngoại lệ riêng giúp tầng UI (`HRMenu`, `EmployeeMenu`, `PayrollMenu`) và tầng kiểm thử (`HRM.Tests`) phân biệt rạch ròi giữa lỗi vi phạm quy tắc nghiệp vụ (như `PayrollLockedException` cho `BR08`, `AttendanceViolationException` cho `BR03`, `InvalidEmployeeDataException` cho `BR01`) với các lỗi kỹ thuật ngoài ý muốn của hệ thống như lỗi đọc file I/O hay tham chiếu null. Khi viết test tự động, `Assert.Throws<PayrollLockedException>(...)` đảm bảo chắc chắn hàm văng lỗi đúng nguyên nhân khóa sổ chứ ko phải lỗi sai định dạng hay lỗi khác.

5. **Tại sao các HR Service (`EmployeeService`, `DepartmentService`, `ContractService`) lại thiết kế tới 2 constructor?**  
   Khi chạy ứng dụng thật từ `Program.cs`, các Service dùng constructor nhận `DataContext` (`public EmployeeService(DataContext context)`) để đọc và ghi chung vào `./Data/*.json`. Ngược lại, khi chạy bộ kiểm thử đơn vị của phân hệ HR (`TC01` – `TC10`), constructor ko tham số (`new EmployeeService()`) sử dụng danh sách nội bộ trên RAM (`_localEmployees`, `_localDepartments`, `_localContracts`) nên `_context` bằng `null` và ko ghi ra đĩa cứng. Cách thiết kế này giúp 10 unit test HR chạy hoàn toàn cô lập, nhanh chóng và ko làm bẩn dữ liệu JSON thật của ứng dụng. Còn đối với `PayrollService`, constructor nhận `DataContext? context = null` mặc định dùng `DataContext.Instance` và bộ `PayrollServiceTests` triển khai `IDisposable` với hàm `ResetState()` dọn sạch bộ nhớ sau mỗi test case để đảm bảo tính độc lập tương tự.

---

## Chương 4: Đóng Gói, Kiểm Thử, Quản Trị Git, Minh Chứng AI & Kết Luận

### 4.1. Tổ chức mã nguồn, lưu trữ JSON và đóng gói ứng dụng

#### 4.1.1. Tổ chức cấu trúc Solution (`HRM_Solution.slnx`)

Toàn bộ dự án chạy trên nền tảng **.NET 8.0 (`net8.0`)**, đc quản lý thống nhất trong tệp `HRM_Solution.slnx` gồm 2 project tách biệt: `HRM.ConsoleApp` (ứng dụng chính) và `HRM.Tests` (dự án kiểm thử xUnit `2.9.3`). Thư mục đóng gói `publish/` chứa bản thực thi độc lập, còn thư mục `docs/` lưu tài liệu quy ước mã và minh chứng AI. Cấu trúc cây thư mục thực tế trên nhánh `main` như sau:

```text
HRM_Solution/
├── HRM_Solution.slnx
├── .gitignore                            # bỏ qua bin/, obj/, .vs/, TestResults/
├── README.md
├── docs/
│   ├── QuyUoc_MaDuAn.md                  # quy ước mã NV, PB, HĐ, PS...
│   └── ai_prompts.md                     # nhật ký minh chứng sử dụng AI
├── publish/
│   └── HRM.ConsoleApp.exe                # bản chạy độc lập win-x64 (~64.45 MB)
├── HRM.ConsoleApp/
│   ├── HRM.ConsoleApp.csproj             # target net8.0
│   ├── Program.cs                        # composition root kết nối HRMenu, EmployeeMenu & PayrollMenu
│   ├── Config/                           # AppConfig.cs, DataContext.cs (Singletons)
│   ├── Entities/                         # 13 classes + enum LeaveStatus
│   ├── Exceptions/                       # 3 custom exceptions (BR01, BR03, BR08)
│   ├── Factories/                        # EmployeeFactory.cs (+ record EmployeeData)
│   ├── Strategies/                       # ISalaryStrategy.cs + 3 chiến lược tính lương
│   ├── Services/                         # Interfaces/ (4 + SwipeImportResult) + 4 Services cài đặt
│   └── UI/                               # HRMenu.cs, EmployeeMenu.cs, PayrollMenu.cs
└── HRM.Tests/
    ├── HRM.Tests.csproj                  # target net8.0, xUnit 2.9.3
    ├── EmployeeServiceTests.cs           # 10 unit test phân hệ HR (TC01 - TC10)
    └── PayrollServiceTests.cs            # 16 unit test phân hệ Payroll & Quét thẻ/CSV (TC11 - TC26)
```

#### 4.1.2. Tổ chức dữ liệu JSON tại `./Data/` và dữ liệu mẫu ban đầu

Khi ứng dụng khởi chạy lần đầu tiên, `AppConfig` và `DataContext` sử dụng đường dẫn tương đối `Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data")` để tự động tạo thư mục `./Data/` ngay cạnh file chạy mà ko phụ thuộc đường dẫn cứng của máy lập trình viên. Thư mục `./Data/` quản lý 7 tệp JSON và tệp log CSV đồng bộ máy chấm công:

1. `config.json`: Lưu cấu hình nghiệp vụ (`InsuranceRate`, `MaxOvertimeHoursPerDay`, `MaxAnnualPaidLeaveDays`, `ContractTaxRate`, `LatePenaltyAmount`, `StandardWorkingDays`).
2. `employees.json`, `departments.json`, `contracts.json`: Lưu dữ liệu phân hệ HR (nhân viên lưu kèm thẻ đa hình `"$type"`).
3. `attendances.json`, `leaves.json`, `payroll_reports.json`: Lưu dữ liệu chấm công, đơn xin nghỉ phép và sổ lương tháng.
4. `swipe_logs.csv` *(tự sinh khi dùng tính năng đồng bộ máy chấm công)*: Chứa dữ liệu log quét thẻ mẫu (`EmployeeId,Date,Time,Action`) cho `NV-001` – `NV-004` kèm 1 cặp log lỗi cố ý (`NV-004`, `18:00 IN` -> `08:00 OUT`) để minh họa kiểm soát `BR03`.

Nếu danh sách rỗng ở lần chạy đầu, `DataContext.SeedSampleDataIfEmpty()` tự động nạp sẵn **3 phòng ban** (`IT` — Phòng CNTT, `HR` — Phòng Nhân Sự, `ACC` — Phòng Kế Toán) và **4 nhân viên mẫu** đại diện cho cả 4 lớp con để giảng viên và người dùng có thể kiểm chứng ngay:
- **`NV-001` (Nguyễn Văn An — `Manager`, phòng `IT`):** Lương cơ bản `18,000,000` VNĐ, phụ cấp `1,500,000` VNĐ, phụ cấp trách nhiệm `2,000,000` VNĐ, bảo hiểm `10.5%`.
- **`NV-002` (Trần Thị Bình — `FullTimeEmployee`, phòng `HR`):** Lương cơ bản `14,000,000` VNĐ, phụ cấp `1,000,000` VNĐ, bảo hiểm `10.5%`.
- **`NV-003` (Lê Hoàng Cường — `PartTimeEmployee`, phòng `IT`):** Đơn giá giờ `40,000` VNĐ/giờ.
- **`NV-004` (Phạm Minh Dũng — `ContractEmployee`, phòng `ACC`):** Giá trị hợp đồng `15,000,000` VNĐ, thuế suất `10%`.

#### 4.1.3. Đóng gói chương trình chạy độc lập (`.exe`)

Để thuận tiện trình bày và chạy thử trên mọi máy Windows ko cần cài đặt sẵn .NET 8.0 SDK, nhóm thực hiện lệnh đóng gói self-contained single-file:

```powershell
dotnet publish HRM.ConsoleApp/HRM.ConsoleApp.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ./publish
```

Kết quả thu đc tệp thực thi duy nhất `publish/HRM.ConsoleApp.exe` (kích thước `67,576,441` bytes, khoảng `64.45 MB`), đã kiểm tra chạy trực tiếp tạo thư mục `./Data/` và thoát sạch với mã trả về `0`.

**[Chèn Hình 4.1: Ảnh chụp màn hình chạy demo trực tiếp ứng dụng `HRM.ConsoleApp.exe` (Menu chính, HRMenu, EmployeeMenu, PayrollMenu và kết quả xuất phiếu lương)]**

---

### 4.2. Kiểm thử tự động với xUnit (`26/26 Passed`)

Nhằm chứng minh tính đúng đắn của các thuật toán tính lương, luồng tự quét thẻ `CheckIn`/`CheckOut`, import log CSV máy chấm công, quy tắc `BR01` – `BR08` và cơ chế ném ngoại lệ, nhóm xây dựng **26 ca kiểm thử tự động** bằng framework **xUnit `2.9.3`** trong project `HRM.Tests`:

- **Cô lập dữ liệu kiểm thử:** `EmployeeServiceTests` (`TC01`–`TC10`) sử dụng constructor rỗng của `EmployeeService` / `DepartmentService` nên toàn bộ thao tác chạy trên danh sách RAM nội bộ, ko đụng ổ đĩa. Trong khi đó, `PayrollServiceTests` (`TC11`–`TC26`) triển khai `IDisposable` với hàm `ResetState()` xóa sạch `PayrollReports`, `Attendances`, `LeaveRequests` trước và sau mỗi test case (cùng `try/finally` dọn file CSV tạm và nhân viên tạm) để các ca test ko ảnh hưởng chéo lẫn nhau.
- **Kết quả thực thi:** Khi chạy lệnh `dotnet test --nologo`, toàn bộ **26/26 test cases đều đạt (`Passed: 26, Failed: 0, Skipped: 0`)**. Danh mục chi tiết 26 ca kiểm thử đc liệt kê ở **Bảng 4.1**:

| Mã TC | Tên phương thức kiểm thử (xUnit `[Fact]`) | Phân hệ | Đầu vào / Kịch bản kiểm tra | Kết quả kỳ vọng & Trạng thái |
| :---: | :--- | :---: | :--- | :--- |
| **TC01** | `TC01_AddEmployee_WithValidData_Succeeds` | HR | Thêm `NV-001` với dữ liệu hợp lệ | Lưu thành công, `GetById("NV-001")` khớp đối tượng (**Passed**). |
| **TC02** | `TC02_CreateEmployee_Under18_IsRejected` | HR | Tạo NV có ngày sinh `2010-01-01` (< 18 tuổi) | `EmployeeFactory` ném `InvalidEmployeeDataException` (**Passed**). |
| **TC03** | `TC03_CreateEmployee_InvalidEmail_IsRejected` | HR | Tạo NV có email `"invalid-email"` | `EmployeeFactory` ném `InvalidEmployeeDataException` (**Passed**). |
| **TC04** | `TC04_AssignManager_ToDepartment_Succeeds` | HR | Tạo phòng `D01` và bổ nhiệm `Manager` `NV-001` | Trả về `true`, `Department.ManagerId == "NV-001"` (**Passed**). |
| **TC05** | `TC05_AssignSecondManager_IsRejected` | HR | Bổ nhiệm thêm `Manager` `NV-002` vào `D01` đã có quản lý | Ném `InvalidOperationException` theo `BR07` (**Passed**). |
| **TC06** | `TC06_SearchByName_ReturnsMatchingEmployees` | HR | Tìm kiếm từ khóa `"an"` ko phân biệt hoa thường | Trả về đúng 1 NV khớp tên `"Nguyen An"` (**Passed**). |
| **TC07** | `TC07_GetByDepartment_ReturnsOnlyDepartmentEmployees` | HR | Lọc theo mã phòng `"d01"` (chữ thường) | Trả về đúng nhân viên thuộc phòng `D01` (**Passed**). |
| **TC08** | `TC08_DeactivateEmployee_ChangesActiveStatus` | HR | Cho nghỉ việc (`Deactivate`) nhân viên `NV-001` | Trả về `true`, thuộc tính `IsActive == false` (**Passed**). |
| **TC09** | `TC09_Factory_CreatesFullTimeEmployee` | HR | Truyền loại `"fulltime"` vào `EmployeeFactory` | Trả về đúng kiểu `FullTimeEmployee` (**Passed**). |
| **TC10** | `TC10_Factory_CreatesPartTimeEmployee` | HR | Truyền `"parttime"` kèm `HourlyRate = 50` | Trả về đúng kiểu `PartTimeEmployee` (**Passed**). |
| **TC11** | `TC11_Att_ValidCheckHours_CalculatesCorrectActualHours` | Payroll | Chấm công `NV-001` từ `08:00` đến `16:00` | `ActualHours == 8.0`, `OtHours == 0.0` (**Passed**). |
| **TC12** | `TC12_Att_OutBeforeIn_ThrowsAttendanceViolationException` | Payroll | Chấm công vào `17:00`, ra `08:00` | Ném `AttendanceViolationException` theo `BR03` (**Passed**). |
| **TC13** | `TC13_Att_OT_MaxLimit_CappedAtFourHours` | Payroll | Chấm công từ `08:00` đến `22:00` (`14` giờ, tăng ca `6` giờ) | `ActualHours == 8.0`, `OtHours` bị cắt trần còn `4.0` (**Passed**). |
| **TC14** | `TC14_Leave_Approved_ChangesStatusToApproved` | Payroll | Nộp đơn nghỉ `10/12`–`11/12/2026` rồi duyệt (`true`) | `Status == LeaveStatus.Approved`, `GetLeaveDays() == 2` (**Passed**). |
| **TC15** | `TC15_Leave_ExceedLimit_CappedAtTwelveDays` | Payroll | Duyệt đơn nghỉ phép có lương `15` ngày cho `NV-002` | Tính lương chỉ cộng tối đa `12.0` ngày công (`BR04`) (**Passed**). |
| **TC16** | `TC16_Salary_FullTime_Calculation_CorrectFormula` | Payroll | Chấm 1 ngày công cho `NV-002` và tính lương `12/2026` | `GrossSalary > 0`, `Deductions > 0`, khớp `NetSalary` (**Passed**). |
| **TC17** | `TC17_Salary_PartTime_Calculation_MatchesFormula` | Payroll | Chấm công `NV-003` (`40,000`/h) làm `5` giờ (`08:00`–`13:00`) | `NetSalary == 200,000` VNĐ (**Passed**). |
| **TC18** | `TC18_Payroll_LockCheck_PreventsModification` | Payroll | Khóa sổ `12/2026` rồi chấm công thêm ngày `20/12` | Ném `PayrollLockedException` theo `BR08` (**Passed**). |
| **TC19** | `TC19_Export_Payslip_Success` | Payroll | Xuất phiếu lương `NV-001` kỳ `12/2026` | Chuỗi biên lai chứa `"PHIẾU LƯƠNG"` và `"NV-001"` (**Passed**). |
| **TC20** | `TC20_Contract_TaxDeduction_MatchesTenPercent` | Payroll | Tính lương `12/2026` cho `NV-004` (hợp đồng `15,000,000`) | `Gross == 15,000,000`, `Deductions == 1,500,000`, `Net == 13,500,000` (**Passed**). |
| **TC21** | `TC21_SwipeCard_CheckInAndCheckOut_CalculatesWorkHoursAndCapsOT` | Payroll | `NV-001` quét `CheckIn` `08:00` rồi `CheckOut` `22:00` ngày `07/12/2026` | Sau `CheckIn`: `CheckOut == null`, `ActualHours == 0`; sau `CheckOut`: `ActualHours == 8.0`, `OtHours == 4.0` (**Passed**). |
| **TC22** | `TC22_SwipeCard_CheckOutWithoutCheckIn_ThrowsAttendanceViolationException` | Payroll | Quét `CheckOut` `17:00` ngày `08/12/2026` khi chưa `CheckIn` | Ném `AttendanceViolationException` (**Passed**). |
| **TC23** | `TC23_SwipeCard_DuplicateCheckInSameDay_ThrowsAttendanceViolationException` | Payroll | Quét `CheckIn` lần 2 (`08:15`) trong cùng ngày `09/12/2026` | Ném `AttendanceViolationException` (**Passed**). |
| **TC24** | `TC24_SwipeCard_InactiveEmployeeOrLockedMonth_IsRejected` | Payroll | NV đã nghỉ việc (`NV-999`) quét `CheckIn`, sau đó khóa sổ `12/2026` và `NV-001` quét `CheckIn` | NV nghỉ việc ném `InvalidOperationException`; tháng đã khóa ném `PayrollLockedException` (**Passed**). |
| **TC25** | `TC25_ImportSwipeLogs_ValidAndInvalidRows_ProcessesCleanlyAndIsIdempotent` | Payroll | Import file CSV gồm cặp hợp lệ (`NV-001` `08:00`–`22:00`) và cặp lỗi `BR03` (`NV-002` `18:00`–`08:00`), rồi chạy lại lần 2 | Lần 1: `Imported == 3`, `Skipped == 0`, `Errors.Count == 1`; lần 2 (idempotent): `Imported == 0`, `Skipped == 3`, `Errors.Count == 1` (**Passed**). |
| **TC26** | `TC26_ImportSwipeLogs_LockedMonth_RecordsPayrollLockedError` | Payroll | Khóa sổ `12/2026` rồi import CSV có dòng `CheckIn` ngày `13/12/2026` | `Imported == 0`, `Errors.Count == 1` chứa `"LOCKED"` (**Passed**). |

**Bảng 4.1:** Danh sách chi tiết 26 test cases tự động (`TC01` – `TC26`) trong `HRM.Tests`.

**[Chèn Hình 4.2: Ảnh chụp màn hình chạy lệnh `dotnet test --nologo` hiển thị kết quả `Passed! - Failed: 0, Passed: 26, Skipped: 0, Total: 26`]**

---

### 4.3. Quản trị mã nguồn với Git và phối hợp nhóm

Nhóm sử dụng Git và GitHub (`https://github.com/thivaiv/project-LTHDT`) theo mô hình phân nhánh 3 luồng:
- **Nhánh `tv1`:** Phát triển toàn bộ phân hệ HR (Entities nhân sự, Exceptions, `EmployeeFactory`, HR Services, `HRMenu`, `EmployeeServiceTests`).
- **Nhánh `tv2`:** Phát triển phân hệ Cấu hình, Cổng Nhân viên & Chấm công/Tiền lương (`AppConfig`, `DataContext`, `Shift`/`Attendance`/`Leave`/`Payslip`/`PayrollReport`, `ISalaryStrategy`, `PayrollService`, `EmployeeMenu`, `PayrollMenu`, `PayrollServiceTests`).
- **Nhánh `main`:** Nhánh tích hợp chính thức, tiếp nhận các lượt merge từ `tv1` và `tv2`, đồng bộ cấu trúc thư mục, hạ chuẩn về `.NET 8.0`, bổ sung tài liệu và file đóng gói `.exe`.

Các mốc commit tiêu biểu phản ánh tiến trình xây dựng và tích hợp giữa 2 thành viên đc ghi nhận tại **Bảng 4.2**:

| Commit Hash | Nhánh | Nội dung commit chính | Ý nghĩa trong tiến trình phát triển |
| :---: | :---: | :--- | :--- |
| `4de6a66`, `386b98c` | `tv1` | `Create Exceptions`, `Create EmployeeFactory` | TV1 hoàn thiện ngoại lệ và Factory khởi tạo 4 loại NV. |
| `98eab93` -> `410b04f` | `tv1` | Tạo và cập nhật `EmployeeService`, `DepartmentService`, `ContractService` | TV1 triển khai đủ 3 Interface & Service cho phân hệ HR. |
| `ee83d66`, `853fd7d` | `tv1` | `Create HRmenu`, `Create EmployeeServiceTests` | TV1 hoàn thành giao diện Console HR và 10 test `TC01`–`TC10`. |
| `0dce656`, `f5d6e8c` | `tv2` | Thêm 10 unit test Payroll (`TC11`–`TC20`), tách `config.json` & `IPayrollService` | TV2 hoàn tất phần chấm công/nghỉ phép/tính lương đa hình và bộ test `TC11`–`TC20`. |
| `c7c9b20` | `main` | `<merge> hoàn thiện payroll & 10 tests (tv2)` | Hợp nhất toàn bộ phân hệ Payroll của TV2 vào nhánh `main`. |
| `c831bc9` | `main` | `<merge> tích hợp tv1 + tv2, fix lỗi và đồng bộ dữ liệu chung` | Tích hợp TV1 + TV2 qua `Program.cs`, đồng bộ `DataContext` & đạt 20/20 test pass. |
| `5997536` | `main` | `cập nhật README và tài liệu minh chứng sử dụng AI` | Hoàn thiện `README.md`, kịch bản demo 5 bước và `docs/ai_prompts.md`. |
| `71d954b` | `main` | `thêm file đóng gói HRM.ConsoleApp.exe` | Đưa bản đóng gói độc lập vào `publish/HRM.ConsoleApp.exe` trên GitHub. |

**Bảng 4.2:** Các mốc commit tiêu biểu trên nhánh `tv1`, `tv2` và `main` của kho lưu trữ GitHub.

**[Chèn Hình 4.3: Ảnh chụp đồ thị nhánh / lịch sử commit trên GitHub (`github.com/thivaiv/project-LTHDT`) hoặc lệnh `git log --oneline --graph`]**

---

### 4.4. Minh chứng sử dụng AI có trách nhiệm

Trong quá trình thực hiện đồ án, nhóm có sử dụng công cụ AI làm trợ lý kỹ thuật theo đúng 3 nguyên tắc kiểm soát của môn học:
1. **Tự chủ thiết kế kiến trúc:** Nhóm tự phân tích đề bài, chia 2 phân hệ cho TV1 và TV2, tự chốt sơ đồ lớp, quy ước đặt mã (`docs/QuyUoc_MaDuAn.md`) và 8 quy tắc `BR01`–`BR08` trước khi hỏi AI.
2. **Kiểm chứng bắt buộc mọi đầu ra:** Mọi đoạn code, biểu thức LINQ, cấu hình `System.Text.Json` hay khung unit test có tham khảo AI đều đc thành viên đọc hiểu từng dòng, chỉnh sửa comment tiếng Việt cho sát nghiệp vụ, chạy thử qua CLI và kiểm chứng lại bằng bộ test xUnit.
3. **Minh bạch nhật ký sử dụng (`docs/ai_prompts.md`):** Toàn bộ các nhóm prompt tiêu biểu và cách kiểm chứng lại đc tổng hợp tại **Bảng 4.3**:

| Giai đoạn | Mục tiêu hỏi AI | Kết quả áp dụng & Cách nhóm tự kiểm chứng |
| :--- | :--- | :--- |
| **1. Cấu hình & Lưu trữ** | Gợi ý thiết kế `AppConfig` và `DataContext` theo Singleton để đọc/ghi JSON bằng đường dẫn tương đối `./Data/`. | Đã chạy thử kiểm chứng ứng dụng tự sinh `./Data/` trên máy, giữ nguyên dữ liệu mẫu `NV-001`–`NV-004` sau khi tắt và bật lại app. |
| **2. Áp dụng Patterns** | Triển khai `EmployeeFactory` và tách `ISalaryStrategy` thành 3 lớp chiến lược tính lương (`FullTime`, `PartTime`, `Contract`). | Thành viên tự đối chiếu từng công thức bảo hiểm `10.5%`, thuế `10%`, trần OT `4h/ngày`, kiểm tra toán tử `??` và ép kiểu trong mã nguồn. |
| **3. Tích hợp & Sửa lỗi** | Rà soát lỗi lệch Target Framework giữa `net10.0` và `net8.0`, đồng bộ chữ ký hàm khi merge `tv1` và `tv2` vào `main`. | Đã thống nhất toàn solution về `net8.0`, xử lý sạch xung đột Git và hợp nhất luồng chạy tại `Program.cs`. |
| **4. Kiểm thử tự động** | Hỗ trợ khung test xUnit phủ các ca `TC01`–`TC26` (gồm cả quét thẻ `CheckIn`/`CheckOut` và import CSV), đặc biệt là `Assert.Throws` cho 3 Custom Exceptions. | Chạy thực tế `dotnet test --nologo` thu đc kết quả **26/26 Passed (0 Failed, 0 Skipped)**. |
| **5. Đóng gói & Tài liệu** | Hướng dẫn lệnh `dotnet publish` đóng gói single-file `.exe` (`win-x64`) và chuẩn hóa sơ đồ Mermaid cho slide/báo cáo. | Đã test chạy trực tiếp file `publish/HRM.ConsoleApp.exe` cho exit code `0` và đối chiếu từng tên class/method trên sơ đồ khớp `100%` code thật. |

**Bảng 4.3:** Nhật ký minh chứng sử dụng AI có trách nhiệm trong đồ án HRM Solution.

---

## Kết Luận Và Hướng Phát Triển

### Kết luận

Đồ án **Hệ thống Quản lý Nhân sự & Tính lương (HRM Solution)** đã hoàn thành trọn vẹn toàn bộ yêu cầu phân tích, thiết kế, cài đặt, kiểm thử và đóng gói của môn Lập trình Hướng đối tượng:
- Hiện thực hóa đầy đủ `8` Use Cases (`UC01`–`UC08`) và `8` quy tắc nghiệp vụ (`BR01`–`BR08`) trên kiến trúc **3 tầng** với 3 giao diện tách vai trò (`HRMenu`, `EmployeeMenu`, `PayrollMenu`).
- Vận dụng chuẩn xác **4 tính chất OOP**, các nguyên lý **SOLID** (`SRP`, `OCP`, `LSP`, `DIP`) cùng **3 Design Patterns** (`Singleton`, `Factory`, `Strategy`) và `3` Custom Exceptions chuyên biệt.
- Đảm bảo độ tin cậy thông qua **26/26 ca kiểm thử xUnit thành công**, đóng gói file `.exe` chạy độc lập và lưu vết minh bạch lịch sử Git cùng nhật ký dùng AI.

### Hướng phát triển tương lai

Nhờ kiến trúc phân tầng và sự tách biệt qua các Service Interfaces (`IEmployeeService`, `IDepartmentService`, `IContractService`, `IPayrollService`), hệ thống dễ dàng mở rộng theo 4 hướng mà ko cần viết lại phần lõi nghiệp vụ:
1. **Nâng cấp tầng lưu trữ sang CSDL quan hệ:** Thay thế `DataContext` JSON bằng Entity Framework Core + SQLite/SQL Server chỉ bằng cách cài đặt lại lớp cung cấp dữ liệu phía sau các Interface hiện có.
2. **Bổ sung giao diện đồ họa (Web / Desktop UI):** Giữ nguyên toàn bộ tầng Services, Strategies, Entities để gắn lên giao diện WPF, WinForms hoặc ASP.NET Core Web API/React thay cho Console `HRMenu`/`EmployeeMenu`/`PayrollMenu`.
3. **Tích hợp đầy đủ `Shift.Coefficient` vào công thức chấm công – tính lương:** Liên kết thực thể `Shift` (đã có sẵn thuộc tính `Coefficient` và hàm `IsNightShift()`) vào `AttendanceRecord` để tự động nhân hệ số ca đêm hoặc ca ngày lễ.
4. **Phân quyền đăng nhập theo vai trò (`Role-based Access`):** Bổ sung cơ chế xác thực tài khoản để `HR Staff`, `Manager` và `Accountant` chỉ truy cập đúng chức năng thuộc thẩm quyền của mình khi đăng nhập.
