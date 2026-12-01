using HRM.ConsoleApp.Config;
using HRM.ConsoleApp.Entities;

namespace HRM.ConsoleApp.Strategies;

// công thức tính lương cho nhân viên hợp đồng (trọn gói - thuế 10%)

public class ContractSalaryStrategy : ISalaryStrategy
{
    public Payslip CalculateSalary(Employee employee, List<AttendanceRecord> attendances, List<LeaveRequest> leaves, string monthYear)
    {
        var config = AppConfig.Instance;
        var contractEmp = employee as ContractEmployee;
        var taxRate = contractEmp?.TaxRate > 0 ? contractEmp.TaxRate : config.ContractTaxRate;

        var grossSalary = contractEmp?.ContractValue ?? employee.BaseSalary; // giá trị thanh toán hợp đồng
        var taxDeduction = grossSalary * taxRate;                            // trừ thuế tạm tính 10% (br06)
        var netSalary = Math.Max(0m, grossSalary - taxDeduction);            // lương thực lĩnh (ko âm)

        var actualDays = attendances.Count(a => a.ActualHours >= 4.0);       // số ngày làm thực tế
        var totalOtHours = attendances.Sum(a => a.OtHours);                  // tổng giờ tăng ca

        var slipId = $"PS-{employee.Id}-{monthYear.Replace("/", "")}";       // tạo mã phiếu lương (vd: PS-NV-004-112026)

        return new Payslip(
            slipId,
            employee.Id,
            monthYear,
            Math.Round(grossSalary, 0),
            Math.Round(taxDeduction, 0),
            Math.Round(netSalary, 0),
            actualDays,
            totalOtHours);
    }
}
