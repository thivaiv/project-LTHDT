using HRM.ConsoleApp.Services;

namespace HRM.ConsoleApp.UI;

// khung menu console cho phần chấm công và tính lương

public class PayrollMenu
{
    private readonly IPayrollService _payrollService;

    public PayrollMenu(IPayrollService payrollService)
    {
        _payrollService = payrollService;
    }

    public void Show()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("====================================================");
            Console.WriteLine("       QUẢN LÝ CHẤM CÔNG, NGHỈ PHÉP & TIỀN LƯƠNG    ");
            Console.WriteLine("====================================================");
            Console.WriteLine("1. Ghi nhận chấm công hàng ngày");
            Console.WriteLine("2. Xem lịch sử chấm công");
            Console.WriteLine("3. Nộp đơn xin nghỉ phép");
            Console.WriteLine("4. Duyệt / Từ chối đơn nghỉ phép");
            Console.WriteLine("5. Tính bảng lương tháng");
            Console.WriteLine("6. Khóa sổ bảng lương");
            Console.WriteLine("7. Xem và in phiếu lương");
            Console.WriteLine("0. Back");
            Console.Write("Chọn chức năng (0-7): ");

            var choice = Console.ReadLine()?.Trim();
            if (choice == "0") break;

            try
            {
                switch (choice)
                {
                    case "1": HandleLogAttendance(); break;
                    case "2": HandleViewAttendance(); break;
                    case "3": HandleSubmitLeave(); break;
                    case "4": HandleReviewLeave(); break;
                    case "5": HandleGeneratePayroll(); break;
                    case "6": HandleLockPayroll(); break;
                    case "7": HandleExportPayslip(); break;
                    default:
                        Console.WriteLine("Lựa chọn ko hợp lệ, nhập lại nhé!");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[LỖI]: {ex.Message}");
            }
        }
    }

    // test
    private void HandleLogAttendance() => Console.WriteLine("Chức năng ghi nhận chấm công");
    private void HandleViewAttendance() => Console.WriteLine("Chức năng xem lịch sử chấm công");
    private void HandleSubmitLeave() => Console.WriteLine("Chức năng nộp đơn nghỉ phép");
    private void HandleReviewLeave() => Console.WriteLine("Chức năng duyệt đơn nghỉ phép");
    private void HandleGeneratePayroll() => Console.WriteLine("Chức năng tính bảng lương tháng");
    private void HandleLockPayroll() => Console.WriteLine("Chức năng khóa sổ bảng lương");
    private void HandleExportPayslip() => Console.WriteLine("Chức năng xuất phiếu lương");
}
