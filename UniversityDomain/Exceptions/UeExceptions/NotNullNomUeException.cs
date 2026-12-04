namespace UniversityDomain.Exceptions.UeExceptions;

public class NotNullNomUeException : Exception
{
    public NotNullNomUeException() : base() { }
    public NotNullNomUeException(string message) : base(message) { }
    public NotNullNomUeException(string message, Exception inner) : base(message, inner) { }
}