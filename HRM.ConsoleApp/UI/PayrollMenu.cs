using HRM.ConsoleApp.Config;
using HRM.ConsoleApp.Entities;
using HRM.ConsoleApp.Services.Interfaces;

namespace HRM.ConsoleApp.UI;

// giao diện console cho phần chấm công, nghỉ phép và tính lương

public class PayrollMenu
{
    private readonly IPayrollService _payrollService;
    private readonly DataContext _context;

    public PayrollMenu(IPayrollService payrollService)
    {
        _payrollService = payrollService;
        _context = DataContext.Instance;
    }

    public void Show()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("====================================================");
            Console.WriteLine("       QUẢN LÝ CHẤM CÔNG, NGHỈ PHÉP & TIỀN LƯƠNG    ");
            Console.WriteLine("====================================================");
            Console.WriteLine("1. Ghi nhận chấm công hàng ngày");
            Console.WriteLine("2. Xem lịch sử chấm công");
            Console.WriteLine("3. Nộp đơn xin nghỉ phép");
            Console.WriteLine("4. Duyệt / Từ chối đơn nghỉ phép");
            Console.WriteLine("5. Tính bảng lương tháng");
            Console.WriteLine("6. Khóa sổ bảng lương");
            Console.WriteLine("7. Xem và in phiếu lương");
            Console.WriteLine("0. Back");
            Console.Write("Chọn chức năng (0-7): ");

            var choice = Console.ReadLine()?.Trim();
            if (choice == "0") break;

            try
            {
                switch (choice)
                {
                    case "1": HandleLogAttendance(); break;
                    case "2": HandleViewAttendance(); break;
                    case "3": HandleSubmitLeave(); break;
                    case "4": HandleReviewLeave(); break;
                    case "5": HandleGeneratePayroll(); break;
                    case "6": HandleLockPayroll(); break;
                    case "7": HandleExportPayslip(); break;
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

    // xử lý nhập liệu chấm công
    private void HandleLogAttendance()
    {
        Console.WriteLine("\n--- GHI NHẬN CHẤM CÔNG ---");
        Console.Write("Nhập mã nhân viên (vd: NV-001): ");
        var id = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Ngày làm việc (dd/MM/yyyy, để trống = hôm nay): ");
        var dateStr = Console.ReadLine()?.Trim();
        var date = string.IsNullOrEmpty(dateStr)
            ? DateOnly.FromDateTime(DateTime.Today)
            : DateOnly.ParseExact(dateStr, "dd/MM/yyyy");

        Console.Write("Giờ check-in (HH:mm, vd: 08:00): ");
        var checkIn = TimeOnly.ParseExact(Console.ReadLine()?.Trim() ?? "08:00", "HH:mm");

        Console.Write("Giờ check-out (HH:mm, vd: 17:30): ");
        var checkOut = TimeOnly.ParseExact(Console.ReadLine()?.Trim() ?? "17:30", "HH:mm");

        var record = _payrollService.LogAttendance(id, date, checkIn, checkOut);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[OK] Chấm công thành công! Giờ làm: {record.ActualHours}h | Tăng ca: {record.OtHours}h | Đi muộn: {(record.IsLate() ? "Có" : "Không")}");
        Console.ResetColor();
    }

    // in bảng lịch sử chấm công theo tháng
    private void HandleViewAttendance()
    {
        Console.WriteLine("\n--- LỊCH SỬ CHẤM CÔNG ---");
        Console.Write("Nhập mã nhân viên: ");
        var id = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Nhập tháng/năm (MM/yyyy, vd: 12/2026): ");
        var monthYear = Console.ReadLine()?.Trim() ?? DateTime.Today.ToString("MM/yyyy");

        var list = _payrollService.GetAttendances(id, monthYear);
        if (list.Count == 0)
        {
            Console.WriteLine("Chưa có dữ liệu chấm công trong tháng này.");
            return;
        }

        Console.WriteLine($"\nBảng chấm công của {id} - Tháng {monthYear}:");
        Console.WriteLine($"{"Ngày",-12} | {"Check-in",-10} | {"Check-out",-10} | {"Giờ làm",-8} | {"Tăng ca",-8}");
        Console.WriteLine(new string('-', 58));
        foreach (var item in list)
        {
            Console.WriteLine($"{item.Date:dd/MM/yyyy,-12} | {item.CheckIn,-10} | {item.CheckOut,-10} | {item.ActualHours,-8} | {item.OtHours,-8}");
        }
    }

    // nộp đơn xin nghỉ phép mới
    private void HandleSubmitLeave()
    {
        Console.WriteLine("\n--- NỘP ĐƠN XIN NGHỈ PHÉP ---");
        Console.Write("Nhập mã nhân viên: ");
        var id = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Ngày bắt đầu nghỉ (dd/MM/yyyy): ");
        var start = DateOnly.ParseExact(Console.ReadLine()?.Trim() ?? "", "dd/MM/yyyy");

        Console.Write("Ngày kết thúc nghỉ (dd/MM/yyyy): ");
        var end = DateOnly.ParseExact(Console.ReadLine()?.Trim() ?? "", "dd/MM/yyyy");

        Console.Write("Loại nghỉ (1: Phép năm có lương, 2: Nghỉ ốm, 3: Nghỉ ko lương): ");
        var typeChoice = Console.ReadLine()?.Trim();
        var (leaveType, isPaid) = typeChoice switch
        {
            "2" => ("SICK", true),
            "3" => ("UNPAID", false),
            _ => ("ANNUAL", true)
        };

        Console.Write("Lý do nghỉ: ");
        var reason = Console.ReadLine()?.Trim() ?? "";

        var req = _payrollService.SubmitLeaveRequest(id, start, end, leaveType, reason, isPaid);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[OK] Đã tạo đơn {req.RequestId} ({req.GetLeaveDays()} ngày) | Trạng thái: {req.Status}");
        Console.ResetColor();
    }

    // duyệt hoặc từ chối các đơn nghỉ đang chờ
    private void HandleReviewLeave()
    {
        Console.WriteLine("\n--- DUYỆT ĐƠN XIN NGHỈ PHÉP ---");
        var pending = _context.LeaveRequests.Where(l => l.Status == LeaveStatus.Pending).ToList();
        if (pending.Count == 0)
        {
            Console.WriteLine("Hiện không có đơn nghỉ phép nào đang chờ duyệt.");
            return;
        }

        Console.WriteLine("Danh sách đơn đang chờ:");
        foreach (var r in pending)
        {
            Console.WriteLine($"- {r.RequestId} | NV: {r.EmployeeId} | {r.StartDate:dd/MM} -> {r.EndDate:dd/MM} ({r.GetLeaveDays()} ngày) | {r.LeaveType} | Lý do: {r.Reason}");
        }

        Console.Write("\nNhập mã đơn cần xử lý: ");
        var reqId = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Chọn (1: Duyệt, 2: Từ chối): ");
        var approved = Console.ReadLine()?.Trim() == "1";

        _payrollService.ReviewLeaveRequest(reqId, approved);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[OK] Đơn {reqId} đã đc {(approved ? "DUYỆT" : "TỪ CHỐI")}!");
        Console.ResetColor();
    }

    // tính toán và hiển thị bảng lương toàn công ty
    private void HandleGeneratePayroll()
    {
        Console.WriteLine("\n--- TÍNH BẢNG LƯƠNG THÁNG ---");
        Console.Write("Nhập tháng/năm (MM/yyyy, vd: 12/2026): ");
        var monthYear = Console.ReadLine()?.Trim() ?? DateTime.Today.ToString("MM/yyyy");

        var report = _payrollService.GenerateMonthlyPayroll(monthYear);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"\n=== BẢNG LƯƠNG THÁNG {monthYear} (Trạng thái: {report.Status}) ===");
        Console.WriteLine($"{"Mã NV",-10} | {"Ngày công",-10} | {"Tăng ca",-8} | {"Gross (VND)",-15} | {"Khấu trừ",-12} | {"Thực lĩnh (VND)",-15}");
        Console.WriteLine(new string('-', 80));
        foreach (var s in report.Payslips)
        {
            Console.WriteLine($"{s.EmployeeId,-10} | {s.ActualWorkDays,-10} | {s.TotalOtHours,-8} | {s.GrossSalary,15:N0} | {s.Deductions,12:N0} | {s.NetSalary,15:N0}");
        }
        Console.WriteLine(new string('-', 80));
        Console.WriteLine($"TỔNG QUỸ LƯƠNG CHI TRẢ: {report.TotalPayout:N0} VND");
        Console.ResetColor();
    }

    // chốt và khóa sổ bảng lương tháng
    private void HandleLockPayroll()
    {
        Console.WriteLine("\n--- KHÓA SỔ BẢNG LƯƠNG ---");
        Console.Write("Nhập tháng/năm muốn khóa (MM/yyyy, vd: 12/2026): ");
        var monthYear = Console.ReadLine()?.Trim() ?? DateTime.Today.ToString("MM/yyyy");

        _payrollService.LockPayroll(monthYear);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[OK] Bảng lương tháng {monthYear} đã chuyển sang LOCKED!");
        Console.ResetColor();
    }

    // in phiếu lương chi tiết của 1 nhân viên
    private void HandleExportPayslip()
    {
        Console.WriteLine("\n--- XEM & IN PHIẾU LƯƠNG ---");
        Console.Write("Nhập mã nhân viên: ");
        var id = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Nhập tháng/năm (MM/yyyy, vd: 12/2026): ");
        var monthYear = Console.ReadLine()?.Trim() ?? DateTime.Today.ToString("MM/yyyy");

        var receipt = _payrollService.ExportPayslip(id, monthYear);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine();
        Console.WriteLine(receipt);
        Console.ResetColor();
    }
}
