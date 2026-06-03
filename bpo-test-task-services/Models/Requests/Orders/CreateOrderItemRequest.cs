using System;
using System.Collections.Generic;
using System.Text;

namespace BpoTestTask.Services.Models.Requests.Orders;

public class CreateOrderItemRequest
{
    public Guid ItemId { get; set; }

    public int Count { get; set; }
}
