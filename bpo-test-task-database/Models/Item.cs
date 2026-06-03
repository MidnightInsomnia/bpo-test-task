using System.ComponentModel.DataAnnotations;
using BpoTestTask.Database.Models.Base;
using Microsoft.EntityFrameworkCore;

namespace BpoTestTask.Database.Models;

/// <summary>
/// Товар, доступный для заказа.
/// </summary>
[Index(nameof(Code), IsUnique = true)]
public class Item : ModelBase
{
    [Required]
    [MaxLength(12)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Precision(18, 2)]
    public decimal Price { get; set; }

    [Required]
    [MaxLength(30)]
    public string Category { get; set; } = string.Empty;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
