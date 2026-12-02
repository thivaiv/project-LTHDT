using System.Collections.Generic;
using HRM.ConsoleApp.Entities;

namespace HRM.ConsoleApp.Services.Interfaces;

public interface IContractService {
    void Add(Contract contract);
    bool Remove(string contractId);
    Contract? GetById(string contractId);
    IReadOnlyCollection<Contract> GetAll();
    bool Renew(string contractId);
    bool Terminate(string contractId);
}
