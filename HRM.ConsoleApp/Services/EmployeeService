using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using HRM.ConsoleApp.Entities;
using HRM.ConsoleApp.Exceptions;
using HRM.ConsoleApp.Services.Interfaces;

namespace HRM.ConsoleApp.Services;

public class EmployeeService : IEmployeeService {
    private readonly Dictionary<string, Employee> _employees = new(StringComparer.OrdinalIgnoreCase);

    public void Add(Employee employee) {
        Validate(employee);

        if (!_employees.TryAdd(employee.Id, employee)) {
            throw new InvalidEmployeeDataException($"Employee id '{employee.Id}' already exists.");
        }
    }

    public bool Update(Employee employee) {
        Validate(employee);

        if (!_employees.ContainsKey(employee.Id)) {
            return false;
        }

        _employees[employee.Id] = employee;
        return true;
    }

    public bool Remove(string employeeId) =>
        !string.IsNullOrWhiteSpace(employeeId) && _employees.Remove(employeeId);

    public bool Deactivate(string employeeId) {
        var employee = GetById(employeeId);
        if (employee is null) {
            return false;
        }

        employee.Deactivate();
        return true;
    }

    public Employee? GetById(string employeeId) =>
        !string.IsNullOrWhiteSpace(employeeId) && _employees.TryGetValue(employeeId, out var employee) ? employee : null;

    public IReadOnlyCollection<Employee> GetAll() => _employees.Values.ToArray();

    public IReadOnlyCollection<Employee> SearchByName(string keyword) =>
        string.IsNullOrWhiteSpace(keyword)
            ? []
            : _employees.Values
                .Where(employee => employee.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToArray();

    public IReadOnlyCollection<Employee> GetByDepartment(string departmentId) =>
        string.IsNullOrWhiteSpace(departmentId)
            ? []
            : _employees.Values
                .Where(employee => string.Equals(employee.DepartmentId, departmentId, StringComparison.OrdinalIgnoreCase))
                .ToArray();

    private static void Validate(Employee? employee) {
        if (employee is null || !Regex.IsMatch(employee.Id, "^NV\\d{3}$") ||
            string.IsNullOrWhiteSpace(employee.FullName) || string.IsNullOrWhiteSpace(employee.DepartmentId) ||
            employee.BaseSalary < 0 || employee.DOB.AddYears(18) > employee.JoinDate ||
            !Regex.IsMatch(employee.Email, "^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$")) {
            throw new InvalidEmployeeDataException();
        }
    }
}
