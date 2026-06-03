using BpoTestTask.Database.Repositories;
using BpoTestTask.Services;
using BpoTestTask.Services.Base;
using BpoTestTask.Exceptions;
using BpoTestTask.Services.Models.Requests.Orders;
using BpoTestTask.Services.Models.Requests.Pagination;
using BpoTestTask.Services.Models.Responses.Orders;
using BpoTestTask.Services.Models.Responses.Pagination;
using BpoTestTask.Database.Models;
using BpoTestTask.Models.Enums;

namespace BpoTestTask.Services;

public class OrderService(
    IOrderRepository orderRepository,
    IItemRepository itemRepository)
    : ServiceBase<Order>(orderRepository), IOrderService
{
    public async Task<PageResponse<OrderResponse>> GetPageAsync(
        PageRequest request,
        CancellationToken cancellationToken = default)
    {
        var page = await orderRepository.GetDetailedPageAsync(
            request.NormalizedPageNumber,
            request.NormalizedPageSize,
            cancellationToken);

        var orders = page
            .Select(MapToResponse)
            .ToList();

        var totalCount = await orderRepository.CountAsync(cancellationToken);

        return PageResponse<OrderResponse>.Create(
            orders,
            request.NormalizedPageNumber,
            request.NormalizedPageSize,
            totalCount);
    }

    public async Task<OrderResponse> GetByIdAsync(
        GetOrderRequest request,
        UserRole currentUserRole,
        Guid? currentCustomerId,
        CancellationToken cancellationToken = default)
    {
        if (request.Id == Guid.Empty)
        {
            throw new ValidationAppException("Id заказа обязателен.");
        }

        var order = await orderRepository.GetDetailedByIdAsync(
            request.Id,
            cancellationToken);

        if (order is null)
        {
            throw new NotFoundAppException("Заказ не найден.");
        }

        if (currentUserRole == UserRole.Customer)
        {
            if (!currentCustomerId.HasValue)
            {
                throw new UnauthorizedAppException("В токене отсутствует CustomerId.");
            }

            if (order.CustomerId != currentCustomerId.Value)
            {
                throw new ForbiddenAppException("Нет доступа к этому заказу.");
            }
        }

        return MapToResponse(order);
    }

    public async Task<PageResponse<OrderResponse>> GetCurrentCustomerOrdersAsync(
        Guid customerId,
        GetCurrentCustomerOrdersRequest request,
        CancellationToken cancellationToken = default)
    {
        if (customerId == Guid.Empty)
        {
            throw new UnauthorizedAppException("Некорректный CustomerId.");
        }

        var status = ParseOptionalStatus(request.Status);

        var page = await orderRepository.GetByCustomerIdPageAsync(
            customerId,
            status,
            request.NormalizedPageNumber,
            request.NormalizedPageSize,
            cancellationToken);

        var orders = page
            .Select(MapToResponse)
            .ToList();

        var totalCount = await orderRepository.CountByCustomerIdAsync(
            customerId,
            status,
            cancellationToken);

        return PageResponse<OrderResponse>.Create(
            orders,
            request.NormalizedPageNumber,
            request.NormalizedPageSize,
            totalCount);
    }

    public async Task<OrderResponse> CreateAsync(
        Guid customerId,
        CreateOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        if (customerId == Guid.Empty)
        {
            throw new UnauthorizedAppException("Некорректный CustomerId.");
        }

        ValidateCreateRequest(request);

        var itemIds = request.Items
            .Select(x => x.ItemId)
            .Distinct()
            .ToList();

        var items = await itemRepository.GetByIdsAsync(
            itemIds,
            cancellationToken);

        if (items.Count != itemIds.Count)
        {
            throw new NotFoundAppException("Один или несколько товаров не найдены.");
        }

        var itemsById = items.ToDictionary(x => x.Id);

        var order = new Order
        {
            CustomerId = customerId,
            OrderDate = DateTime.UtcNow,
            Status = OrderStatus.New,
            Items = request.Items
                .Select(x =>
                {
                    var item = itemsById[x.ItemId];

                    return new OrderItem
                    {
                        ItemId = item.Id,
                        ItemsCount = x.Count,
                        ItemPrice = item.Price
                    };
                })
                .ToList()
        };

        await orderRepository.AddAsync(order, cancellationToken);
        await orderRepository.SaveChangesAsync(cancellationToken);

        var createdOrder = await orderRepository.GetDetailedByIdAsync(
            order.Id,
            cancellationToken);

        return MapToResponse(createdOrder!);
    }

    public async Task<OrderResponse> ConfirmAsync(
        ConfirmOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Id == Guid.Empty)
        {
            throw new ValidationAppException("Id заказа обязателен.");
        }

        var order = await orderRepository.GetDetailedByIdAsync(
            request.Id,
            cancellationToken);

        if (order is null)
        {
            throw new NotFoundAppException("Заказ не найден.");
        }

        if (order.Status != OrderStatus.New)
        {
            throw new ConflictAppException("Подтвердить можно только новый заказ.");
        }

        if (request.ShipmentDate == default)
        {
            throw new ValidationAppException("Дата отгрузки обязательна.");
        }

        var shipmentDateUtc = request.ShipmentDate.Kind switch
        {
            DateTimeKind.Utc => request.ShipmentDate,
            DateTimeKind.Local => request.ShipmentDate.ToUniversalTime(),
            _ => DateTime.SpecifyKind(request.ShipmentDate, DateTimeKind.Utc)
        };

        if (shipmentDateUtc < order.OrderDate)
        {
            throw new ValidationAppException("Дата отгрузки не может быть раньше даты заказа.");
        }

        order.ShipmentDate = shipmentDateUtc;
        order.Status = OrderStatus.InProgress;

        orderRepository.Update(order);
        await orderRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(order);
    }

    public async Task<OrderResponse> CompleteAsync(
        CompleteOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Id == Guid.Empty)
        {
            throw new ValidationAppException("Id заказа обязателен.");
        }

        var order = await orderRepository.GetDetailedByIdAsync(
            request.Id,
            cancellationToken);

        if (order is null)
        {
            throw new NotFoundAppException("Заказ не найден.");
        }

        if (order.Status != OrderStatus.InProgress)
        {
            throw new ConflictAppException("Завершить можно только выполняемый заказ.");
        }

        order.Status = OrderStatus.Completed;

        orderRepository.Update(order);
        await orderRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(order);
    }

    public async Task DeleteCurrentCustomerOrderAsync(
        DeleteOrderRequest request,
        Guid currentCustomerId,
        CancellationToken cancellationToken = default)
    {
        if (request.Id == Guid.Empty)
        {
            throw new ValidationAppException("Id заказа обязателен.");
        }

        var order = await orderRepository.GetDetailedByIdAsync(
            request.Id,
            cancellationToken);

        if (order is null)
        {
            throw new NotFoundAppException("Заказ не найден.");
        }

        if (order.CustomerId != currentCustomerId)
        {
            throw new ForbiddenAppException("Нет доступа к этому заказу.");
        }

        if (order.Status != OrderStatus.New)
        {
            throw new ConflictAppException("Можно удалить только новый заказ.");
        }

        orderRepository.Delete(order);
        await orderRepository.SaveChangesAsync(cancellationToken);
    }

    private static void ValidateCreateRequest(CreateOrderRequest request)
    {
        if (request.Items.Count == 0)
        {
            throw new ValidationAppException("Заказ должен содержать хотя бы один товар.");
        }

        if (request.Items.Any(x => x.ItemId == Guid.Empty))
        {
            throw new ValidationAppException("Id товара обязателен.");
        }

        if (request.Items.Any(x => x.Count <= 0))
        {
            throw new ValidationAppException("Количество товара должно быть больше 0.");
        }

        var hasDuplicates = request.Items
            .GroupBy(x => x.ItemId)
            .Any(x => x.Count() > 1);

        if (hasDuplicates)
        {
            throw new ValidationAppException("Товар не должен повторяться в одном заказе.");
        }
    }

    private static OrderStatus? ParseOptionalStatus(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return null;
        }

        var parsed = Enum.TryParse<OrderStatus>(
            status.Trim(),
            ignoreCase: true,
            out var orderStatus);

        if (!parsed)
        {
            throw new ValidationAppException("Некорректный статус заказа.");
        }

        return orderStatus;
    }

    private static OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            CustomerId = order.CustomerId,
            CustomerName = order.Customer?.Name ?? string.Empty,
            OrderDate = order.OrderDate,
            ShipmentDate = order.ShipmentDate,
            Status = order.Status,
            Items = order.Items
                .Select(x => new OrderItemResponse
                {
                    Id = x.Id,
                    ItemId = x.ItemId,
                    ItemCode = x.Item?.Code ?? string.Empty,
                    ItemName = x.Item?.Name ?? string.Empty,
                    ItemsCount = x.ItemsCount,
                    ItemPrice = x.ItemPrice
                })
                .ToList()
        };
    }
}
