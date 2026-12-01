using System;
using System.Text.Json.Serialization;

namespace HRM.ConsoleApp.Entities;

public class PartTimeEmployee : Employee {
    public PartTimeEmployee(
        string id,
        string fullName,
        DateOnly dob,
        string email,
        string phone,
        decimal baseSalary,
        DateOnly joinDate,
        string departmentId,
        decimal hourlyRate,
        bool isActive = true)
        : base(id, fullName, dob, email, phone, baseSalary, joinDate, departmentId, isActive) {
        HourlyRate = hourlyRate;
    }

    [JsonInclude]
    public decimal HourlyRate { get; private set; }
    public override void DisplayInfo() =>
        Console.WriteLine($"{GetBasicInfo()} - Part-time");
}
