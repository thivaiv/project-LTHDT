using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using HRM.ConsoleApp.Config;
using HRM.ConsoleApp.Entities;
using HRM.ConsoleApp.Exceptions;
using HRM.ConsoleApp.Services.Interfaces;

namespace HRM.ConsoleApp.Services;

public class EmployeeService : IEmployeeService {
    private readonly DataContext? _context;
    private readonly List<Employee> _localEmployees = [];

    // constructor rỗng dùng cho unit test độc lập
    public EmployeeService() { }

    // constructor nối DataContext dùng chung khi chạy app
    public EmployeeService(DataContext context) {
        _context = context;
    }

    private List<Employee> Employees => _context?.Employees ?? _localEmployees;

    public void Add(Employee employee) {
        Validate(employee);

        if (Employees.Any(item => string.Equals(item.Id, employee.Id, StringComparison.OrdinalIgnoreCase))) {
            throw new InvalidEmployeeDataException($"Mã nhân viên '{employee.Id}' đã tồn tại.");
        }

        Employees.Add(employee);
        _context?.SaveHRData();
    }

    public bool Update(Employee employee) {
        Validate(employee);

        var index = Employees.FindIndex(item => string.Equals(item.Id, employee.Id, StringComparison.OrdinalIgnoreCase));
        if (index < 0) {
            return false;
        }

        Employees[index] = employee;
        _context?.SaveHRData();
        return true;
    }

    public bool Remove(string employeeId) {
        if (string.IsNullOrWhiteSpace(employeeId)) {
            return false;
        }

        var removed = Employees.RemoveAll(item => string.Equals(item.Id, employeeId, StringComparison.OrdinalIgnoreCase)) > 0;
        if (removed) {
            _context?.SaveHRData();
        }

        return removed;
    }

    public bool Deactivate(string employeeId) {
        var employee = GetById(employeeId);
        if (employee is null) {
            return false;
        }

        employee.Deactivate();
        _context?.SaveHRData();
        return true;
    }

    public Employee? GetById(string employeeId) =>
        string.IsNullOrWhiteSpace(employeeId)
            ? null
            : Employees.FirstOrDefault(item => string.Equals(item.Id, employeeId, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyCollection<Employee> GetAll() => Employees.ToArray();

    public IReadOnlyCollection<Employee> SearchByName(string keyword) =>
        string.IsNullOrWhiteSpace(keyword) ? [] : Employees
            .Where(employee => employee.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToArray();

    public IReadOnlyCollection<Employee> GetByDepartment(string departmentId) =>
        string.IsNullOrWhiteSpace(departmentId) ? [] : Employees
            .Where(employee => string.Equals(employee.DepartmentId, departmentId, StringComparison.OrdinalIgnoreCase))
            .ToArray();

    private static void Validate(Employee? employee) {
        if (employee is null || !Regex.IsMatch(employee.Id, "^NV-\\d{3}$") ||
            string.IsNullOrWhiteSpace(employee.FullName) || string.IsNullOrWhiteSpace(employee.DepartmentId) ||
            employee.BaseSalary < 0 || employee.DOB.AddYears(18) > employee.JoinDate ||
            !Regex.IsMatch(employee.Email, "^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$")) {
            throw new InvalidEmployeeDataException();
        }
    }
}
