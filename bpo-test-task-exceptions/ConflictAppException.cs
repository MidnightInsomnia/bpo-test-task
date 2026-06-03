namespace BpoTestTask.Exceptions;

public class ConflictAppException(string message) : AppException(message)
{
    public override int StatusCode => 409;
}           
