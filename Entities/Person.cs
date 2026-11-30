using System;
using System.Text.Json.Serialization;

namespace HRM.ConsoleApp.Entities;

public abstract class Person {
    protected Person(string id, string fullName, DateOnly dob, string email, string phone){
        Id = id;
        FullName = fullName;
        DOB = dob;
        Email = email;
        Phone = phone;
    }

    [JsonInclude]
    public string Id { get; protected set; } = string.Empty;

    [JsonInclude]
    public string FullName { get; protected set; } = string.Empty;

    [JsonInclude]
    public DateOnly DOB { get; protected set; }

    [JsonInclude]
    public string Email { get; protected set; } = string.Empty;

    [JsonInclude]
    public string Phone { get; protected set; } = string.Empty;

    public int GetAge() {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var age = today.Year - DOB.Year;

        return DOB > today.AddYears(-age) ? age - 1 : age;
    }

    public string GetBasicInfo() => $"{Id} - {FullName}";
}
