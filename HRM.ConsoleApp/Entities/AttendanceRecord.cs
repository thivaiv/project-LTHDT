using HRM.ConsoleApp.Config;
using HRM.ConsoleApp.Exceptions;

namespace HRM.ConsoleApp.Entities;

public class AttendanceRecord
{
    public string RecordId { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public TimeOnly CheckIn { get; set; }
    public TimeOnly CheckOut { get; set; }
    public double ActualHours { get; set; }
    public double OtHours { get; set; }

    public AttendanceRecord() { }

    public AttendanceRecord(string recordId, string employeeId, DateOnly date, TimeOnly checkIn, TimeOnly checkOut)
    {
        RecordId = recordId;
        EmployeeId = employeeId;
        Date = date;
        CheckIn = checkIn;
        CheckOut = checkOut;
        CalculateWorkHours();
    }

    public void CalculateWorkHours()
    {
        // br03: giờ ra phải sau giờ vào
        if (CheckOut <= CheckIn)
        {
            throw new AttendanceViolationException($"Giờ CheckOut ({CheckOut}) phải sau giờ CheckIn ({CheckIn})");
        }

        var duration = (CheckOut - CheckIn).TotalHours;

        if (duration > 8.0)
        {
            ActualHours = 8.0;
            var overtime = duration - 8.0;

            // chỉ tính max ot 4h / ngày
            var maxOt = AppConfig.Instance.MaxOvertimeHoursPerDay;
            OtHours = overtime > maxOt ? maxOt : overtime;
        }
        else
        {
            ActualHours = duration;
            OtHours = 0.0;
        }
    }

    // giờ muộn (8h30)
    public bool IsLate() => CheckIn > new TimeOnly(8, 30);
}
