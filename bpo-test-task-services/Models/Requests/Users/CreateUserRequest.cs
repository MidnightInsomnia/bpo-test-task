namespace BpoTestTask.Services.Models.Requests.Users;

public class CreateUserRequest
{
    public string Login { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public Guid? CustomerId { get; set; }
}