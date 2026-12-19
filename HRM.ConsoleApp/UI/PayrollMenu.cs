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
            Console.WriteLine("=====================================================================");
            Console.WriteLine("  QUẢN LÝ TIỀN LƯƠNG & DUYỆT NGHỈ PHÉP (ACCOUNTANT / MANAGER)");
            Console.WriteLine("=====================================================================");
            Console.WriteLine("1. Đồng bộ dữ liệu máy chấm công (Import swipe_logs.csv)");
            Console.WriteLine("2. Xem lịch sử chấm công nhân viên");
            Console.WriteLine("3. Duyệt / Từ chối đơn nghỉ phép");
            Console.WriteLine("4. Tính bảng lương tháng");
            Console.WriteLine("5. Khóa sổ bảng lương");
            Console.WriteLine("6. Xem và in phiếu lương");
            Console.WriteLine("0. Back");
            Console.Write("Chọn chức năng (0-6): ");

            var choice = Console.ReadLine()?.Trim();
            if (choice == "0") break;

            try
            {
                switch (choice)
                {
                    case "1": HandleImportSwipeLogs(); break;
                    case "2": HandleViewAttendance(); break;
                    case "3": HandleReviewLeave(); break;
                    case "4": HandleGeneratePayroll(); break;
                    case "5": HandleLockPayroll(); break;
                    case "6": HandleExportPayslip(); break;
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

    // đồng bộ hàng loạt dữ liệu quét thẻ từ file csv
    private void HandleImportSwipeLogs()
    {
        Console.WriteLine("\n--- ĐỒNG BỘ DỮ LIỆU MÁY CHẤM CÔNG ---");
        Console.Write("Đường dẫn file CSV (Enter = dùng/tạo mẫu ./Data/swipe_logs.csv): ");
        var input = Console.ReadLine()?.Trim();
        var path = string.IsNullOrEmpty(input) ? _payrollService.GenerateSampleSwipeLogs() : input;

        var result = _payrollService.ImportSwipeLogs(path);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[OK] Đọc file {path} | Thành công: {result.Imported} | Bỏ qua (đã có): {result.Skipped} | Lỗi: {result.Errors.Count}");
        Console.ResetColor();

        if (result.Errors.Count > 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            foreach (var err in result.Errors)
            {
                Console.WriteLine($"  - {err}");
            }
            Console.ResetColor();
        }
    }

    // in bảng lịch sử chấm công theo tháng
    private void HandleViewAttendance()
    {
        Console.WriteLine("\n--- LỊCH SỬ CHẤM CÔNG ---");
        var id = SelectEmployeeId("Nhập mã nhân viên");
        var monthYear = ReadMonthYear("Nhập tháng/năm (MM/yyyy, vd: 12/2026)");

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
            var outText = item.CheckOut?.ToString("HH:mm") ?? "Chưa ra";
            Console.WriteLine($"{item.Date:dd/MM/yyyy,-12} | {item.CheckIn,-10} | {outText,-10} | {item.ActualHours,-8} | {item.OtHours,-8}");
        }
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
        for (var i = 0; i < pending.Count; i++)
        {
            var r = pending[i];
            Console.WriteLine($"  [{i + 1}] {r.RequestId} | NV: {r.EmployeeId} | {r.StartDate:dd/MM} -> {r.EndDate:dd/MM} ({r.GetLeaveDays()} ngày) | {r.LeaveType} | Lý do: {r.Reason}");
        }

        Console.Write($"\nChọn đơn cần xử lý (nhập STT 1-{pending.Count} hoặc mã đơn): ");
        var raw = Console.ReadLine()?.Trim() ?? "";
        // nhập số thì hiểu là STT, còn lại coi như mã đơn
        var reqId = int.TryParse(raw, out var idx) && idx >= 1 && idx <= pending.Count
            ? pending[idx - 1].RequestId
            : raw;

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
        var monthYear = ReadMonthYear("Nhập tháng/năm (MM/yyyy, vd: 12/2026)");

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
        var monthYear = ReadMonthYear("Nhập tháng/năm muốn khóa (MM/yyyy, vd: 12/2026)");

        _payrollService.LockPayroll(monthYear);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[OK] Bảng lương tháng {monthYear} đã chuyển sang LOCKED!");
        Console.ResetColor();
    }

    // in phiếu lương chi tiết của 1 nhân viên
    private void HandleExportPayslip()
    {
        Console.WriteLine("\n--- XEM & IN PHIẾU LƯƠNG ---");
        var id = SelectEmployeeId("Nhập mã nhân viên");
        var monthYear = ReadMonthYear("Nhập tháng/năm (MM/yyyy, vd: 12/2026)");

        var receipt = _payrollService.ExportPayslip(id, monthYear);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine();
        Console.WriteLine(receipt);
        Console.ResetColor();
    }

    // in danh sách nhân viên có STT để chọn nhanh theo STT hoặc mã NV
    private string SelectEmployeeId(string prompt)
    {
        var emps = _context.Employees;
        for (var i = 0; i < emps.Count; i++)
        {
            var e = emps[i];
            Console.WriteLine($"  [{i + 1}] {e.Id} | {e.FullName} | Phòng {e.DepartmentId} | {(e.IsActive ? "Đang làm" : "Đã nghỉ")}");
        }

        Console.Write($"{prompt} (nhập STT 1-{emps.Count} hoặc mã NV): ");
        var raw = Console.ReadLine()?.Trim() ?? "";

        return int.TryParse(raw, out var idx) && idx >= 1 && idx <= emps.Count
            ? emps[idx - 1].Id
            : raw;
    }

    // đọc tháng/năm, hiển thị sẵn các kỳ đang có dữ liệu để người dùng khỏi phải nhớ
    private string ReadMonthYear(string prompt)
    {
        var months = _context.Attendances
            .Select(a => $"{a.Date.Month:D2}/{a.Date.Year}")
            .Concat(_context.PayrollReports.Select(r => r.MonthYear))
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .Distinct()
            // sắp xếp theo đúng thứ tự thời gian (năm rồi tới tháng)
            .OrderBy(m =>
            {
                var parts = m.Split('/');
                return parts.Length == 2 && int.TryParse(parts[1], out var year) && int.TryParse(parts[0], out var month)
                    ? year * 100 + month
                    : int.MaxValue;
            })
            .ToList();

        if (months.Count > 0)
        {
            Console.WriteLine($"Các kỳ đang có dữ liệu: {string.Join(", ", months)}");
        }

        Console.Write($"{prompt} (để trống = {DateTime.Today:MM/yyyy}): ");
        var raw = Console.ReadLine()?.Trim();

        // để trống thì lấy tháng hiện tại
        return string.IsNullOrWhiteSpace(raw) ? DateTime.Today.ToString("MM/yyyy") : raw;
    }
}
