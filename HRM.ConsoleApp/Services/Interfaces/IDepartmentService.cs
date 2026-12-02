using System.Collections.Generic;
using HRM.ConsoleApp.Entities;

namespace HRM.ConsoleApp.Services.Interfaces;

public interface IDepartmentService {
    void Add(Department department);
    bool Remove(string departmentId);
    Department? GetById(string departmentId);
    IReadOnlyCollection<Department> GetAll();
    bool AddEmployee(string departmentId, Employee employee);
    bool RemoveEmployee(string departmentId, string employeeId);
    bool AssignManager(string departmentId, Manager manager);
    bool TransferEmployee(string fromDepartmentId, string toDepartmentId, string employeeId);
}
