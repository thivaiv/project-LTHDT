using System;
using System.Text.Json.Serialization;

namespace HRM.ConsoleApp.Entities;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(FullTimeEmployee), "fulltime")]
[JsonDerivedType(typeof(PartTimeEmployee), "parttime")]
[JsonDerivedType(typeof(ContractEmployee), "contract")]
[JsonDerivedType(typeof(Manager), "manager")]
public abstract class Employee : Person {
    protected Employee(
        string id,
        string fullName,
        DateOnly dob,
        string email,
        string phone,
        decimal baseSalary,
        DateOnly joinDate,
        string departmentId,
        bool isActive)
        : base(id, fullName, dob, email, phone) {
        BaseSalary = baseSalary;
        JoinDate = joinDate;
        DepartmentId = departmentId;
        IsActive = isActive;
    }

    [JsonInclude]
    public decimal BaseSalary { get; protected set; }

    [JsonInclude]
    public DateOnly JoinDate { get; protected set; }

    [JsonInclude]
    public string DepartmentId { get; protected set; } = string.Empty;

    [JsonInclude]
    public bool IsActive { get; protected set; } = true;

    public virtual decimal CalculateBasePay() => BaseSalary;
    public virtual void DisplayInfo() => Console.WriteLine(GetBasicInfo());

    // vô hiệu hóa và điều chuyển phòng ban
    public void Deactivate() => IsActive = false;
    public void ChangeDepartment(string departmentId) => DepartmentId = departmentId;
}
