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
}
