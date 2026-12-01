using System;
using System.Text.Json.Serialization;

namespace HRM.ConsoleApp.Entities;

public class Contract{
    public Contract(string contractId, string type, DateOnly startDate, DateOnly endDate, bool isActive = true){
        ContractId = contractId;
        Type = type;
        StartDate = startDate;
        EndDate = endDate;
        IsActive = isActive;
    }

    [JsonInclude]
    public string ContractId { get; private set; } = string.Empty;

    [JsonInclude]
    public string Type { get; private set; } = string.Empty;

    [JsonInclude]
    public DateOnly StartDate { get; private set; }

    [JsonInclude]
    public DateOnly EndDate { get; private set; }

    [JsonInclude]
    public bool IsActive { get; private set; } = true;

    public void Renew() => EndDate = EndDate.AddYears(1);
    public void Terminate() => IsActive = false;
}
