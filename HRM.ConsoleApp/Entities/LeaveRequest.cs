namespace HRM.ConsoleApp.Entities;

// đơn xin nghỉ phép (+trạng thái duyệt đơn)

public enum LeaveStatus
{
    Pending,
    Approved,
    Rejected
}

public class LeaveRequest
{
    public string RequestId { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string LeaveType { get; set; } = "ANNUAL"; // loại nghỉ
    // ANNUAL (phép năm), SICK (ốm), UNPAID (ko lương)
    public string Reason { get; set; } = string.Empty;
    public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
    public bool IsPaidLeave { get; set; } = true; // nghỉ có lương hay ko

    public LeaveRequest() { }

    public LeaveRequest(string requestId, string employeeId, DateOnly startDate, DateOnly endDate, string leaveType, string reason, bool isPaidLeave = true)
    {
        if (endDate < startDate)
        {
            throw new ArgumentException("Ngày kết thúc nghỉ phép không thể trước ngày bắt đầu");
        }

        RequestId = requestId;
        EmployeeId = employeeId;
        StartDate = startDate;
        EndDate = endDate;
        LeaveType = leaveType;
        Reason = reason;
        Status = LeaveStatus.Pending;
        IsPaidLeave = isPaidLeave;
    }

    public int GetLeaveDays() => EndDate.DayNumber - StartDate.DayNumber + 1;

    public void Approve() => Status = LeaveStatus.Approved;

    public void Reject() => Status = LeaveStatus.Rejected;
}
