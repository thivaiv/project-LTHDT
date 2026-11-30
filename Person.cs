using System;

namespace HRM.ConsoleApp.Entities;

public abstract class Person{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateOnly DOB { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int GetAge() => DateOnly.FromDateTime(DateTime.Today).Year - DOB.Year;
    public string GetBasicInfo() => $"{Id} - {FullName}";
}