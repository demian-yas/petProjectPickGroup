using CSharpFunctionalExtensions;
using PickGroup.OrderService.Domain.Common;
using PickGroup.OrderService.Domain.Orders;
using PickGroup.OrderService.Domain.Orders.OrdersIds;
using PickGroup.OrderService.Domain.Orders.OrderValueObjects;
using PickGroup.OrderService.UnitTests.Factories;

namespace PickGroup.OrderService.UnitTests.Domain.Orders;

public class OrderTests
{
    [Fact]
    public void Create_WhenOrderIdIsNull_ShouldReturnFailure()
    {
        // arrange
        var deliverySchedule = DeliverySchedule.Create(
            "2026-11-18 14:00:00",
            "2026-11-18 15:00:00").Value;

        List<OrderItem> items = new List<OrderItem>() { OrderItemFactory.CreateValid() };

        // act
        var result = OrderFactory.Create(orderId: null!, deliverySchedule: deliverySchedule, items: items);

        // assert
        Assert.True(result.IsFailure);
        Assert.Equal(Errors.General.ValueIsEmpty("orderId"), result.Error);
    }

    [Theory]
    [InlineData(null, "Ресторан", "Иван", "+79991234567", "Москва", "orderNumber")]
    [InlineData("ORD-001", null, "Иван", "+79991234567", "Москва", "customerName")]
    [InlineData("ORD-001", "Ресторан", null, "+79991234567", "Москва", "managerName")]
    [InlineData("ORD-001", "Ресторан", "Иван", null, "Москва", "managerPhoneNumber")]
    [InlineData("ORD-001", "Ресторан", "Иван", "+79991234567", null, "deliveryAddress")]

    [InlineData("", "Ресторан", "Иван", "+79991234567", "Москва", "orderNumber")]
    [InlineData("ORD-001", "", "Иван", "+79991234567", "Москва", "customerName")]
    [InlineData("ORD-001", "Ресторан", "", "+79991234567", "Москва", "managerName")]
    [InlineData("ORD-001", "Ресторан", "Иван", "", "Москва", "managerPhoneNumber")]
    [InlineData("ORD-001", "Ресторан", "Иван", "+79991234567", "", "deliveryAddress")]

    [InlineData(" ", "Ресторан", "Иван", "+79991234567", "Москва", "orderNumber")]
    [InlineData("ORD-001", " ", "Иван", "+79991234567", "Москва", "customerName")]
    [InlineData("ORD-001", "Ресторан", " ", "+79991234567", "Москва", "managerName")]
    [InlineData("ORD-001", "Ресторан", "Иван", " ", "Москва", "managerPhoneNumber")]
    [InlineData("ORD-001", "Ресторан", "Иван", "+79991234567", " ", "deliveryAddress")]
    public void Create_WhenParamIsNullOrWhiteSpace_ShouldReturnFailure(string? orderNumber, string? customerName,
        string? managerName,
        string? managerPhoneNumber, string? deliveryAddress, string paramName)
    {
        //arrange
        var deliverySchedule = DeliverySchedule.Create(
            "2026-11-18 14:00:00",
            "2026-11-18 15:00:00").Value;

        var orderId = OrderId.NewOrderId();

        List<OrderItem> items = new List<OrderItem>() { OrderItemFactory.CreateValid() };

        //act
        var result = OrderFactory.Create(
            orderId: orderId,
            orderNumber: orderNumber!,
            customerName: customerName!,
            managerName: managerName!,
            managerPhoneNumber: managerPhoneNumber!,
            deliveryAddress: deliveryAddress!,
            deliverySchedule: deliverySchedule,
            items: items);

        //assert
        Assert.True(result.IsFailure);
        Assert.Equal(Errors.General.ValueIsEmpty(paramName), result.Error);
    }

    [Fact]
    public void Create_WhenDeliveryScheduleIsNull_ShouldReturnFailure()
    {
        // arrange
        var orderId = OrderId.NewOrderId();

        List<OrderItem> items = new List<OrderItem>() { OrderItemFactory.CreateValid() };

        // act
        var result = OrderFactory.Create(
            orderId: orderId,
            deliverySchedule: null!,
            items: items);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(Errors.General.ValueIsEmpty("deliverySchedule"), result.Error);
    }

    [Fact]
    public void Create_WhenItemsIsNull_ShouldReturnFailure()
    {
        //arrange
        var orderId = OrderId.NewOrderId();

        var deliverySchedule = DeliverySchedule.Create(
            "2026-11-18 14:00:00",
            "2026-11-18 15:00:00").Value;

        //act
        var result = OrderFactory.Create(
            orderId: orderId,
            deliverySchedule: deliverySchedule,
            items: null!);

        //arrange
        Assert.True(result.IsFailure);
        Assert.Equal(Errors.General.ValueIsEmpty("items"), result.Error);
    }

    [Fact]
    public void Create_WhenItemsCountIsZero_ShouldReturnFailure()
    {
        //arrange

        var orderId = OrderId.NewOrderId();

        var deliverySchedule = DeliverySchedule.Create(
            "2026-11-18 14:00:00",
            "2026-11-18 15:00:00").Value;

        List<OrderItem> items = new List<OrderItem>();

        //act
        var result = OrderFactory.Create(
            orderId: orderId,
            deliverySchedule: deliverySchedule,
            items: items);

        //assert
        Assert.True(result.IsFailure);
        Assert.Equal(Errors.General.ValueIsEmpty("itemsToAdd"), result.Error);
    }

    [Fact]
    public void Create_WhenItemInItemsToAddIsNull_ShouldReturnFailure()
    {
        //arrange
        var orderId = OrderId.NewOrderId();

        var deliverySchedule = DeliverySchedule.Create(
            "2026-11-18 14:00:00",
            "2026-11-18 15:00:00").Value;

        List<OrderItem> items = new List<OrderItem>() { OrderItemFactory.CreateValid(), null! };

        //act
        var result = OrderFactory.Create(
            orderId: orderId,
            deliverySchedule: deliverySchedule,
            items: items);

        //assert
        Assert.True(result.IsFailure);
        Assert.Equal(Errors.General.ValueIsEmpty("items"), result.Error);
    }

    [Fact]
    public void Create_WhenItemAlreadyExists_ShouldReturnFailure()
    {
        //arrange
        var orderId = OrderId.NewOrderId();

        var orderItemId = OrderItemId.NewOrderItemId();

        var deliverySchedule = DeliverySchedule.Create(
            "2026-11-18 14:00:00",
            "2026-11-18 15:00:00").Value;

        List<OrderItem> items = new List<OrderItem>()
        {
            OrderItemFactory.Create(orderItemId: orderItemId).Value,
            OrderItemFactory.Create(orderItemId: orderItemId).Value
        };

        //act
        var result = OrderFactory.Create(
            orderId: orderId,
            deliverySchedule: deliverySchedule,
            items: items);

        //assert
        Assert.True(result.IsFailure);
        Assert.Equal(Errors.General.AlreadyExist(orderItemId.Value), result.Error);
    }

    [Fact]
    public void Create_WhenArgumentsAreValid_CreatesPendingOrder()
    {
        //arrange
        var orderId = OrderId.NewOrderId();

        var deliverySchedule = DeliverySchedule.Create(
            "2026-11-18 14:00:00",
            "2026-11-18 15:00:00").Value;

        List<OrderItem> items = new List<OrderItem>() { OrderItemFactory.CreateValid() };


        //act
        var result = OrderFactory.Create(
            orderId: orderId,
            deliverySchedule: deliverySchedule,
            items: items);

        //Assert
        Assert.True(result.IsSuccess);

        var order = result.Value;

        Assert.Equal(orderId, order.Id);
        Assert.Equal("ORD-001", order.OrderNumber);
        Assert.Equal("OZON", order.CustomerName);
        Assert.Equal("Иван", order.ManagerName);
        Assert.Equal("79888921582", order.ManagerPhoneNumber);
        Assert.Equal("ул. Пушкина, 12", order.DeliveryAddress);
        Assert.Equal(deliverySchedule, order.DeliverySchedule);

        Assert.Equal(items, order.Items);

        Assert.Null(order.ExternalId);
        Assert.Null(order.Comment);

        Assert.Equal(1, order.Version);
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Null(order.UpdatedAt);
    }

    [Fact]
    public void AddItem_WhenItemIsValid_OrderItemAdded()
    {
        // arrange
        var order = OrderFactory.CreateValid();
        var item = OrderItemFactory.CreateValid();

        //act
        var result = order.AddItem(item);

        //assert
        Assert.True(result.IsSuccess);
        Assert.Equal(2, order.Items.Count);
        Assert.Contains(item, order.Items);
        Assert.Equal(2, order.Version);
        Assert.NotNull(order.UpdatedAt);
    }

    //[Theory]
    //[InlineData(OrderStatus.Cancelled)]
    //[InlineData(OrderStatus.Fulfilled)]
    //[InlineData(OrderStatus.ReleasedForDispatch)]
    //public void AddItem_WhenStatusIsCancelledOrFulfilledOrReleasedForDispatch_ShouldReturnFailure(OrderStatus status)
    //{
    //    //arrange
    //    var order = OrderFactory.CreateValid();
    //    var item = OrderItemFactory.CreateValid();
    //}

    [Fact]
    public void AddItem_WhenItemIsNull_ShouldReturnFailure()
    {
        //arrange
        var order = OrderFactory.CreateValid();

        //act
        var result = order.AddItem(null!);

        //assert
        Assert.True(result.IsFailure);
        Assert.Equal(Errors.General.ValueIsEmpty("item"), result.Error);
        Assert.Null(order.UpdatedAt);
        Assert.Equal(1, order.Version);
        Assert.Single(order.Items);
    }

    [Fact]
    public void AddItem_WhenItemIsAlreadyExist_ShouldReturnFailure()
    {
        //arrange
        var orderItemId = OrderItemId.NewOrderItemId();

        var item = new List<OrderItem>() { OrderItemFactory.Create(orderItemId).Value };

        var deliverySchedule = DeliverySchedule.Create(
            "2026-11-18 14:00:00",
            "2026-11-18 15:00:00").Value;

        var orderId = OrderId.NewOrderId();

        var orderResult = OrderFactory.Create(orderId: orderId,
            deliverySchedule: deliverySchedule,
            items: item);
        var order = orderResult.Value;

        //act
        var result = order.AddItem(OrderItemFactory.Create(orderItemId).Value);

        //assert
        Assert.True(result.IsFailure);
        Assert.Equal(Errors.General.AlreadyExist(orderItemId.Value), result.Error);

        Assert.Single(order.Items);
        Assert.Equal(1, order.Version);
        Assert.Null(order.UpdatedAt);
    }

    [Fact]
    public void AddItems_WhenItemsIsValid_OrderItemsAdded()
    {
        //arrange
        var order = OrderFactory.CreateValid();
        var items = new List<OrderItem>() { OrderItemFactory.CreateValid(), OrderItemFactory.CreateValid() };

        //act
        var result = order.AddItems(items);

        //assert
        Assert.True(result.IsSuccess);
        Assert.Equal(3, order.Items.Count);
        Assert.Equal(2, order.Version);
        Assert.NotNull(order.UpdatedAt);
        Assert.All(items, item => Assert.Contains(item, order.Items));
    }

    [Fact]
    public void AddItems_WhenAnyItemAlreadyExists_ShouldNotChangeOrder()
    {
        //arrange
        var orderItemId = OrderItemId.NewOrderItemId();

        var item = new List<OrderItem>() { OrderItemFactory.Create(orderItemId).Value };

        var deliverySchedule = DeliverySchedule.Create(
            "2026-11-18 14:00:00",
            "2026-11-18 15:00:00").Value;

        var orderId = OrderId.NewOrderId();

        var orderResult = OrderFactory.Create(orderId: orderId,
            deliverySchedule: deliverySchedule,
            items: item);

        var order = orderResult.Value;

        //act
        var result = order.AddItems(new List<OrderItem>()
        {
            OrderItemFactory.CreateValid(),
            OrderItemFactory.CreateValid(),
            OrderItemFactory.Create(orderItemId).Value
        });

        //assert
        Assert.True(result.IsFailure);
        Assert.Equal(Errors.General.AlreadyExist(orderItemId.Value), result.Error);
        Assert.Single(order.Items);
        Assert.Equal(1, order.Version);
        Assert.Null(order.UpdatedAt);
    }
}