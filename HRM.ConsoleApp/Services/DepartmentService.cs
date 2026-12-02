using System;
using System.Collections.Generic;
using System.Linq;
using HRM.ConsoleApp.Entities;
using HRM.ConsoleApp.Services.Interfaces;

namespace HRM.ConsoleApp.Services;

public class DepartmentService : IDepartmentService {
    private readonly Dictionary<string, Department> _departments = new(StringComparer.OrdinalIgnoreCase);

    public void Add(Department department) {
        ArgumentNullException.ThrowIfNull(department);

        if (string.IsNullOrWhiteSpace(department.DepartmentId)) {
            throw new ArgumentException("Department id is required.", nameof(department));
        }

        if (!_departments.TryAdd(department.DepartmentId, department)) {
            throw new ArgumentException($"Department id '{department.DepartmentId}' already exists.", nameof(department));
        }
    }

    public bool Remove(string departmentId) =>
        !string.IsNullOrWhiteSpace(departmentId) && _departments.Remove(departmentId);

    public Department? GetById(string departmentId) =>
        !string.IsNullOrWhiteSpace(departmentId) && _departments.TryGetValue(departmentId, out var department) ? department : null;

    public IReadOnlyCollection<Department> GetAll() => _departments.Values.ToArray();

    public bool AddEmployee(string departmentId, Employee employee) {
        ArgumentNullException.ThrowIfNull(employee);

        var department = GetById(departmentId);
        if (department is null) {
            return false;
        }

        department.AddEmployee(employee);
        return true;
    }

    public bool RemoveEmployee(string departmentId, string employeeId) {
        var department = GetById(departmentId);
        if (department is null) {
            return false;
        }

        department.RemoveEmployee(employeeId);
        return true;
    }

    public bool AssignManager(string departmentId, Manager manager) {
        ArgumentNullException.ThrowIfNull(manager);

        var department = GetById(departmentId);
        if (department is null) {
            return false;
        }

        if (!string.Equals(manager.DepartmentId, department.DepartmentId, StringComparison.OrdinalIgnoreCase)) {
            throw new ArgumentException("Manager must belong to the department.", nameof(manager));
        }

        department.AddEmployee(manager);
        department.AssignManager(manager);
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
        return true;
    }
}
