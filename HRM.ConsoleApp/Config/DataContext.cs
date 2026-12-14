using System.Text.Json;
using HRM.ConsoleApp.Entities;

namespace HRM.ConsoleApp.Config;

// nơi lưu dữ liệu chung của app (singleton)

public sealed class DataContext
{
    private static readonly Lazy<DataContext> _instance = new(() => new DataContext());

    public static DataContext Instance => _instance.Value;

    public List<Employee> Employees { get; set; } = new();
    public List<Department> Departments { get; set; } = new();
    public List<Contract> Contracts { get; set; } = new();
    public List<AttendanceRecord> Attendances { get; set; } = new();
    public List<LeaveRequest> LeaveRequests { get; set; } = new();
    public List<PayrollReport> PayrollReports { get; set; } = new();

    private readonly string _dataDir;
    private readonly JsonSerializerOptions _jsonOptions;

    private DataContext()
    {
        // lưu vào thư mục Data cạnh file chạy
        _dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        Directory.CreateDirectory(_dataDir);

        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        LoadHRData();
        LoadPayrollData();
        SeedSampleDataIfEmpty();
    }

    // thêm sẵn vài dữ liệu mẫu để test
    private void SeedSampleDataIfEmpty()
    {
        if (Departments.Count == 0)
        {
            Departments.Add(new Department("IT", "Phòng CNTT", "NV-001"));
            Departments.Add(new Department("HR", "Phòng Nhân Sự", "NV-002"));
            Departments.Add(new Department("ACC", "Phòng Kế Toán", ""));
        }

        if (Employees.Count == 0)
        {
            Employees.Add(new Manager(
                "NV-001", "Nguyễn Văn An", new DateOnly(1995, 5, 20), "an.nv@company.com", "0901234567",
                18000000m, new DateOnly(2022, 1, 15), "IT", 1500000m, 0.105m, 2000000m));

            Employees.Add(new FullTimeEmployee(
                "NV-002", "Trần Thị Bình", new DateOnly(1998, 8, 12), "binh.tt@company.com", "0912345678",
                14000000m, new DateOnly(2023, 3, 1), "HR", 1000000m, 0.105m));

            Employees.Add(new PartTimeEmployee(
                "NV-003", "Lê Hoàng Cường", new DateOnly(2002, 11, 5), "cuong.lh@company.com", "0923456789",
                0m, new DateOnly(2024, 6, 1), "IT", 40000m));

            Employees.Add(new ContractEmployee(
                "NV-004", "Phạm Minh Dũng", new DateOnly(1996, 3, 18), "dung.pm@company.com", "0934567890",
                0m, new DateOnly(2025, 1, 10), "ACC", 15000000m, 0.10m));

            foreach (var emp in Employees)
            {
                var dept = Departments.FirstOrDefault(d =>
                    string.Equals(d.DepartmentId, emp.DepartmentId, StringComparison.OrdinalIgnoreCase));
                dept?.AddEmployee(emp);
            }
        }
    }

    // lưu dữ liệu nhân sự ra json
    public void SaveHRData()
    {
        File.WriteAllText(Path.Combine(_dataDir, "employees.json"), JsonSerializer.Serialize(Employees, _jsonOptions));
        File.WriteAllText(Path.Combine(_dataDir, "departments.json"), JsonSerializer.Serialize(Departments, _jsonOptions));
        File.WriteAllText(Path.Combine(_dataDir, "contracts.json"), JsonSerializer.Serialize(Contracts, _jsonOptions));
    }

    // đọc lại dữ liệu nhân sự cũ từ json
    public void LoadHRData()
    {
        var empPath = Path.Combine(_dataDir, "employees.json");
        var deptPath = Path.Combine(_dataDir, "departments.json");
        var contractPath = Path.Combine(_dataDir, "contracts.json");

        if (File.Exists(empPath))
            Employees = JsonSerializer.Deserialize<List<Employee>>(File.ReadAllText(empPath), _jsonOptions) ?? new();

        if (File.Exists(deptPath))
            Departments = JsonSerializer.Deserialize<List<Department>>(File.ReadAllText(deptPath), _jsonOptions) ?? new();

        if (File.Exists(contractPath))
            Contracts = JsonSerializer.Deserialize<List<Contract>>(File.ReadAllText(contractPath), _jsonOptions) ?? new();

        // gắn lại nhân viên vào phòng ban tương ứng sau khi đọc json
        foreach (var emp in Employees)
        {
            var dept = Departments.FirstOrDefault(d =>
                string.Equals(d.DepartmentId, emp.DepartmentId, StringComparison.OrdinalIgnoreCase));
            dept?.AddEmployee(emp);
        }
    }

    // lưu dữ liệu lương ra json
    public void SavePayrollData()
    {
        File.WriteAllText(Path.Combine(_dataDir, "attendances.json"), JsonSerializer.Serialize(Attendances, _jsonOptions));
        File.WriteAllText(Path.Combine(_dataDir, "leaves.json"), JsonSerializer.Serialize(LeaveRequests, _jsonOptions));
        File.WriteAllText(Path.Combine(_dataDir, "payroll_reports.json"), JsonSerializer.Serialize(PayrollReports, _jsonOptions));
    }

    // đọc lại dữ liệu cũ từ json
    public void LoadPayrollData()
    {
        var attPath = Path.Combine(_dataDir, "attendances.json");
        var leavesPath = Path.Combine(_dataDir, "leaves.json");
        var reportsPath = Path.Combine(_dataDir, "payroll_reports.json");

        if (File.Exists(attPath))
            Attendances = JsonSerializer.Deserialize<List<AttendanceRecord>>(File.ReadAllText(attPath), _jsonOptions) ?? new();

        if (File.Exists(leavesPath))
            LeaveRequests = JsonSerializer.Deserialize<List<LeaveRequest>>(File.ReadAllText(leavesPath), _jsonOptions) ?? new();

        if (File.Exists(reportsPath))
            PayrollReports = JsonSerializer.Deserialize<List<PayrollReport>>(File.ReadAllText(reportsPath), _jsonOptions) ?? new();
    }
}
