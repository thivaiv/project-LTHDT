namespace HRM.ConsoleApp.Exceptions;

public class AttendanceViolationException : Exception
{
    public AttendanceViolationException(string message) : base(message) { }
}
