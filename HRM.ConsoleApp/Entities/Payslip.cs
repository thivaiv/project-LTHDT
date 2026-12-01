namespace HRM.ConsoleApp.Entities;

// phiếu lương tháng của từng nhân viên

public class Payslip
{
    public string SlipId { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
    public string MonthYear { get; set; } = string.Empty;   // tháng/năm (MM/yyyy)
    public decimal GrossSalary { get; set; }                // lương trước khấu trừ
    public decimal Deductions { get; set; }                 // bảo hiểm, phạt
    public decimal NetSalary { get; set; }                  // lương thực đc trả
    public double ActualWorkDays { get; set; }
    public double TotalOtHours { get; set; }

    public Payslip() { }

    public Payslip(string slipId, string employeeId, string monthYear, decimal gross, decimal deductions, decimal net, double workDays, double otHours)
    {
        SlipId = slipId;
        EmployeeId = employeeId;
        MonthYear = monthYear;
        GrossSalary = gross;
        Deductions = deductions;
        NetSalary = net;
        ActualWorkDays = workDays;
        TotalOtHours = otHours;
    }

    public string PrintReceipt()
    {
        return $"===== PHIẾU LƯƠNG: {SlipId} =====\n" +
               $"Nhân viên: {EmployeeId} | Tháng: {MonthYear}\n" +
               $"Ngày công thực tế: {ActualWorkDays} | Giờ tăng ca: {TotalOtHours}h\n" +
               $"Lương tổng (Gross): {GrossSalary:N0} VND\n" +
               $"Khấu trừ (Bảo hiểm/Phạt): {Deductions:N0} VND\n" +
               $"Thực lĩnh (Net): {NetSalary:N0} VND\n" +
               $"==================================";
    }
}
