namespace HRM.ConsoleApp.Config;

// cấu hình singleton
public sealed class AppConfig
{
    private static readonly Lazy<AppConfig> _instance = new(() => new AppConfig());

    public static AppConfig Instance => _instance.Value;

    private AppConfig() { }

    public decimal InsuranceRate { get; set; } = 0.105m; // bảo hiểm 10.5% (br05)
    public double MaxOvertimeHoursPerDay { get; set; } = 4.0; // max ot 4h/ngày (br03)
    public int MaxAnnualPaidLeaveDays { get; set; } = 12; // max 12 ngày phép/năm (br04)
    public decimal ContractTaxRate { get; set; } = 0.10m; // thuế contract 10% (br06)
    public decimal LatePenaltyAmount { get; set; } = 50000m; // phạt đi muộn
    public int StandardWorkingDays { get; set; } = 26; // ngày công chuẩn/tháng
}
