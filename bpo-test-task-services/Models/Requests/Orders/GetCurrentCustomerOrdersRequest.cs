using BpoTestTask.Services.Models.Requests.Pagination;

namespace BpoTestTask.Services.Models.Requests.Orders;

public class GetCurrentCustomerOrdersRequest : PageRequest
{
    public string? Status { get; set; }
}
