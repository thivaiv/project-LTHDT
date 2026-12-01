namespace HRM.ConsoleApp.Entities;

// báo cáo tổng hợp lương tháng (+khóa sổ br08)

public class PayrollReport
{
    public string ReportId { get; set; } = string.Empty;
    public string MonthYear { get; set; } = string.Empty;
    public decimal TotalPayout { get; set; } // tổng quỹ lương chi trả
    public string Status { get; set; } = "DRAFT"; // trạng thái
    // DRAFT (nháp), LOCKED (đã khóa)
    public List<Payslip> Payslips { get; set; } = new();

    public PayrollReport() { }

    public PayrollReport(string reportId, string monthYear)
    {
        ReportId = reportId;
        MonthYear = monthYear;
        Status = "DRAFT";
        TotalPayout = 0;
    }

    public void AddPayslip(Payslip slip)
    {
        Payslips.Add(slip);
        TotalPayout += slip.NetSalary;
    }

    public void Lock() => Status = "LOCKED";

    public bool IsLocked() => Status.Equals("LOCKED", StringComparison.OrdinalIgnoreCase);
}
