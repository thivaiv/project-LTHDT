using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace HRM.ConsoleApp.Entities;

public class Department{
    private readonly List<Employee> _employees = [];

    public Department(string departmentId, string departmentName, string managerId = "") {
        DepartmentId = departmentId;
        DepartmentName = departmentName;
        ManagerId = managerId;
    }

    [JsonInclude]
    public string DepartmentId { get; private set; } = string.Empty;

    [JsonInclude]
    public string DepartmentName { get; private set; } = string.Empty;

    [JsonInclude]
    public string ManagerId { get; private set; } = string.Empty;

    [JsonIgnore]
    public IReadOnlyCollection<Employee> Employees => _employees.AsReadOnly();

    public void AddEmployee(Employee employee) {
        ArgumentNullException.ThrowIfNull(employee);

        if (_employees.All(item => item.Id != employee.Id)) {
            _employees.Add(employee);
        }
    }

    public void RemoveEmployee(string employeeId) =>
        _employees.RemoveAll(employee => employee.Id == employeeId);
}
