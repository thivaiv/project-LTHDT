using HRM.ConsoleApp.Config;
using HRM.ConsoleApp.Entities;

namespace HRM.ConsoleApp.Strategies;

// công thức tính lương cho nhân viên full-time (và manager)

public class FullTimeSalaryStrategy : ISalaryStrategy
{
    public Payslip CalculateSalary(Employee employee, List<AttendanceRecord> attendances, List<LeaveRequest> leaves, string monthYear)
    {
        var config = AppConfig.Instance;
        var fullTime = employee as FullTimeEmployee;
        var allowance = fullTime?.Allowance ?? 0m;
        var managerBonus = employee is Manager manager ? manager.BonusResponsibility : 0m;
        var insuranceRate = fullTime?.InsuranceRate > 0 ? fullTime.InsuranceRate : config.InsuranceRate;

        // tính ngày công thực tế (từ 4h trở lên tính 1 công) và tổng giờ ot
        var actualDays = attendances.Count(a => a.ActualHours >= 4.0);
        var totalOtHours = attendances.Sum(a => a.OtHours);
        var lateCount = attendances.Count(a => a.IsLate());

        // tổng ngày nghỉ phép có lương đã đc duyệt (giới hạn 12 ngày/năm - br04)
        var paidLeaveDays = leaves
            .Where(l => l.Status == LeaveStatus.Approved && l.IsPaidLeave)
            .Sum(l => l.GetLeaveDays());

        if (paidLeaveDays > config.MaxAnnualPaidLeaveDays)
        {
            paidLeaveDays = config.MaxAnnualPaidLeaveDays;
        }

        var dailyRate = employee.BaseSalary / config.StandardWorkingDays;   // lương 1 ngày công
        var hourlyRate = dailyRate / 8.0m;                                  // lương 1 giờ công

        var workSalary = dailyRate * (actualDays + paidLeaveDays);          // lương theo ngày công + phép
        var otSalary = hourlyRate * (decimal)totalOtHours * 1.5m;           // lương tăng ca (hệ số 1.5)
        var grossSalary = workSalary + allowance + managerBonus + otSalary; // tổng thu nhập trước khấu trừ

        var insuranceDeduction = employee.BaseSalary * insuranceRate;       // trừ bảo hiểm 10.5% (br05)
        var latePenalty = lateCount * config.LatePenaltyAmount;             // tổng tiền phạt đi muộn
        var totalDeductions = insuranceDeduction + latePenalty;             // tổng các khoản khấu trừ
        var netSalary = Math.Max(0m, grossSalary - totalDeductions);        // lương thực lĩnh (ko âm)

        var slipId = $"PS-{employee.Id}-{monthYear.Replace("/", "")}";      // tạo mã phiếu lương (vd: PS-NV-001-112026)

        return new Payslip(
            slipId,
            employee.Id,
            monthYear,
            Math.Round(grossSalary, 0),
            Math.Round(totalDeductions, 0),
            Math.Round(netSalary, 0),
            actualDays + paidLeaveDays,
            totalOtHours);
    }
}
