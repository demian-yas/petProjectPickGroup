using CSharpFunctionalExtensions;
using PickGroup.OrderService.Domain.Common;
using PickGroup.OrderService.Domain.Orders;
using PickGroup.OrderService.Domain.Orders.OrdersIds;

namespace PickGroup.OrderService.UnitTests.Factories;

public static class OrderItemFactory
{
    // когда все данные валидные
    public static OrderItem CreateValid()
    {
        var orderItemId = OrderItemId.NewOrderItemId();

       var orderItem = OrderItemFactory.Create(orderItemId);

        return orderItem.Value;
    }

    public static Result<OrderItem, Error> Create(
        OrderItemId orderItemId,
        string productCode = "MILK-001",
        string productName = "Молоко 3.2 %",
        bool requiresManufactureDate = true,
        string? comment = null,
        decimal requiredQuantity = 10,
        Unit unit = Unit.Packs)
    {

        var orderItem = OrderItem.Create(
            orderItemId,
            productCode,
            productName,
            requiresManufactureDate,
            comment,
            requiredQuantity,
            unit);
        
        return orderItem;
    }
}