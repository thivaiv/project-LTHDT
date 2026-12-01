using System;
using System.Text.Json.Serialization;

namespace HRM.ConsoleApp.Entities;

public class Manager : FullTimeEmployee {
    public Manager(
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
        decimal bonusResponsibility,
        bool isActive = true)
        : base(id, fullName, dob, email, phone, baseSalary, joinDate, departmentId, allowance, insuranceRate, isActive) {
        BonusResponsibility = bonusResponsibility;
    }

    [JsonInclude]
    public decimal BonusResponsibility { get; private set; }

    public void ApproveLeave() { }
    public void AssignRole() { }
}
