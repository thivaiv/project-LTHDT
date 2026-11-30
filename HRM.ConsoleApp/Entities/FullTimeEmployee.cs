using System;
using System.Text.Json.Serialization;

namespace HRM.ConsoleApp.Entities;

public class FullTimeEmployee : Employee {
    public FullTimeEmployee(
        string id,
        string fullName,
        DateOnly dob,
        string email,
        string phone,
        decimal baseSalary,
        DateOnly joinDate,
        string departmentId,
        decimal allowance,
        decimal insuranceRate,
        bool isActive = true)
        : base(id, fullName, dob, email, phone, baseSalary, joinDate, departmentId, isActive) {
        Allowance = allowance;
        InsuranceRate = insuranceRate;
    }

    [JsonInclude]
    public decimal Allowance { get; private set; }

    [JsonInclude]
    public decimal InsuranceRate { get; private set; }

    public override decimal CalculateBasePay() => BaseSalary + Allowance - BaseSalary * InsuranceRate;
    public override void DisplayInfo() =>
        Console.WriteLine($"{GetBasicInfo()} - Full-time");
}
