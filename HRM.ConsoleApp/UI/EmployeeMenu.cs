using HRM.ConsoleApp.Entities;
using HRM.ConsoleApp.Services.Interfaces;

namespace HRM.ConsoleApp.UI;

// cổng tự phục vụ của nhân viên: tự quét thẻ chấm công và tự nộp đơn nghỉ phép

public class EmployeeMenu
{
    private readonly IEmployeeService _employeeService;
    private readonly IPayrollService _payrollService;

    public EmployeeMenu(IEmployeeService employeeService, IPayrollService payrollService)
    {
        _employeeService = employeeService;
        _payrollService = payrollService;
    }

    public void Show()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("====================================================");
            Console.WriteLine("              CỔNG NHÂN VIÊN (SELF-SERVICE)         ");
            Console.WriteLine("====================================================");
            // danh sách nhanh các thẻ đang hoạt động để người dùng chọn theo STT hoặc mã
            Console.WriteLine("Danh sách thẻ nhân viên đang hoạt động:");
            var activeEmps = _employeeService.GetAll().Where(e => e.IsActive).ToList();
            if (activeEmps.Count == 0)
            {
                Console.WriteLine("  (Chưa có nhân viên nào đang hoạt động)");
            }
            else
            {
                for (var i = 0; i < activeEmps.Count; i++)
                {
                    var e = activeEmps[i];
                    Console.WriteLine($"  [{i + 1}] {e.Id} | {e.FullName} ({GetRoleLabel(e)} - Phòng {e.DepartmentId})");
                }
            }

            Console.Write(activeEmps.Count == 0
                ? "Quét thẻ / Nhập mã NV (0 để quay lại): "
                : $"Quét thẻ (nhập STT 1-{activeEmps.Count} hoặc mã NV, 0 để quay lại): ");
            var empId = Console.ReadLine()?.Trim() ?? "";

            if (empId == "0") return;

            Employee? emp = null;
            try
            {
                // chọn theo STT trong danh sách, nếu ko phải số thì tra theo mã
                if (int.TryParse(empId, out var idx) && idx >= 1 && idx <= activeEmps.Count)
                {
                    emp = activeEmps[idx - 1];
                }
                else if (!string.IsNullOrWhiteSpace(empId))
                {
                    // mã nhân viên rỗng thì coi như ko tìm thấy
                    emp = _employeeService.GetById(empId);
                }
            }
            catch (ArgumentException)
            {
                emp = null;
            }

            // chặn nhân viên ko tồn tại hoặc đã nghỉ việc
            if (emp == null || !emp.IsActive)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[LỖI]: Không tìm thấy nhân viên đang làm việc có mã {empId}!");
                Console.ResetColor();
                continue;
            }

            RunSelfService(emp);
        }
    }

    // lấy nhãn loại nhân viên để hiển thị gọn trên màn hình
    private static string GetRoleLabel(Employee emp) => emp switch
    {
        Manager => "Manager",
        FullTimeEmployee => "FullTime",
        PartTimeEmployee => "PartTime",
        ContractEmployee => "Contract",
        _ => "Employee"
    };

    // vòng lặp chức năng sau khi quẹt thẻ thành công
    private void RunSelfService(Employee emp)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine($"Xin chào: {emp.Id} - {emp.FullName}");
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine("1. Quét thẻ Check-in (Vào ca)");
            Console.WriteLine("2. Quét thẻ Check-out (Tan ca)");
            Console.WriteLine("3. Xem lịch sử chấm công cá nhân");
            Console.WriteLine("4. Nộp đơn xin nghỉ phép");
            Console.WriteLine("5. Xem trạng thái đơn nghỉ phép cá nhân");
            Console.WriteLine("0. Đổi thẻ / Quay lại menu chính");
            Console.Write("Chọn chức năng (0-5): ");

            var choice = Console.ReadLine()?.Trim();
            if (choice == "0") break;

            try
            {
                switch (choice)
                {
                    case "1": HandleCheckIn(emp); break;
                    case "2": HandleCheckOut(emp); break;
                    case "3": HandleViewMyAttendance(emp); break;
                    case "4": HandleSubmitMyLeave(emp); break;
                    case "5": HandleViewMyLeaves(emp); break;
                    default:
                        Console.WriteLine("Lựa chọn ko hợp lệ, nhập lại nhé!");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[LỖI]: {ex.Message}");
                Console.ResetColor();
            }
        }
    }

    // quét thẻ vào ca
    private void HandleCheckIn(Employee emp)
    {
        Console.WriteLine("\n--- QUÉT THẺ CHECK-IN ---");
        var date = ReadDate("Ngày làm việc (dd/MM/yyyy, để trống = hôm nay): ");
        var checkIn = ReadTime("Giờ check-in (HH:mm, để trống = bây giờ): ");

        var record = _payrollService.CheckIn(emp.Id, date, checkIn);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[OK] Đã Check-in lúc {record.CheckIn:HH:mm} ngày {record.Date:dd/MM/yyyy} | Đi muộn: {(record.IsLate() ? "Có" : "Không")}");
        Console.ResetColor();
    }

    // quét thẻ tan ca
    private void HandleCheckOut(Employee emp)
    {
        Console.WriteLine("\n--- QUÉT THẺ CHECK-OUT ---");
        var date = ReadDate("Ngày làm việc (dd/MM/yyyy, để trống = hôm nay): ");
        var checkOut = ReadTime("Giờ check-out (HH:mm, để trống = bây giờ): ");

        var record = _payrollService.CheckOut(emp.Id, date, checkOut);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[OK] Đã Check-out lúc {checkOut:HH:mm} | Giờ làm: {record.ActualHours}h | Tăng ca: {record.OtHours}h | Đi muộn: {(record.IsLate() ? "Có" : "Không")}");
        Console.ResetColor();
    }

    // xem lịch sử chấm công của chính mình
    private void HandleViewMyAttendance(Employee emp)
    {
        Console.WriteLine("\n--- LỊCH SỬ CHẤM CÔNG CÁ NHÂN ---");
        Console.Write("Nhập tháng/năm (MM/yyyy, để trống = tháng này): ");
        var monthYear = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(monthYear)) monthYear = DateTime.Today.ToString("MM/yyyy");

        var list = _payrollService.GetAttendances(emp.Id, monthYear);
        if (list.Count == 0)
        {
            Console.WriteLine("Chưa có dữ liệu chấm công trong tháng này.");
            return;
        }

        Console.WriteLine($"\nBảng chấm công của {emp.Id} - Tháng {monthYear}:");
        Console.WriteLine($"{"Ngày",-12} | {"Check-in",-10} | {"Check-out",-10} | {"Giờ làm",-8} | {"Tăng ca",-8}");
        Console.WriteLine(new string('-', 58));
        foreach (var item in list)
        {
            var checkOut = item.CheckOut?.ToString("HH:mm") ?? "Chưa ra";
            Console.WriteLine($"{item.Date:dd/MM/yyyy,-12} | {item.CheckIn,-10} | {checkOut,-10} | {item.ActualHours,-8} | {item.OtHours,-8}");
        }
    }

    // tự nộp đơn xin nghỉ phép
    private void HandleSubmitMyLeave(Employee emp)
    {
        Console.WriteLine("\n--- NỘP ĐƠN XIN NGHỈ PHÉP ---");
        var start = ReadDate("Ngày bắt đầu nghỉ (dd/MM/yyyy): ");
        var end = ReadDate("Ngày kết thúc nghỉ (dd/MM/yyyy): ");

        Console.Write("Loại nghỉ (1: ANNUAL, 2: SICK, 3: UNPAID): ");
        var typeChoice = Console.ReadLine()?.Trim();
        var (leaveType, isPaid) = typeChoice switch
        {
            "2" => ("SICK", true),
            "3" => ("UNPAID", false),
            _ => ("ANNUAL", true)
        };

        Console.Write("Lý do nghỉ: ");
        var reason = Console.ReadLine()?.Trim() ?? "";

        var req = _payrollService.SubmitLeaveRequest(emp.Id, start, end, leaveType, reason, isPaid);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[OK] Đã tạo đơn {req.RequestId} ({req.GetLeaveDays()} ngày) | Loại: {req.LeaveType} | Trạng thái: {req.Status}");
        Console.ResetColor();
    }

    // xem các đơn nghỉ phép đã nộp
    private void HandleViewMyLeaves(Employee emp)
    {
        Console.WriteLine("\n--- ĐƠN NGHỈ PHÉP CỦA TÔI ---");
        var list = _payrollService.GetLeaveRequests(emp.Id);
        if (list.Count == 0)
        {
            Console.WriteLine("Bạn chưa nộp đơn nghỉ phép nào.");
            return;
        }

        Console.WriteLine($"{"Mã đơn",-14} | {"Từ ngày",-12} | {"Đến ngày",-12} | {"Số ngày",-8} | {"Loại",-8} | {"Trạng thái",-10} | Lý do");
        Console.WriteLine(new string('-', 100));
        foreach (var r in list)
        {
            Console.WriteLine($"{r.RequestId,-14} | {r.StartDate:dd/MM/yyyy,-12} | {r.EndDate:dd/MM/yyyy,-12} | {r.GetLeaveDays(),-8} | {r.LeaveType,-8} | {r.Status,-10} | {r.Reason}");
        }
    }

    // đọc ngày, để trống thì lấy hôm nay
    private static DateOnly ReadDate(string prompt)
    {
        Console.Write(prompt);
        var raw = Console.ReadLine()?.Trim();
        return string.IsNullOrEmpty(raw)
            ? DateOnly.FromDateTime(DateTime.Today)
            : DateOnly.ParseExact(raw, "dd/MM/yyyy");
    }

    // đọc giờ, để trống thì lấy giờ hiện tại
    private static TimeOnly ReadTime(string prompt)
    {
        Console.Write(prompt);
        var raw = Console.ReadLine()?.Trim();
        return string.IsNullOrEmpty(raw)
            ? TimeOnly.FromDateTime(DateTime.Now)
            : TimeOnly.ParseExact(raw, "HH:mm");
    }
}
