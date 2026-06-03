using BpoTestTask.Database.Models.Base;
using BpoTestTask.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace BpoTestTask.Database.Models;

/// <summary>
/// Заказ заказчика с позициями и статусом.
/// </summary>
[Index(nameof(OrderNumber), IsUnique = true)]
public class Order : ModelBase
{
    public long OrderNumber { get; set; }

    public Guid CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    public DateTime? ShipmentDate { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.New;

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
