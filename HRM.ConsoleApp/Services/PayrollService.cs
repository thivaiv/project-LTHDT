using System.Globalization;
using HRM.ConsoleApp.Config;
using HRM.ConsoleApp.Entities;
using HRM.ConsoleApp.Exceptions;
using HRM.ConsoleApp.Services.Interfaces;
using HRM.ConsoleApp.Strategies;

namespace HRM.ConsoleApp.Services;

// xử lý chấm công, nghỉ phép và tính lương

public class PayrollService : IPayrollService
{
    private readonly DataContext _context;
    private readonly ISalaryStrategy _fullTimeStrategy;
    private readonly ISalaryStrategy _partTimeStrategy;
    private readonly ISalaryStrategy _contractStrategy;

    public PayrollService(DataContext? context = null)
    {
        _context = context ?? DataContext.Instance;
        _fullTimeStrategy = new FullTimeSalaryStrategy();
        _partTimeStrategy = new PartTimeSalaryStrategy();
        _contractStrategy = new ContractSalaryStrategy();
    }

    // check xem tháng này khóa sổ chưa
    private void EnsurePayrollNotLocked(string monthYear)
    {
        var report = _context.PayrollReports.FirstOrDefault(r => r.MonthYear == monthYear);
        if (report != null && report.IsLocked())
        {
            throw new PayrollLockedException($"Bảng lương tháng {monthYear} đã bị khóa (LOCKED), không thể chỉnh sửa dữ liệu!");
        }
    }

    // chấm công
    public AttendanceRecord LogAttendance(string employeeId, DateOnly date, TimeOnly checkIn, TimeOnly checkOut)
    {
        var monthYear = $"{date.Month:D2}/{date.Year}";
        EnsurePayrollNotLocked(monthYear);

        var emp = _context.Employees.FirstOrDefault(e => e.Id == employeeId);
        if (emp == null)
        {
            throw new ArgumentException($"Không tìm thấy nhân viên có mã {employeeId}");
        }

        // nếu ngày đó chấm rồi thì ghi đè
        _context.Attendances.RemoveAll(a => a.EmployeeId == employeeId && a.Date == date);

        var recordId = $"ATT-{employeeId}-{date:yyyyMMdd}";
        var record = new AttendanceRecord(recordId, employeeId, date, checkIn, checkOut);

        _context.Attendances.Add(record);
        _context.SavePayrollData();

        return record;
    }

    // tìm nhân viên đang hoạt động hợp lệ để quét thẻ
    private Employee FindActiveEmployeeForSwipe(string employeeId)
    {
        var emp = _context.Employees.FirstOrDefault(e => string.Equals(e.Id, employeeId, StringComparison.OrdinalIgnoreCase));
        if (emp == null)
        {
            throw new ArgumentException($"Không tìm thấy nhân viên có mã {employeeId}");
        }

        // nhân viên đã nghỉ việc thì ko cho chấm công
        if (!emp.IsActive)
        {
            throw new InvalidOperationException($"Nhân viên {emp.Id} đã nghỉ việc, không thể quét thẻ chấm công!");
        }

        return emp;
    }

    // nhân viên tự quét thẻ check-in đầu ca
    public AttendanceRecord CheckIn(string employeeId, DateOnly date, TimeOnly checkIn)
    {
        EnsurePayrollNotLocked($"{date.Month:D2}/{date.Year}");
        var emp = FindActiveEmployeeForSwipe(employeeId);

        var existing = _context.Attendances.FirstOrDefault(a =>
            string.Equals(a.EmployeeId, emp.Id, StringComparison.OrdinalIgnoreCase) && a.Date == date);

        // mỗi ngày chỉ đc quét check-in 1 lần
        if (existing != null)
        {
            throw new AttendanceViolationException($"Nhân viên {emp.Id} đã quét thẻ Check-in ngày {date:dd/MM/yyyy} lúc {existing.CheckIn:HH:mm} rồi!");
        }

        var record = new AttendanceRecord($"ATT-{emp.Id}-{date:yyyyMMdd}", emp.Id, date, checkIn);
        _context.Attendances.Add(record);
        _context.SavePayrollData();

        return record;
    }

    // nhân viên tự quét thẻ check-out cuối ca
    public AttendanceRecord CheckOut(string employeeId, DateOnly date, TimeOnly checkOut)
    {
        EnsurePayrollNotLocked($"{date.Month:D2}/{date.Year}");
        var emp = FindActiveEmployeeForSwipe(employeeId);

        var existing = _context.Attendances.FirstOrDefault(a =>
            string.Equals(a.EmployeeId, emp.Id, StringComparison.OrdinalIgnoreCase) && a.Date == date);

        // phải check-in trước rồi mới đc check-out
        if (existing == null)
        {
            throw new AttendanceViolationException($"Nhân viên {emp.Id} chưa quét thẻ Check-in ngày {date:dd/MM/yyyy}!");
        }

        // mỗi ngày chỉ đc quét check-out 1 lần
        if (existing.CheckOut.HasValue)
        {
            throw new AttendanceViolationException($"Nhân viên {emp.Id} đã quét thẻ Check-out ngày {date:dd/MM/yyyy} lúc {existing.CheckOut.Value:HH:mm} rồi!");
        }

        existing.RecordCheckOut(checkOut);
        _context.SavePayrollData();

        return existing;
    }

    // nộp đơn nghỉ
    public LeaveRequest SubmitLeaveRequest(string employeeId, DateOnly startDate, DateOnly endDate, string leaveType, string reason, bool isPaid)
    {
        var monthYear = $"{startDate.Month:D2}/{startDate.Year}";
        EnsurePayrollNotLocked(monthYear);

        var emp = _context.Employees.FirstOrDefault(e => e.Id == employeeId);
        if (emp == null)
        {
            throw new ArgumentException($"Không tìm thấy nhân viên có mã {employeeId}");
        }

        var requestId = $"LR-{employeeId}-{_context.LeaveRequests.Count + 1:D3}";
        var request = new LeaveRequest(requestId, employeeId, startDate, endDate, leaveType, reason, isPaid);

        _context.LeaveRequests.Add(request);
        _context.SavePayrollData();

        return request;
    }

    // duyệt hoặc từ chối đơn
    public void ReviewLeaveRequest(string requestId, bool isApproved)
    {
        var request = _context.LeaveRequests.FirstOrDefault(r => r.RequestId == requestId);
        if (request == null)
        {
            throw new ArgumentException($"Không tìm thấy đơn nghỉ phép {requestId}");
        }

        var monthYear = $"{request.StartDate.Month:D2}/{request.StartDate.Year}";
        EnsurePayrollNotLocked(monthYear);

        if (isApproved) request.Approve();
        else request.Reject();

        _context.SavePayrollData();
    }

    public List<AttendanceRecord> GetAttendances(string employeeId, string monthYear)
    {
        var parts = monthYear.Split('/');
        var month = int.Parse(parts[0]);
        var year = int.Parse(parts[1]);

        return _context.Attendances
            .Where(a => a.EmployeeId == employeeId && a.Date.Month == month && a.Date.Year == year)
            .OrderBy(a => a.Date)
            .ToList();
    }

    public List<LeaveRequest> GetLeaveRequests(string employeeId)
    {
        return _context.LeaveRequests
            .Where(l => l.EmployeeId == employeeId)
            .OrderByDescending(l => l.StartDate)
            .ToList();
    }

    // tính bảng lương tháng cho toàn bộ nhân viên đang làm việc
    public PayrollReport GenerateMonthlyPayroll(string monthYear)
    {
        EnsurePayrollNotLocked(monthYear);

        var parts = monthYear.Split('/');
        if (parts.Length != 2 || !int.TryParse(parts[0], out var month) || !int.TryParse(parts[1], out var year) || month < 1 || month > 12)
        {
            throw new ArgumentException("Định dạng tháng/năm ko hợp lệ, phải là MM/yyyy");
        }

        var reportId = $"PR-{monthYear.Replace("/", "")}";
        var report = _context.PayrollReports.FirstOrDefault(r => r.MonthYear == monthYear);
        if (report == null)
        {
            report = new PayrollReport(reportId, monthYear);
            _context.PayrollReports.Add(report);
        }
        else
        {
            report.Payslips.Clear();
            report.TotalPayout = 0;
        }

        foreach (var emp in _context.Employees.Where(e => e.IsActive))
        {
            var empAttendances = _context.Attendances
                .Where(a => a.EmployeeId == emp.Id && a.Date.Month == month && a.Date.Year == year)
                .ToList();

            var empLeaves = _context.LeaveRequests
                .Where(l => l.EmployeeId == emp.Id && l.StartDate.Month == month && l.StartDate.Year == year)
                .ToList();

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
        }

        _context.SavePayrollData();
        return report;
    }

    // khóa sổ bảng lương tháng
    public void LockPayroll(string monthYear)
    {
        var report = _context.PayrollReports.FirstOrDefault(r => r.MonthYear == monthYear)
            ?? GenerateMonthlyPayroll(monthYear);

        report.Lock();
        _context.SavePayrollData();
    }

    // xuất phiếu lương chi tiết của 1 nhân viên
    public string ExportPayslip(string employeeId, string monthYear)
    {
        var report = _context.PayrollReports.FirstOrDefault(r => r.MonthYear == monthYear)
            ?? GenerateMonthlyPayroll(monthYear);

        var slip = report.Payslips.FirstOrDefault(p => p.EmployeeId == employeeId);
        if (slip == null)
        {
            throw new ArgumentException($"Không tìm thấy phiếu lương cho nhân viên {employeeId} trong tháng {monthYear}");
        }

        return slip.PrintReceipt();
    }

    // giả lập máy chấm công sinh file log csv mẫu
    public string GenerateSampleSwipeLogs(string? filePath = null)
    {
        var targetPath = string.IsNullOrWhiteSpace(filePath)
            ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "swipe_logs.csv")
            : filePath;

        var dir = Path.GetDirectoryName(targetPath);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

        // chỉ sinh file mẫu khi chưa có
        if (!File.Exists(targetPath))
        {
            var lines = new List<string>
            {
                "EmployeeId,Date,Time,Action",
                "NV-001,2026-12-01,08:00,IN",
                "NV-001,2026-12-01,17:30,OUT",
                "NV-001,2026-12-02,08:45,IN",
                "NV-001,2026-12-02,17:30,OUT",
                "NV-002,2026-12-01,08:00,IN",
                "NV-002,2026-12-01,22:00,OUT",
                "NV-002,2026-12-02,08:00,IN",
                "NV-002,2026-12-02,17:00,OUT",
                "NV-003,2026-12-01,08:00,IN",
                "NV-003,2026-12-01,13:00,OUT",
                "NV-003,2026-12-02,13:00,IN",
                "NV-003,2026-12-02,19:00,OUT",
                "NV-004,2026-12-01,08:15,IN",
                "NV-004,2026-12-01,17:15,OUT",
                // cặp log lỗi cố ý để demo xử lý br03
                "NV-004,2026-12-10,18:00,IN",
                "NV-004,2026-12-10,08:00,OUT"
            };

            File.WriteAllLines(targetPath, lines);
        }

        return targetPath;
    }

    // import hàng loạt log quét thẻ từ file csv
    public SwipeImportResult ImportSwipeLogs(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            throw new FileNotFoundException($"Không tìm thấy file log chấm công: {filePath}", filePath);
        }

        var lines = File.ReadAllLines(filePath);
        int imported = 0, skipped = 0;
        var errors = new List<string>();

        for (var i = 0; i < lines.Length; i++)
        {
            var lineNo = i + 1;
            var trimmed = lines[i].Trim();

            // bỏ qua dòng trống và dòng tiêu đề
            if (trimmed.Length == 0) continue;
            if (lineNo == 1 && trimmed.StartsWith("EmployeeId", StringComparison.OrdinalIgnoreCase)) continue;

            var parts = trimmed.Split(',');
            if (parts.Length != 4)
            {
                errors.Add($"Dòng {lineNo}: Sai định dạng cột (cần 4 cột EmployeeId,Date,Time,Action)");
                continue;
            }

            var empId = parts[0].Trim();
            var dateStr = parts[1].Trim();
            var timeStr = parts[2].Trim();
            var action = parts[3].Trim();

            try
            {
                var date = DateOnly.ParseExact(dateStr, ["yyyy-MM-dd", "dd/MM/yyyy"], CultureInfo.InvariantCulture, DateTimeStyles.None);
                var time = TimeOnly.ParseExact(timeStr, ["HH:mm", "H:mm"], CultureInfo.InvariantCulture, DateTimeStyles.None);

                var existing = _context.Attendances.FirstOrDefault(a =>
                    string.Equals(a.EmployeeId, empId, StringComparison.OrdinalIgnoreCase) && a.Date == date);

                if (action.Equals("IN", StringComparison.OrdinalIgnoreCase))
                {
                    // đã có check-in trong ngày thì bỏ qua
                    if (existing != null) { skipped++; continue; }
                    CheckIn(empId, date, time);
                    imported++;
                }
                else if (action.Equals("OUT", StringComparison.OrdinalIgnoreCase))
                {
                    // đã có check-out trong ngày thì bỏ qua
                    if (existing != null && existing.CheckOut.HasValue) { skipped++; continue; }
                    CheckOut(empId, date, time);
                    imported++;
                }
                else
                {
                    throw new ArgumentException($"Hành động không hợp lệ '{action}' (chỉ nhận IN hoặc OUT)");
                }
            }
            catch (Exception ex)
            {
                errors.Add($"Dòng {lineNo}: {ex.Message}");
            }
        }

        return new SwipeImportResult(imported, skipped, errors);
    }
}
