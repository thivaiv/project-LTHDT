using System;
using System.Collections.Generic;
using System.Linq;
using HRM.ConsoleApp.Config;
using HRM.ConsoleApp.Entities;
using HRM.ConsoleApp.Services.Interfaces;

namespace HRM.ConsoleApp.Services;

public class ContractService : IContractService {
    private readonly DataContext? _context;
    private readonly List<Contract> _localContracts = [];

    // constructor rỗng dùng cho unit test độc lập
    public ContractService() { }

    // constructor nối DataContext dùng chung khi chạy app
    public ContractService(DataContext context) {
        _context = context;
    }

    private List<Contract> Contracts => _context?.Contracts ?? _localContracts;

    public void Add(Contract contract) {
        ArgumentNullException.ThrowIfNull(contract);

        if (string.IsNullOrWhiteSpace(contract.ContractId)) {
            throw new ArgumentException("Mã hợp đồng là bắt buộc.", nameof(contract));
        }

        if (Contracts.Any(item => string.Equals(item.ContractId, contract.ContractId, StringComparison.OrdinalIgnoreCase))) {
            throw new ArgumentException($"Mã hợp đồng '{contract.ContractId}' đã tồn tại.", nameof(contract));
        }

        Contracts.Add(contract);
        _context?.SaveHRData();
    }

    public bool Remove(string contractId) {
        if (string.IsNullOrWhiteSpace(contractId)) {
            return false;
        }

        var removed = Contracts.RemoveAll(item => string.Equals(item.ContractId, contractId, StringComparison.OrdinalIgnoreCase)) > 0;
        if (removed) {
            _context?.SaveHRData();
        }

        return removed;
    }

    public Contract? GetById(string contractId) =>
        string.IsNullOrWhiteSpace(contractId)
            ? null
            : Contracts.FirstOrDefault(item => string.Equals(item.ContractId, contractId, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyCollection<Contract> GetAll() => Contracts.ToArray();

    public bool Renew(string contractId) {
        var contract = GetById(contractId);
        if (contract is null) {
            return false;
        }

        contract.Renew();
        _context?.SaveHRData();
        return true;
    }

    public bool Terminate(string contractId) {
        var contract = GetById(contractId);
        if (contract is null) {
            return false;
        }

        contract.Terminate();
        _context?.SaveHRData();
        return true;
    }
}
