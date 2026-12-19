using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HRM.ConsoleApp.Entities;
using HRM.ConsoleApp.Factories;
using HRM.ConsoleApp.Services.Interfaces;

namespace HRM.ConsoleApp.UI;

public sealed class HRMenu {
    private readonly IEmployeeService _employees;
    private readonly IDepartmentService _departments;

    public HRMenu(IEmployeeService employees, IDepartmentService departments) {
        _employees = employees;
        _departments = departments;
    }

    public void Run() {
        while (true) {
            PrintMenu();
            Console.Write("Chọn chức năng: ");

            try {
                switch (Console.ReadLine()?.Trim()) {
                    case "1": AddEmployee(); break;
                    case "2": UpdateEmployee(); break;
                    case "3": DeactivateEmployee(); break;
                    case "4": AddDepartment(); break;
                    case "5": AssignManager(); break;
                    case "6": TransferEmployee(); break;
                    case "7": SearchByName(); break;
                    case "8": FilterByDepartment(); break;
                    case "9": ListEmployees(); break;
                    case "10": ListDepartments(); break;
                    case "0": return;
                    default: Console.WriteLine("Lựa chọn không hợp lệ."); break;
                }
            }
            catch (Exception exception) {
                Console.WriteLine($"Lỗi: {exception.Message}");
            }

            Console.WriteLine();
        }
    }
    // Thêm nhân viên
    private void AddEmployee() {
        var employee = CreateEmployeeFromInput();
        if (!_departments.AddEmployee(employee.DepartmentId, employee)) {
            throw new ArgumentException("Không tìm thấy phòng ban. Hãy tạo phòng ban trước khi thêm nhân viên.");
        }

        _employees.Add(employee);
        Console.WriteLine("Đã thêm nhân viên.");
    }
    // Cập nhật nhân viên
    private void UpdateEmployee() {
        var updated = _employees.Update(CreateEmployeeFromInput());
        Console.WriteLine(updated ? "Đã cập nhật nhân viên." : "Không tìm thấy nhân viên.");
    }
    // Cho nhân viên nghỉ việc
    private void DeactivateEmployee() {
        var deactivated = _employees.Deactivate(SelectEmployeeId("Chọn nhân viên nghỉ việc"));
        Console.WriteLine(deactivated ? "Đã cho nhân viên nghỉ việc." : "Không tìm thấy nhân viên.");
    }
    // Thêm phòng ban
    private void AddDepartment() {
        _departments.Add(new Department(PromptRequired("Mã phòng ban"), PromptRequired("Tên phòng ban")));
        Console.WriteLine("Đã thêm phòng ban.");
    }
    // Bổ nhiệm quản lý phòng ban
    private void AssignManager() {
        PrintQuickDepartments();
        var departmentId = PromptRequired("Mã phòng ban");
        var managerId = SelectEmployeeId("Chọn quản lý", onlyManagers: true);
        var manager = _employees.GetById(managerId) as Manager
            ?? throw new ArgumentException("Không tìm thấy quản lý.");

        Console.WriteLine(_departments.AssignManager(departmentId, manager)
            ? "Đã bổ nhiệm quản lý."
            : "Không tìm thấy phòng ban.");
    }
    // Điều chuyển phòng ban cho nhân viên
    private void TransferEmployee() {
        PrintQuickDepartments();
        var fromDept = PromptRequired("Mã phòng ban hiện tại");
        var toDept = PromptRequired("Mã phòng ban mới");
        var empId = SelectEmployeeId("Chọn nhân viên cần chuyển");
        var transferred = _departments.TransferEmployee(fromDept, toDept, empId);

        Console.WriteLine(transferred ? "Đã chuyển phòng ban cho nhân viên." : "Không tìm thấy nhân viên hoặc phòng ban.");
    }
    // Tìm kiếm nhân viên theo tên
    private void SearchByName() => PrintEmployees(_employees.SearchByName(PromptRequired("Từ khóa họ tên")));
    // Lọc theo danh sách phòng ban
    private void FilterByDepartment() {
        PrintQuickDepartments();
        PrintEmployees(_employees.GetByDepartment(PromptRequired("Mã phòng ban")));
    }
    //Hiển thị danh sách nhân viên
    private void ListEmployees() => PrintEmployees(_employees.GetAll());
    // hiển thị danh sách phòng ban hiện có
    private void ListDepartments() {
        var depts = _departments.GetAll();
        if (depts.Count == 0) {
            Console.WriteLine("Chưa có phòng ban nào.");
            return;
        }

        Console.WriteLine("\nDanh sách phòng ban:");
        foreach (var d in depts) {
            var mgr = string.IsNullOrWhiteSpace(d.ManagerId) ? "Chưa có" : d.ManagerId;
            Console.WriteLine($"{d.DepartmentId} | {d.DepartmentName} | QL: {mgr} | Số NV: {d.Employees.Count}");
        }
    }
    
    private Employee CreateEmployeeFromInput() {
        var type = PromptEmployeeType();
        PrintQuickDepartments();
        var data = new EmployeeData(
            PromptRequired("Mã nhân viên (vd: NV-001)"),
            PromptRequired("Họ và tên"),
            PromptDate("Ngày sinh (dd/MM/yyyy)"),
            PromptRequired("Email"),
            PromptRequired("Số điện thoại"),
            PromptDecimal("Lương cơ bản"),
            PromptDate("Ngày vào làm (dd/MM/yyyy)"),
            PromptRequired("Mã phòng ban"),
            Allowance: type is "fulltime" or "manager" ? PromptDecimal("Phụ cấp") : 0,
            InsuranceRate: type is "fulltime" or "manager" ? PromptDecimal("Tỷ lệ bảo hiểm (0-1)") : 0,
            HourlyRate: type == "parttime" ? PromptDecimal("Lương theo giờ") : 0,
            ContractValue: type == "contract" ? PromptDecimal("Giá trị hợp đồng") : 0,
            TaxRate: type == "contract" ? PromptDecimal("Tỷ lệ thuế (0-1)") : 0,
            BonusResponsibility: type == "manager" ? PromptDecimal("Phụ cấp trách nhiệm") : 0);

        return EmployeeFactory.CreateEmployee(type, data);
    }

    // lấy nhãn vai trò ngắn gọn để hiển thị dễ nhìn
    private static string GetRoleLabel(Employee employee) => employee switch {
        Manager => "Manager",
        FullTimeEmployee => "FullTime",
        PartTimeEmployee => "PartTime",
        ContractEmployee => "Contract",
        _ => "Employee"
    };

    // in nhanh các phòng ban hiện có trước khi yêu cầu nhập mã phòng
    private void PrintQuickDepartments() {
        var depts = _departments.GetAll();
        if (depts.Count == 0) {
            Console.WriteLine("Phòng ban hiện có: (Chưa có phòng ban)");
            return;
        }

        var parts = depts.Select(d => {
            var mgr = string.IsNullOrWhiteSpace(d.ManagerId) ? "Chưa có" : d.ManagerId;
            return $"[{d.DepartmentId}] {d.DepartmentName} (QL: {mgr})";
        });
        Console.WriteLine($"Phòng ban hiện có: {string.Join(" | ", parts)}");
    }

    // chọn nhân viên theo stt hoặc nhập trực tiếp mã nhân viên
    private string SelectEmployeeId(string prompt, bool onlyManagers = false) {
        var list = (onlyManagers ? _employees.GetAll().Where(e => e is Manager) : _employees.GetAll()).ToList();
        if (list.Count == 0) {
            Console.WriteLine(onlyManagers ? "  (Chưa có quản lý nào)" : "  (Chưa có nhân viên nào)");
            return PromptRequired($"{prompt} (mã NV)");
        }

        Console.WriteLine(onlyManagers ? "Danh sách quản lý hiện có:" : "Danh sách nhân viên hiện có:");
        for (var i = 0; i < list.Count; i++) {
            var e = list[i];
            var status = e.IsActive ? "Đang làm" : "Đã nghỉ";
            Console.WriteLine($"  [{i + 1}] {e.Id} | {e.FullName} | {GetRoleLabel(e)} | Phòng {e.DepartmentId} | {status}");
        }

        var raw = PromptRequired($"{prompt} (nhập STT 1-{list.Count} hoặc mã NV)");
        return int.TryParse(raw, out var idx) && idx >= 1 && idx <= list.Count
            ? list[idx - 1].Id
            : raw;
    }

    private static void PrintEmployees(IEnumerable<Employee> employees) {
        foreach (var employee in employees) {
            Console.WriteLine($"{employee.Id} | {employee.FullName} | {GetRoleLabel(employee)} | Phòng {employee.DepartmentId} | Đang làm việc: {employee.IsActive}");
        }
    }

    private static string PromptEmployeeType() {
        Console.Write("Loại nhân viên (fulltime, parttime, contract, manager): ");
        var type = Console.ReadLine()?.Trim().ToLowerInvariant();

        return type is "fulltime" or "parttime" or "contract" or "manager"
            ? type
            : throw new ArgumentException("Loại nhân viên không được hỗ trợ.");
    }

    private static string PromptRequired(string label) {
        Console.Write($"{label}: ");
        var value = Console.ReadLine()?.Trim();

        return string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException($"{label} là bắt buộc.")
            : value;
    }

    private static DateOnly PromptDate(string label) =>
        DateOnly.TryParseExact(PromptRequired(label), ["dd/MM/yyyy", "yyyy-MM-dd"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : throw new ArgumentException("Ngày phải đúng định dạng dd/MM/yyyy.");

    private static decimal PromptDecimal(string label) =>
        decimal.TryParse(PromptRequired(label), out var value)
            ? value
            : throw new ArgumentException($"{label} phải là một số.");

    private static void PrintMenu() {
        Console.WriteLine("\n      HRM - PHÂN HỆ NHÂN SỰ    ");
        Console.WriteLine("1. Thêm nhân viên");
        Console.WriteLine("2. Cập nhật nhân viên");
        Console.WriteLine("3. Cho nhân viên nghỉ việc");
        Console.WriteLine("4. Thêm phòng ban");
        Console.WriteLine("5. Bổ nhiệm quản lý phòng ban");
        Console.WriteLine("6. Chuyển phòng ban cho nhân viên");
        Console.WriteLine("7. Tìm nhân viên theo tên");
        Console.WriteLine("8. Lọc nhân viên theo phòng ban");
        Console.WriteLine("9. Hiển thị danh sách nhân viên");
        Console.WriteLine("10. Hiển thị danh sách phòng ban");
        Console.WriteLine("0. Thoát");
    }
}
