namespace BpoTestTask.Exceptions;

public class UnauthorizedAppException(string message) : AppException(message)
{
    public override int StatusCode => 401;
}
