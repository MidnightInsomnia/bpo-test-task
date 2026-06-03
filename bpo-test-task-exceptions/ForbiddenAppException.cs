namespace BpoTestTask.Exceptions;

public class ForbiddenAppException(string message) : AppException(message)
{
    public override int StatusCode => 403;
}
