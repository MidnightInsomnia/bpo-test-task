namespace BpoTestTask.Services.Models.Requests.Users;

public class UpdateUserRequest
{
    public Guid Id { get; set; }

    public string Login { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public Guid? CustomerId { get; set; }

    public bool IsActive { get; set; }
}