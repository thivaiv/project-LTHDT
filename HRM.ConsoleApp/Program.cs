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

        IPayrollService payrollService = new PayrollService();
        var payrollMenu = new PayrollMenu(payrollService);

        while (true)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("====================================================");
            Console.WriteLine("           HỆ THỐNG QUẢN LÝ NHÂN SỰ (HRM)           ");
            Console.WriteLine("====================================================");
            Console.ResetColor();
            Console.WriteLine("1. Quản lý Hồ sơ Nhân sự, Phòng ban & Hợp đồng");
            Console.WriteLine("2. Quản lý Chấm công, Nghỉ phép & Tiền lương");
            Console.WriteLine("0. Thoát chương trình");
            Console.Write("Chọn phân hệ (0-2): ");

            var choice = Console.ReadLine()?.Trim();
            if (choice == "0")
            {
                Console.WriteLine("Tạm biệt!");
                break;
            }

            switch (choice)
            {
                case "1":
                    // menu HR (tv1)
                    Console.WriteLine("\nPhân hệ 1 đang chờ ghép nối từ nhánh tv1.");
                    break;
                case "2":
                    payrollMenu.Show();
                    break;
                default:
                    Console.WriteLine("Lựa chọn ko hợp lệ, thử lại nhé!");
                    break;
            }
        }
    }
}
