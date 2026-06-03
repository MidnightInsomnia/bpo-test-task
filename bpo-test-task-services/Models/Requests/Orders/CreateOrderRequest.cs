namespace BpoTestTask.Services.Models.Requests.Orders;

public class CreateOrderRequest
{
    public List<CreateOrderItemRequest> Items { get; set; } = new();
}