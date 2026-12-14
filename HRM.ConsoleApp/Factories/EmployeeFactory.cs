using System;
using System.Text.RegularExpressions;
using HRM.ConsoleApp.Entities;
using HRM.ConsoleApp.Exceptions;

namespace HRM.ConsoleApp.Factories;

public sealed record EmployeeData(
    string Id,
    string FullName,
    DateOnly DOB,
    string Email,
    string Phone,
    decimal BaseSalary,
    DateOnly JoinDate,
    string DepartmentId,
    bool IsActive = true,
    decimal Allowance = 0,
    decimal InsuranceRate = 0,
    decimal HourlyRate = 0,
    decimal ContractValue = 0,
    decimal TaxRate = 0,
    Contract? Contract = null,
    decimal BonusResponsibility = 0);

public static class EmployeeFactory {
    public static Employee CreateEmployee(string employeeType, object employeeData) {
        if (employeeData is not EmployeeData data) {
            throw new ArgumentException("Employee data must be an EmployeeData instance.", nameof(employeeData));
        }

        Validate(data);

        return employeeType.Trim().ToLowerInvariant() switch {
            "fulltime" => new FullTimeEmployee(data.Id, data.FullName, data.DOB, data.Email, data.Phone,
                data.BaseSalary, data.JoinDate, data.DepartmentId, data.Allowance, data.InsuranceRate, data.IsActive),
            "parttime" => new PartTimeEmployee(data.Id, data.FullName, data.DOB, data.Email, data.Phone,
                data.BaseSalary, data.JoinDate, data.DepartmentId, data.HourlyRate, data.IsActive),
            "contract" => new ContractEmployee(data.Id, data.FullName, data.DOB, data.Email, data.Phone,
                data.BaseSalary, data.JoinDate, data.DepartmentId, data.ContractValue, data.TaxRate, data.Contract, data.IsActive),
            "manager" => new Manager(data.Id, data.FullName, data.DOB, data.Email, data.Phone,
                data.BaseSalary, data.JoinDate, data.DepartmentId, data.Allowance, data.InsuranceRate,
                data.BonusResponsibility, data.IsActive),
            _ => throw new ArgumentException("Unsupported employee type.", nameof(employeeType))
        };
    }

    private static void Validate(EmployeeData data) {
        if (!Regex.IsMatch(data.Id, "^NV-\\d{3}$") || string.IsNullOrWhiteSpace(data.FullName) ||
            string.IsNullOrWhiteSpace(data.DepartmentId) ||
            !Regex.IsMatch(data.Email, "^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$")) {
            throw new InvalidEmployeeDataException("Employee id, name, department id, or email is invalid.");
        }

        if (data.DOB.AddYears(18) > data.JoinDate ||
            data.BaseSalary < 0 || data.HourlyRate < 0 || data.ContractValue < 0 ||
            data.Allowance < 0 || data.BonusResponsibility < 0 ||
            data.InsuranceRate is < 0 or > 1 || data.TaxRate is < 0 or > 1) {
            throw new InvalidEmployeeDataException("Employee data contains an invalid date or monetary value.");
        }
    }
}
