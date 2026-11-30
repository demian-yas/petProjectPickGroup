using PickGroup.OrderService.Domain.Orders;

namespace PickGroup.OrderService.Application.OrderAg.Order.Commands.CreateOrder;

public record CreateOrderRequest(CreateOrderRequestData Order, IReadOnlyCollection<CreateOrderItemsRequest> Items);

public record CreateOrderRequestData(
    string OrderNumber,
    string? ExternalId,
    string CustomerName,
    string ManagerName,
    string ManagerPhoneNumber,
    string DeliveryAddress,
    CreateDeliveryScheduleRequest DeliverySchedule,
    string? Comment);

public record CreateDeliveryScheduleRequest(string StartTime, string EndTime);

public record CreateOrderItemsRequest(
    string? ExternalId,
    string StorageLocationCode,
    string ProductName,
    bool RequiresManufactureDate,
    string? Comment,
    decimal RequiredQuantity,
    Unit Unit);
