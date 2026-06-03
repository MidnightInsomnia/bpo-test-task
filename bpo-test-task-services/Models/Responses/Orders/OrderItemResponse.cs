using System;
using System.Collections.Generic;
using System.Text;

namespace BpoTestTask.Services.Models.Responses.Orders;

public class OrderItemResponse
{
    public Guid Id { get; set; }

    public Guid ItemId { get; set; }

    public string ItemCode { get; set; } = string.Empty;

    public string ItemName { get; set; } = string.Empty;

    public int ItemsCount { get; set; }

    public decimal ItemPrice { get; set; }

    public decimal TotalPrice => ItemsCount * ItemPrice;
}
