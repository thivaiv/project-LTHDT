using System;
using System.Text.Json.Serialization;

namespace HRM.ConsoleApp.Entities;

public class ContractEmployee : Employee {
    public ContractEmployee(
        string id,
        string fullName,
        DateOnly dob,
        string email,
        string phone,
        decimal baseSalary,
        DateOnly joinDate,
        string departmentId,
        decimal contractValue,
        decimal taxRate,
        Contract? contract = null,
        bool isActive = true)
        : base(id, fullName, dob, email, phone, baseSalary, joinDate, departmentId, isActive) {
        ContractValue = contractValue;
        TaxRate = taxRate;
        Contract = contract;
    }

    [JsonInclude]
    public decimal ContractValue { get; private set; }

    [JsonInclude]
    public decimal TaxRate { get; private set; }

    [JsonInclude]
    public Contract? Contract { get; private set; }

    public override decimal CalculateBasePay() => ContractValue * (1 - TaxRate);
    public override void DisplayInfo() =>
        Console.WriteLine($"{GetBasicInfo()} - Contract");
}
