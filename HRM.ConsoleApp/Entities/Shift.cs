namespace HRM.ConsoleApp.Entities;

public class Shift
{
    public string ShiftId { get; set; } = string.Empty;
    public string ShiftName { get; set; } = string.Empty;
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public double Coefficient { get; set; } = 1.0; // hệ số lương tùy theo ca (ca đêm lương cao hơn, vv)

    public Shift() { }

    public Shift(string shiftId, string shiftName, TimeOnly startTime, TimeOnly endTime, double coefficient = 1.0)
    {
        ShiftId = shiftId;
        ShiftName = shiftName;
        StartTime = startTime;
        EndTime = endTime;
        Coefficient = coefficient;
    }

    public bool IsNightShift() => StartTime.Hour >= 22 || EndTime.Hour <= 6;
}
