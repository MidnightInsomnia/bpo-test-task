using System.ComponentModel.DataAnnotations;
using BpoTestTask.Database.Models.Base;
using BpoTestTask.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace BpoTestTask.Database.Models;

/// <summary>
/// Пользователь системы и его роль.
/// </summary>
[Index(nameof(Login), IsUnique = true)]
public class User : ModelBase
{
    [Required]
    [MaxLength(100)]
    public string Login { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; }

    public Guid? CustomerId { get; set; }

    public Customer? Customer { get; set; }

    public bool IsActive { get; set; } = true;

    public List<UserSession> Sessions { get; set; } = [];
}
