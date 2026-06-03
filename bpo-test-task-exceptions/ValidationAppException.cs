namespace BpoTestTask.Exceptions;

public class ValidationAppException(string message) : AppException(message)
{
    public override int StatusCode => 400;
}
