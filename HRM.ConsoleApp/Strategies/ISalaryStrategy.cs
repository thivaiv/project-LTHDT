using HRM.ConsoleApp.Entities;

namespace HRM.ConsoleApp.Strategies;

// interface strategy tính lương
// áp dụng đa hình theo từng loại nhân viên

public interface ISalaryStrategy
{
    Payslip CalculateSalary(Employee employee, List<AttendanceRecord> attendances, List<LeaveRequest> leaves, string monthYear);
}
