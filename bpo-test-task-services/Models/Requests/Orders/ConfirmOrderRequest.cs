namespace BpoTestTask.Services.Models.Requests.Orders;

public class ConfirmOrderRequest
{
    public Guid Id { get; set; }

    public DateTime ShipmentDate { get; set; }
}