using System;
using System.Collections.Generic;
using System.Linq;
using HRM.ConsoleApp.Config;
using HRM.ConsoleApp.Entities;
using HRM.ConsoleApp.Services.Interfaces;

namespace HRM.ConsoleApp.Services;

public class DepartmentService : IDepartmentService {
    private readonly DataContext? _context;
    private readonly List<Department> _localDepartments = [];

    // constructor rỗng dùng cho unit test độc lập
    public DepartmentService() { }

    // constructor nối DataContext dùng chung khi chạy app
    public DepartmentService(DataContext context) {
        _context = context;
    }

    private List<Department> Departments => _context?.Departments ?? _localDepartments;

    public void Add(Department department) {
        ArgumentNullException.ThrowIfNull(department);

        if (string.IsNullOrWhiteSpace(department.DepartmentId)) {
            throw new ArgumentException("Mã phòng ban là bắt buộc.", nameof(department));
        }

        if (Departments.Any(item => string.Equals(item.DepartmentId, department.DepartmentId, StringComparison.OrdinalIgnoreCase))) {
            throw new ArgumentException($"Mã phòng ban '{department.DepartmentId}' đã tồn tại.", nameof(department));
        }

        Departments.Add(department);
        _context?.SaveHRData();
    }

    public bool Remove(string departmentId) {
        if (string.IsNullOrWhiteSpace(departmentId)) {
            return false;
        }

        var removed = Departments.RemoveAll(item => string.Equals(item.DepartmentId, departmentId, StringComparison.OrdinalIgnoreCase)) > 0;
        if (removed) {
            _context?.SaveHRData();
        }

        return removed;
    }

    public Department? GetById(string departmentId) =>
        string.IsNullOrWhiteSpace(departmentId)
            ? null
            : Departments.FirstOrDefault(item => string.Equals(item.DepartmentId, departmentId, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyCollection<Department> GetAll() => Departments.ToArray();

    public bool AddEmployee(string departmentId, Employee employee) {
        ArgumentNullException.ThrowIfNull(employee);

        var department = GetById(departmentId);
        if (department is null) {
            return false;
        }

        department.AddEmployee(employee);
        _context?.SaveHRData();
        return true;
    }

    public bool RemoveEmployee(string departmentId, string employeeId) {
        var department = GetById(departmentId);
        if (department is null) {
            return false;
        }

        department.RemoveEmployee(employeeId);
        _context?.SaveHRData();
        return true;
    }

    public bool AssignManager(string departmentId, Manager manager) {
        ArgumentNullException.ThrowIfNull(manager);

        var department = GetById(departmentId);
        if (department is null) {
            return false;
        }

        if (!string.Equals(manager.DepartmentId, department.DepartmentId, StringComparison.OrdinalIgnoreCase)) {
            throw new ArgumentException("Quản lý phải thuộc phòng ban được bổ nhiệm.", nameof(manager));
        }

        department.AddEmployee(manager);
        department.AssignManager(manager);
        _context?.SaveHRData();
        return true;
    }

    public bool TransferEmployee(string fromDepartmentId, string toDepartmentId, string employeeId) {
        var source = GetById(fromDepartmentId);
        var destination = GetById(toDepartmentId);
        var employee = source?.Employees.FirstOrDefault(item => item.Id == employeeId);

        if (source is null || destination is null || employee is null) {
            return false;
        }

        source.RemoveEmployee(employeeId);
        employee.ChangeDepartment(destination.DepartmentId);
        destination.AddEmployee(employee);
        _context?.SaveHRData();
        return true;
    }
}
