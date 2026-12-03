using CSharpFunctionalExtensions;
using PickGroup.OrderService.Domain.Common;
using PickGroup.OrderService.Domain.Orders;
using PickGroup.OrderService.Domain.Orders.OrdersIds;
using PickGroup.OrderService.Domain.Orders.OrderValueObjects;

namespace PickGroup.OrderService.UnitTests.Factories;

public static class OrderFactory
{
    public static Order CreateValid()
    {
        var deliverySchedule = DeliverySchedule.Create(
            "2026-11-18 23:00:00",
            "2026-11-19 01:00:00").Value;

        var orderId = OrderId.NewOrderId();

        List<OrderItem> items = new List<OrderItem>() { OrderItemFactory.CreateValid() };

        var order = OrderFactory.Create(orderId, deliverySchedule: deliverySchedule, items: items);


        return order.Value;
    }

    public static Result<Order, Error> Create(
        OrderId orderId,
        DeliverySchedule deliverySchedule,
        IEnumerable<OrderItem> items,
        string orderNumber = "ORD-001",
        string? externalId = null,
        string customerName = "OZON",
        string managerName = "Иван",
        string managerPhoneNumber = "79888921582",
        string deliveryAddress = "ул. Пушкина, 12",
        string? comment = null)
    {
        var orderResult = Order.Create(
            orderId,
            orderNumber,
            externalId,
            customerName,
            managerName,
            managerPhoneNumber,
            deliveryAddress,
            deliverySchedule,
            comment,
            items);
        
        return orderResult;
    }
}