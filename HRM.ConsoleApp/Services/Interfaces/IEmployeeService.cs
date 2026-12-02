using System.Collections.Generic;
using HRM.ConsoleApp.Entities;

namespace HRM.ConsoleApp.Services.Interfaces;

public interface IEmployeeService {
    void Add(Employee employee);
    bool Update(Employee employee);
    bool Remove(string employeeId);
    bool Deactivate(string employeeId);
    Employee? GetById(string employeeId);
    IReadOnlyCollection<Employee> GetAll();
    IReadOnlyCollection<Employee> SearchByName(string keyword);
    IReadOnlyCollection<Employee> GetByDepartment(string departmentId);
}
