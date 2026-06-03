using System;
using System.Collections.Generic;
using System.Text;

namespace BpoTestTask.Services.Models.Responses.Customers;

public class CustomerResponse
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public decimal? Discount { get; set; }
}
