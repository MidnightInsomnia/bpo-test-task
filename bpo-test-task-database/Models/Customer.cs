using System.ComponentModel.DataAnnotations;
using BpoTestTask.Database.Models.Base;
using Microsoft.EntityFrameworkCore;

namespace BpoTestTask.Database.Models;

/// <summary>
/// Заказчик, для которого создаются заказы.
/// </summary>
[Index(nameof(Code), IsUnique = true)]
public class Customer : ModelBase
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(9)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;

    [Precision(5, 2)]
    public decimal? Discount { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
