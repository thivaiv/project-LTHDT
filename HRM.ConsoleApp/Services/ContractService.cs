using System;
using System.Collections.Generic;
using System.Linq;
using HRM.ConsoleApp.Entities;
using HRM.ConsoleApp.Services.Interfaces;

namespace HRM.ConsoleApp.Services;

public class ContractService : IContractService {
    private readonly Dictionary<string, Contract> _contracts = new(StringComparer.OrdinalIgnoreCase);

    public void Add(Contract contract) {
        ArgumentNullException.ThrowIfNull(contract);

        if (string.IsNullOrWhiteSpace(contract.ContractId)) {
            throw new ArgumentException("Contract id is required.", nameof(contract));
        }

        if (!_contracts.TryAdd(contract.ContractId, contract)) {
            throw new ArgumentException($"Contract id '{contract.ContractId}' already exists.", nameof(contract));
        }
    }

    public bool Remove(string contractId) =>
        !string.IsNullOrWhiteSpace(contractId) && _contracts.Remove(contractId);

    public Contract? GetById(string contractId) =>
        !string.IsNullOrWhiteSpace(contractId) && _contracts.TryGetValue(contractId, out var contract) ? contract : null;

    public IReadOnlyCollection<Contract> GetAll() => _contracts.Values.ToArray();

    public bool Renew(string contractId) {
        var contract = GetById(contractId);
        if (contract is null) {
            return false;
        }

        contract.Renew();
        return true;
    }

    public bool Terminate(string contractId) {
        var contract = GetById(contractId);
        if (contract is null) {
            return false;
        }

        contract.Terminate();
        return true;
    }
}
