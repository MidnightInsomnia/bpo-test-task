using BpoTestTask.Models.Enums;

namespace BpoTestTask.Services.Models.Responses.Orders;

/// <summary>
/// Детальная информация о заказе.
/// </summary>
public class OrderResponse
{
    public Guid Id { get; set; }

    public long OrderNumber { get; set; }

    public Guid CustomerId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; }

    public DateTime? ShipmentDate { get; set; }

    public OrderStatus Status { get; set; }

    public string StatusName => Status switch
    {
        OrderStatus.New => "Новый",
        OrderStatus.InProgress => "Выполняется",
        OrderStatus.Completed => "Выполнен",
        _ => "Неизвестно"
    };

    public List<OrderItemResponse> Items { get; set; } = new();

    public decimal TotalPrice => Items.Sum(x => x.TotalPrice);
}
