namespace BpoTestTask.Services.Models.Responses.Users;

public class UserResponse
{
    public Guid Id { get; set; }

    public string Login { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public Guid? CustomerId { get; set; }

    public string? CustomerName { get; set; }

    public bool IsActive { get; set; }
}