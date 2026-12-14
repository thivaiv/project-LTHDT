using HRM.ConsoleApp.Entities;

namespace HRM.ConsoleApp.Services.Interfaces;

// interface cho bộ phận kế toán & quản lý chấm công (uc05 - uc08)

public interface IPayrollService
{
    AttendanceRecord LogAttendance(string employeeId, DateOnly date, TimeOnly checkIn, TimeOnly checkOut);                                  // uc05: chấm công

    LeaveRequest SubmitLeaveRequest(string employeeId, DateOnly startDate, DateOnly endDate, string leaveType, string reason, bool isPaid); // uc06: nộp đơn nghỉ
    void ReviewLeaveRequest(string requestId, bool isApproved);                                                                             // uc06: duyệt đơn nghỉ

    PayrollReport GenerateMonthlyPayroll(string monthYear);                                                                                 // uc07: tính bảng lương

    void LockPayroll(string monthYear);                                                                                                     // uc08: khóa sổ (br08)

    string ExportPayslip(string employeeId, string monthYear);                                                                              // uc08: xuất phiếu lương
    List<AttendanceRecord> GetAttendances(string employeeId, string monthYear);
    List<LeaveRequest> GetLeaveRequests(string employeeId);
}
