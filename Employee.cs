using System;

namespace HRM.ConsoleApp.Entities;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(FullTimeEmployee), "fulltime")]
[JsonDerivedType(typeof(PartTimeEmployee), "parttime")]
[JsonDerivedType(typeof(ContractEmployee), "contract")]
[JsonDerivedType(typeof(Manager), "manager")]
public abstract class Employee : Person{
    public decimal BaseSalary { get; set; }
    public DateOnly JoinDate { get; set; }
    public string DepartmentId { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public virtual decimal CalculateBasePay() => BaseSalary;
    public virtual void DisplayInfo() => Console.WriteLine(GetBasicInfo());
}