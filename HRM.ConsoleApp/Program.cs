using HRM.ConsoleApp.Config;
using HRM.ConsoleApp.Services;
using HRM.ConsoleApp.Services.Interfaces;
using HRM.ConsoleApp.UI;

namespace HRM.ConsoleApp;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // khởi tạo dữ liệu chung cho cả 2 phân hệ
        var context = DataContext.Instance;
        IEmployeeService employeeService = new EmployeeService(context);
        IDepartmentService departmentService = new DepartmentService(context);
        IPayrollService payrollService = new PayrollService(context);

        var hrMenu = new HRMenu(employeeService, departmentService);
        var employeeMenu = new EmployeeMenu(employeeService, payrollService);
        var payrollMenu = new PayrollMenu(payrollService);

        while (true)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("====================================================");
            Console.WriteLine("           HỆ THỐNG QUẢN LÝ NHÂN SỰ (HRM)           ");
            Console.WriteLine("====================================================");
            Console.ResetColor();
            Console.WriteLine("1. Phân hệ Nhân sự (HR Admin) — Hồ sơ, Phòng ban & Hợp đồng");
            Console.WriteLine("2. Cổng Nhân viên (Employee) — Tự quét thẻ chấm công & Nghỉ phép");
            Console.WriteLine("3. Phân hệ Tiền lương (Accountant / Manager) — Duyệt phép, Tính & Khóa lương");
            Console.WriteLine("0. Thoát chương trình");
            Console.Write("Chọn phân hệ (0-3): ");

            var choice = Console.ReadLine()?.Trim();
            if (choice == "0")
            {
                Console.WriteLine("Tạm biệt!");
                break;
            }

            switch (choice)
            {
                case "1":
                    hrMenu.Run();
                    break;
                case "2":
                    employeeMenu.Show();
                    break;
                case "3":
                    payrollMenu.Show();
                    break;
                default:
                    Console.WriteLine("Lựa chọn ko hợp lệ, thử lại nhé!");
                    break;
            }
        }
    }
}
