using BpoTestTask.Database.Models.Base;
using Microsoft.EntityFrameworkCore;

namespace BpoTestTask.Database.Models;

/// <summary>
/// Позиция товара в заказе.
/// </summary>
public class OrderItem : ModelBase
{
    public Guid OrderId { get; set; }

    public Order Order { get; set; } = null!;

    public Guid ItemId { get; set; }

    public Item Item { get; set; } = null!;

    public int ItemsCount { get; set; }

    [Precision(18, 2)]
    public decimal ItemPrice { get; set; }
}
