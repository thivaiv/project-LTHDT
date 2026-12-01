using HRM.ConsoleApp.Entities;

namespace HRM.ConsoleApp.Strategies;

// công thức tính lương cho nhân viên part-time (theo giờ)

public class PartTimeSalaryStrategy : ISalaryStrategy
{
    public Payslip CalculateSalary(Employee employee, List<AttendanceRecord> attendances, List<LeaveRequest> leaves, string monthYear)
    {
        var partTime = employee as PartTimeEmployee;
        var hourlyRate = partTime?.HourlyRate ?? 30000m;                  // đơn giá giờ mặc định nếu null

        var totalWorkHours = attendances.Sum(a => a.ActualHours);         // tổng giờ làm bình thường
        var totalOtHours = attendances.Sum(a => a.OtHours);               // tổng giờ tăng ca

        var normalPay = (decimal)totalWorkHours * hourlyRate;             // lương giờ thường
        var otPay = (decimal)totalOtHours * hourlyRate * 1.5m;            // lương tăng ca (hệ số 1.5)
        var grossSalary = normalPay + otPay;                              // tổng thu nhập trước khấu trừ

        var deductions = 0m;                                              // part-time ko trừ bảo hiểm
        var netSalary = grossSalary - deductions;                         // lương thực lĩnh

        var slipId = $"PS-{employee.Id}-{monthYear.Replace("/", "")}";    // tạo mã phiếu lương (vd: PS-NV-003-112026)

        return new Payslip(
            slipId,
            employee.Id,
            monthYear,
            Math.Round(grossSalary, 0),
            Math.Round(deductions, 0),
            Math.Round(netSalary, 0),
            Math.Round(totalWorkHours / 8.0, 2),
            totalOtHours);
    }
}
