using HRM.ConsoleApp.Config;
using HRM.ConsoleApp.Entities;
using HRM.ConsoleApp.Exceptions;
using HRM.ConsoleApp.Services;
using HRM.ConsoleApp.Services.Interfaces;
using Xunit;

namespace HRM.Tests;

// 10 unit test cho phần chấm công, nghỉ phép và tính lương

public class PayrollServiceTests : IDisposable
{
    private readonly IPayrollService _payrollService;
    private readonly DataContext _context;

    public PayrollServiceTests()
    {
        _context = DataContext.Instance;
        ResetState();
        _payrollService = new PayrollService(_context);
    }

    public void Dispose() => ResetState();

    // dọn dữ liệu sau mỗi test để ko ảnh hưởng nhau
    private void ResetState()
    {
        _context.PayrollReports.Clear();
        _context.Attendances.Clear();
        _context.LeaveRequests.Clear();
    }

    // test chấm công hợp lệ tính đúng 8h làm
    [Fact]
    public void TC11_Att_ValidCheckHours_CalculatesCorrectActualHours()
    {
        var record = _payrollService.LogAttendance("NV-001", new DateOnly(2026, 12, 2), new TimeOnly(8, 0), new TimeOnly(16, 0));

        Assert.Equal(8.0, record.ActualHours);
        Assert.Equal(0.0, record.OtHours);
    }

    // test giờ ra trước giờ vào phải báo lỗi
    [Fact]
    public void TC12_Att_OutBeforeIn_ThrowsAttendanceViolationException()
    {
        Assert.Throws<AttendanceViolationException>(() =>
            _payrollService.LogAttendance("NV-001", new DateOnly(2026, 12, 3), new TimeOnly(17, 0), new TimeOnly(8, 0)));
    }

    // test làm tăng ca quá 4h/ngày bị cắt trần về 4h
    [Fact]
    public void TC13_Att_OT_MaxLimit_CappedAtFourHours()
    {
        var record = _payrollService.LogAttendance("NV-001", new DateOnly(2026, 12, 4), new TimeOnly(8, 0), new TimeOnly(22, 0));

        Assert.Equal(8.0, record.ActualHours);
        Assert.Equal(4.0, record.OtHours);
    }

    // test duyệt đơn nghỉ phép có lương
    [Fact]
    public void TC14_Leave_Approved_ChangesStatusToApproved()
    {
        var req = _payrollService.SubmitLeaveRequest("NV-001", new DateOnly(2026, 12, 10), new DateOnly(2026, 12, 11), "ANNUAL", "Việc gia đình", true);
        _payrollService.ReviewLeaveRequest(req.RequestId, true);

        Assert.Equal(LeaveStatus.Approved, req.Status);
        Assert.Equal(2, req.GetLeaveDays());
    }

    // test nghỉ phép vượt 12 ngày/năm chỉ tính tối đa 12 ngày có lương
    [Fact]
    public void TC15_Leave_ExceedLimit_CappedAtTwelveDays()
    {
        var req = _payrollService.SubmitLeaveRequest("NV-002", new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 15), "ANNUAL", "Nghỉ dài ngày", true);
        _payrollService.ReviewLeaveRequest(req.RequestId, true);

        var report = _payrollService.GenerateMonthlyPayroll("12/2026");
        var slip = report.Payslips.First(p => p.EmployeeId == "NV-002");

        Assert.Equal(12.0, slip.ActualWorkDays);
    }

    // test tính lương full-time có phụ cấp và trừ bảo hiểm 10.5%
    [Fact]
    public void TC16_Salary_FullTime_Calculation_CorrectFormula()
    {
        _payrollService.LogAttendance("NV-002", new DateOnly(2026, 12, 5), new TimeOnly(8, 0), new TimeOnly(17, 0));

        var report = _payrollService.GenerateMonthlyPayroll("12/2026");
        var slip = report.Payslips.First(p => p.EmployeeId == "NV-002");

        Assert.True(slip.GrossSalary > 0);
        Assert.True(slip.Deductions > 0);
        Assert.Equal(Math.Max(0m, slip.GrossSalary - slip.Deductions), slip.NetSalary);
    }

    // test tính lương part-time theo tổng giờ làm * đơn giá
    [Fact]
    public void TC17_Salary_PartTime_Calculation_MatchesFormula()
    {
        _payrollService.LogAttendance("NV-003", new DateOnly(2026, 12, 6), new TimeOnly(8, 0), new TimeOnly(13, 0)); // 5h * 40.000đ

        var report = _payrollService.GenerateMonthlyPayroll("12/2026");
        var slip = report.Payslips.First(p => p.EmployeeId == "NV-003");

        Assert.Equal(200000m, slip.NetSalary);
    }

    // test khóa bảng lương rồi thì chặn sửa chấm công
    [Fact]
    public void TC18_Payroll_LockCheck_PreventsModification()
    {
        _payrollService.LockPayroll("12/2026");

        Assert.Throws<PayrollLockedException>(() =>
            _payrollService.LogAttendance("NV-001", new DateOnly(2026, 12, 20), new TimeOnly(8, 0), new TimeOnly(17, 0)));
    }

    // test xuất phiếu lương chứa đúng tiêu đề và mã nhân viên
    [Fact]
    public void TC19_Export_Payslip_Success()
    {
        var receipt = _payrollService.ExportPayslip("NV-001", "12/2026");

        Assert.Contains("PHIẾU LƯƠNG", receipt);
        Assert.Contains("NV-001", receipt);
    }

    // test tính lương nhân viên hợp đồng trừ đúng 10% thuế
    [Fact]
    public void TC20_Contract_TaxDeduction_MatchesTenPercent()
    {
        var report = _payrollService.GenerateMonthlyPayroll("12/2026");
        var slip = report.Payslips.First(p => p.EmployeeId == "NV-004"); // hợp đồng 15tr, thuế 10%

        Assert.Equal(15000000m, slip.GrossSalary);
        Assert.Equal(1500000m, slip.Deductions);
        Assert.Equal(13500000m, slip.NetSalary);
    }

    // test nhân viên tự quét thẻ check-in rồi check-out tính đúng công và cắt trần ot 4h
    [Fact]
    public void TC21_SwipeCard_CheckInAndCheckOut_CalculatesWorkHoursAndCapsOT()
    {
        var date = new DateOnly(2026, 12, 7);
        var checkedIn = _payrollService.CheckIn("NV-001", date, new TimeOnly(8, 0));

        Assert.Null(checkedIn.CheckOut);
        Assert.Equal(0.0, checkedIn.ActualHours);

        var checkedOut = _payrollService.CheckOut("NV-001", date, new TimeOnly(22, 0));

        Assert.Equal(new TimeOnly(22, 0), checkedOut.CheckOut);
        Assert.Equal(8.0, checkedOut.ActualHours);
        Assert.Equal(4.0, checkedOut.OtHours);
    }

    // test quét thẻ check-out khi chưa check-in phải ném ngoại lệ
    [Fact]
    public void TC22_SwipeCard_CheckOutWithoutCheckIn_ThrowsAttendanceViolationException()
    {
        Assert.Throws<AttendanceViolationException>(() =>
            _payrollService.CheckOut("NV-001", new DateOnly(2026, 12, 8), new TimeOnly(17, 0)));
    }

    // test quét thẻ check-in 2 lần trong cùng 1 ngày bị chặn
    [Fact]
    public void TC23_SwipeCard_DuplicateCheckInSameDay_ThrowsAttendanceViolationException()
    {
        var date = new DateOnly(2026, 12, 9);
        _payrollService.CheckIn("NV-001", date, new TimeOnly(8, 0));

        Assert.Throws<AttendanceViolationException>(() =>
            _payrollService.CheckIn("NV-001", date, new TimeOnly(8, 15)));
    }

    // test nhân viên đã nghỉ việc hoặc tháng đã khóa sổ bị chặn quét thẻ
    [Fact]
    public void TC24_SwipeCard_InactiveEmployeeOrLockedMonth_IsRejected()
    {
        var inactive = new FullTimeEmployee(
            "NV-999", "Temp Inactive", new DateOnly(1995, 1, 1),
            "temp@hrm.vn", "0909999999", 10000000m,
            new DateOnly(2025, 1, 1), "IT", 0m, 0.105m);
        inactive.Deactivate();
        _context.Employees.Add(inactive);

        try
        {
            Assert.Throws<InvalidOperationException>(() =>
                _payrollService.CheckIn("NV-999", new DateOnly(2026, 12, 10), new TimeOnly(8, 0)));
        }
        finally
        {
            _context.Employees.Remove(inactive);
        }

        _payrollService.LockPayroll("12/2026");

        Assert.Throws<PayrollLockedException>(() =>
            _payrollService.CheckIn("NV-001", new DateOnly(2026, 12, 11), new TimeOnly(8, 0)));
    }

    // test import file csv quét thẻ: xử lý dòng hợp lệ, bắt lỗi br03 và bỏ qua nếu chạy lại
    [Fact]
    public void TC25_ImportSwipeLogs_ValidAndInvalidRows_ProcessesCleanlyAndIsIdempotent()
    {
        var tmpFile = Path.GetTempFileName();
        try
        {
            File.WriteAllLines(tmpFile,
            [
                "EmployeeId,Date,Time,Action",
                "NV-001,2026-12-12,08:00,IN",
                "NV-001,2026-12-12,22:00,OUT",
                "NV-002,2026-12-12,18:00,IN",
                "NV-002,2026-12-12,08:00,OUT"
            ]);

            var first = _payrollService.ImportSwipeLogs(tmpFile);
            Assert.Equal(3, first.Imported);
            Assert.Equal(0, first.Skipped);
            Assert.Single(first.Errors);

            var att = _payrollService.GetAttendances("NV-001", "12/2026").First(a => a.Date == new DateOnly(2026, 12, 12));
            Assert.Equal(8.0, att.ActualHours);
            Assert.Equal(4.0, att.OtHours);

            // chạy lại lần 2 phải bỏ qua các lượt đã tồn tại
            var second = _payrollService.ImportSwipeLogs(tmpFile);
            Assert.Equal(0, second.Imported);
            Assert.Equal(3, second.Skipped);
            Assert.Single(second.Errors);
        }
        finally
        {
            if (File.Exists(tmpFile)) File.Delete(tmpFile);
        }
    }

    // test import log vào tháng đã khóa sổ bị ghi lỗi từ chối
    [Fact]
    public void TC26_ImportSwipeLogs_LockedMonth_RecordsPayrollLockedError()
    {
        _payrollService.LockPayroll("12/2026");
        var tmpFile = Path.GetTempFileName();
        try
        {
            File.WriteAllLines(tmpFile,
            [
                "EmployeeId,Date,Time,Action",
                "NV-001,2026-12-13,08:00,IN"
            ]);

            var result = _payrollService.ImportSwipeLogs(tmpFile);
            Assert.Equal(0, result.Imported);
            Assert.Single(result.Errors);
            Assert.Contains("LOCKED", result.Errors[0]);
        }
        finally
        {
            if (File.Exists(tmpFile)) File.Delete(tmpFile);
        }
    }
}
