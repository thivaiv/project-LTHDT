using System;

namespace HRM.ConsoleApp.Exceptions;

public sealed class InvalidEmployeeDataException : Exception {
    public InvalidEmployeeDataException() : base("Employee data is invalid.") { }
    public InvalidEmployeeDataException(string message) : base(message) { }
    public InvalidEmployeeDataException(string message, Exception innerException) : base(message, innerException) { }
}
