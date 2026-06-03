using System.ComponentModel.DataAnnotations;
using BpoTestTask.Database.Models.Base;
using Microsoft.EntityFrameworkCore;

namespace BpoTestTask.Database.Models;

/// <summary>
/// Refresh-сессия пользователя.
/// </summary>
[Index(nameof(UserId))]
[Index(nameof(JwtToken), IsUnique = true)]
[Index(nameof(RefreshToken), IsUnique = true)]
[Index(nameof(RefreshTokenExpiry))]
public class UserSession : ModelBase
{
    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    [Required]
    [MaxLength(1024)]
    public string JwtToken { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    public string RefreshToken { get; set; } = string.Empty;

    public DateTime RefreshTokenExpiry { get; set; }
}
