namespace HomeSense.Handlers.Exceptions;

public class ForbiddenException : Exception
{
    public ForbiddenException(string message) : base(message) {}
}