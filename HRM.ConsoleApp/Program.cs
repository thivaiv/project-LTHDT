using HRM.ConsoleApp.Services;
using HRM.ConsoleApp.UI;

var menu = new HRMenu(
    new EmployeeService(),
    new DepartmentService());

menu.Run();
