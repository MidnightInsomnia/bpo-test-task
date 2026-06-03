namespace BpoTestTask.Exceptions;

public class NotFoundAppException(string message) : AppException(message)
{
    public override int StatusCode => 404;
}
