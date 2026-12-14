using HRM.ConsoleApp.Entities;
using HRM.ConsoleApp.Exceptions;
using HRM.ConsoleApp.Factories;
using HRM.ConsoleApp.Services;
using Xunit;

namespace HRM.Tests;

public class EmployeeServiceTests {
    // Ktra thêm nv thông tin hợp lệ
    [Fact]
    public void TC01_AddEmployee_WithValidData_Succeeds() {
        var service = new EmployeeService();
        var employee = CreateEmployee("NV-001");

        service.Add(employee);
        Assert.Same(employee, service.GetById("NV-001"));
    }
    // Ktra nv có trên 18t ko
    [Fact]
    public void TC02_CreateEmployee_Under18_IsRejected() {
        var data = CreateData("NV-001") with { DOB = new DateOnly(2010, 1, 1) };

        Assert.Throws<InvalidEmployeeDataException>(() => EmployeeFactory.CreateEmployee("fulltime", data));
    }
    // Ktra email hợp lệ
    [Fact]
    public void TC03_CreateEmployee_InvalidEmail_IsRejected() {
        var data = CreateData("NV-001") with { Email = "invalid-email" };

        Assert.Throws<InvalidEmployeeDataException>(() => EmployeeFactory.CreateEmployee("fulltime", data));
    }
    // Ktra bổ nhiệm trưởng phòng cho phòng ban
    [Fact]
    public void TC04_AssignManager_ToDepartment_Succeeds() {
        var service = new DepartmentService();
        var department = new Department("D01", "Engineering");
        var manager = (Manager)EmployeeFactory.CreateEmployee("manager", CreateData("NV-001"));
        service.Add(department);

        var assigned = service.AssignManager("D01", manager);

        Assert.True(assigned);
        Assert.Equal("NV-001", department.ManagerId);
    }
    // Ktra mỗi phòng ban chỉ tối đa 1 trưởng phòng
    [Fact]
    public void TC05_AssignSecondManager_IsRejected() {
        var service = new DepartmentService();
        var department = new Department("D01", "Engineering");
        var firstManager = (Manager)EmployeeFactory.CreateEmployee("manager", CreateData("NV-001"));
        var secondManager = (Manager)EmployeeFactory.CreateEmployee("manager", CreateData("NV-002"));
        service.Add(department);
        service.AssignManager("D01", firstManager);

        Assert.Throws<InvalidOperationException>(() => service.AssignManager("D01", secondManager));
    }
    // Ktra chức năng tìm kiếm nv theo tên
    [Fact]
    public void TC06_SearchByName_ReturnsMatchingEmployees() {
        var service = new EmployeeService();
        service.Add(CreateEmployee("NV-001", "Nguyen An"));
        service.Add(CreateEmployee("NV-002", "Le Binh"));

        var result = service.SearchByName("an");

        Assert.Single(result);
        Assert.Equal("NV-001", result.Single().Id);
    }
    // Ktra chức năng lọc nv theo mã phòng ban
    [Fact]
    public void TC07_GetByDepartment_ReturnsOnlyDepartmentEmployees() {
        var service = new EmployeeService();
        service.Add(CreateEmployee("NV-001", departmentId: "D01"));
        service.Add(CreateEmployee("NV-002", departmentId: "D02"));

        var result = service.GetByDepartment("d01");

        Assert.Single(result);
        Assert.Equal("NV-001", result.Single().Id);
    }
    // Ktra chức năng cho nghỉ việc nv
    [Fact]
    public void TC08_DeactivateEmployee_ChangesActiveStatus() {
        var service = new EmployeeService();
        service.Add(CreateEmployee("NV-001"));

        var deactivated = service.Deactivate("NV-001");

        Assert.True(deactivated);
        Assert.False(service.GetById("NV-001")!.IsActive);
    }
    // Ktra khi truyền fulltime vào factory thì có ra đúng kiểu của FullTimeEmployee k
    [Fact]
    public void TC09_Factory_CreatesFullTimeEmployee() {
        var employee = EmployeeFactory.CreateEmployee("fulltime", CreateData("NV-001"));

        Assert.IsType<FullTimeEmployee>(employee);
    }
    // Ktra khi truyền parttime kèm lương theo giờ vào factory thì có ra đúng kiểu PartTimeEmployee k
    [Fact]
    public void TC10_Factory_CreatesPartTimeEmployee() {
        var employee = EmployeeFactory.CreateEmployee("parttime", CreateData("NV-001") with { HourlyRate = 50 });

        Assert.IsType<PartTimeEmployee>(employee);
    }

    private static Employee CreateEmployee(string id, string fullName = "Nguyen Van A", string departmentId = "D01") =>
        EmployeeFactory.CreateEmployee("fulltime", CreateData(id) with { FullName = fullName, DepartmentId = departmentId });

    private static EmployeeData CreateData(string id) =>
        new(id, "Nguyen Van A", new DateOnly(1990, 1, 1), "employee@example.test", "0900000000",
            1_000, new DateOnly(2024, 1, 1), "D01", Allowance: 100, InsuranceRate: 0.105m);
}
