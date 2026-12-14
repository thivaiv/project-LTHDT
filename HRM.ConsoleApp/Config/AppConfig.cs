using System.Text.Json;

namespace HRM.ConsoleApp.Config;

// cấu hình singleton đọc/ghi từ file config.json
public sealed class AppConfig
{
    private static readonly Lazy<AppConfig> _instance = new(() => new AppConfig());

    public static AppConfig Instance => _instance.Value;

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly string _configPath;

    private AppConfig()
    {
        var dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        Directory.CreateDirectory(dataDir);
        _configPath = Path.Combine(dataDir, "config.json");
        LoadConfig();
    }

    public decimal InsuranceRate { get; set; } = 0.105m;      // bảo hiểm 10.5% (br05)
    public double MaxOvertimeHoursPerDay { get; set; } = 4.0; // max ot 4h/ngày (br03)
    public int MaxAnnualPaidLeaveDays { get; set; } = 12;     // max 12 ngày phép/năm (br04)
    public decimal ContractTaxRate { get; set; } = 0.10m;     // thuế contract 10% (br06)
    public decimal LatePenaltyAmount { get; set; } = 50000m;  // phạt đi muộn
    public int StandardWorkingDays { get; set; } = 26;        // ngày công chuẩn/tháng

    // đọc thông số từ config.json hoặc tạo mới nếu chưa có
    public void LoadConfig()
    {
        if (!File.Exists(_configPath))
        {
            SaveConfig();
            return;
        }

        var json = File.ReadAllText(_configPath);
        var loaded = JsonSerializer.Deserialize<ConfigData>(json, _jsonOptions);
        if (loaded == null) return;

        InsuranceRate = loaded.InsuranceRate;
        MaxOvertimeHoursPerDay = loaded.MaxOvertimeHoursPerDay;
        MaxAnnualPaidLeaveDays = loaded.MaxAnnualPaidLeaveDays;
        ContractTaxRate = loaded.ContractTaxRate;
        LatePenaltyAmount = loaded.LatePenaltyAmount;
        StandardWorkingDays = loaded.StandardWorkingDays;
    }

    // lưu thông số cấu hình ra file config.json
    public void SaveConfig()
    {
        var data = new ConfigData
        {
            InsuranceRate = InsuranceRate,
            MaxOvertimeHoursPerDay = MaxOvertimeHoursPerDay,
            MaxAnnualPaidLeaveDays = MaxAnnualPaidLeaveDays,
            ContractTaxRate = ContractTaxRate,
            LatePenaltyAmount = LatePenaltyAmount,
            StandardWorkingDays = StandardWorkingDays
        };

        File.WriteAllText(_configPath, JsonSerializer.Serialize(data, _jsonOptions));
    }

    private sealed class ConfigData
    {
        public decimal InsuranceRate { get; set; } = 0.105m;
        public double MaxOvertimeHoursPerDay { get; set; } = 4.0;
        public int MaxAnnualPaidLeaveDays { get; set; } = 12;
        public decimal ContractTaxRate { get; set; } = 0.10m;
        public decimal LatePenaltyAmount { get; set; } = 50000m;
        public int StandardWorkingDays { get; set; } = 26;
    }
}
