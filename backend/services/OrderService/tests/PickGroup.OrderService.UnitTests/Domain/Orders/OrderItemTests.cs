using PickGroup.OrderService.Domain.Common;
using PickGroup.OrderService.Domain.Orders;
using PickGroup.OrderService.Domain.Orders.OrdersIds;
using PickGroup.OrderService.UnitTests.Factories;

namespace PickGroup.OrderService.UnitTests.Domain.Orders;

public class OrderItemTests
{
    [Fact]
    public void Create_WhenOrderItemIdIsNull_ShouldReturnFailure()
    {
        var resultOrderItem = OrderItemFactory.Create(null!);
        
        //assert
        Assert.True(resultOrderItem.IsFailure);
        Assert.Equal(Errors.General.ValueIsEmpty("orderItemId"), resultOrderItem.Error);
    }

    [Theory]
    [InlineData(null, "Сахар 1 кг", "productCode")]
    [InlineData("B-02-01", null, "productName")]
    [InlineData("", "Сахар 1 кг", "productCode")]
    [InlineData("B-02-01", "", "productName")]
    [InlineData(" ", "Сахар 1 кг", "productCode")]
    [InlineData("B-02-01", " ", "productName")]
    public void Create_WhenParamIsNullOrWhiteSpace_ShouldReturnFailure(string? productCode, string? productName, string paramName)
    {
        //arrange
        var orderItemId = OrderItemId.NewOrderItemId();
        
        //act
        var resultOrderItem = OrderItemFactory.Create(orderItemId, productCode: productCode!, productName: productName!);
        
        //assert
        Assert.True(resultOrderItem.IsFailure);
        Assert.Equal(Errors.General.ValueIsEmpty(paramName), resultOrderItem.Error);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_WhenRequiredQuantityIsZeroOrNegative_ShouldReturnFailure(int requiredQuantity)
    {
        //arrange
        var orderItemId = OrderItemId.NewOrderItemId();
        
        //act
        var resultOrderItem = OrderItemFactory.Create(orderItemId, requiredQuantity: requiredQuantity);
        
        //assert
        Assert.True(resultOrderItem.IsFailure);
        Assert.Equal(Errors.General.ValueIsNegativeOrZero(requiredQuantity), resultOrderItem.Error);
    }

    [Theory]
    [InlineData(Unit.Packs)]
    [InlineData(Unit.Pieces)]
    [InlineData(Unit.Boxes)]
    public void Create_WhenRequiredQuantityIsFractionalAndUnitIsNotKilograms_ShouldReturnFailure(Unit unit)
    {
        //arrange
        var orderItemId = OrderItemId.NewOrderItemId();
        var requredQuantity = 1.5m;
        
        //act
        var resultOrderItem = OrderItemFactory.Create(orderItemId, requiredQuantity: 1.5m, unit: unit);
        
        //assert
        Assert.True(resultOrderItem.IsFailure);
        Assert.Equal(Errors.OrderItem.FractionalQuantityNotAllowed(requredQuantity, unit), resultOrderItem.Error);
    }

    [Fact]
    public void Create_WhenRequiredQuantityIsFractionalAndUnitIsKilograms_ShouldReturnSuccess()
    {
        //arrange
        var orderItemId = OrderItemId.NewOrderItemId();
        
        //act
        var resultOrderItem = OrderItemFactory.Create(orderItemId, requiredQuantity: 1.5m, unit: Unit.Kilograms);
        
        //assert
        Assert.True(resultOrderItem.IsSuccess);
        
        var orderItem = resultOrderItem.Value;
        
        Assert.Equal(1.5m, orderItem.RequiredQuantity);
        Assert.Equal(Unit.Kilograms, orderItem.Unit);
    }
    
    [Fact]
    public void Create_WhenArgumentsAreValid_CreateOrderItem()
    {
        //arrange
        var orderItemId = OrderItemId.NewOrderItemId();
        
        //act
        var resultOrderItem = OrderItemFactory.Create(orderItemId);
        
        
        //assert
        Assert.True(resultOrderItem.IsSuccess);
        
        var orderItem = resultOrderItem.Value;
        
        Assert.Equal(orderItemId, orderItem.Id);
        Assert.Equal("MILK-001", orderItem.ProductCode);
        Assert.Equal("Молоко 3.2 %", orderItem.ProductName);
        Assert.True(orderItem.RequiresManufactureDate);
        Assert.Null(orderItem.Comment);
        Assert.Equal(10, orderItem.RequiredQuantity);
        Assert.Equal(Unit.Packs, orderItem.Unit);
    }
    
    [Fact]
    public void IncreaseQuantity_WhenNewQuantityLessThanRequiredQuantity_ShouldReturnFailure()
    {
        //arrange
        var orderItem = OrderItemFactory.CreateValid();
        decimal newQuantity = 5;
        
        //act
        var updateOrderItem = orderItem.IncreaseQuantity(newQuantity);
        
        //assert
        Assert.True(updateOrderItem.IsFailure);
        Assert.Equal(Errors.OrderItem.QuantityCannotBeDecreased(orderItem.RequiredQuantity, newQuantity), updateOrderItem.Error);
        Assert.Equal(10, orderItem.RequiredQuantity);
    }

    [Theory]
    [InlineData(Unit.Packs)]
    [InlineData(Unit.Pieces)]
    [InlineData(Unit.Boxes)]
    public void IncreaseQuantity_WhenNewQuantityIsFractionalAndUnitIsNotKilograms_ShouldReturnFailure(Unit unit)
    {
        //arrange
        var orderItemId = OrderItemId.NewOrderItemId();
        var resultOrderItem = OrderItemFactory.Create(orderItemId, unit: unit);
        var orderItem = resultOrderItem.Value;
        decimal newQuantity = 12.5m;
        
        //act
        var updateOrderItem = orderItem.IncreaseQuantity(12.5m);
        
        //assert
        Assert.True(updateOrderItem.IsFailure);
        Assert.Equal(Errors.OrderItem.FractionalQuantityNotAllowed(newQuantity, unit), updateOrderItem.Error);
        Assert.Equal(10, orderItem.RequiredQuantity);
    }

    [Theory]
    [InlineData(10, Unit.Kilograms)]
    [InlineData(20.5, Unit.Kilograms)]
    [InlineData(20, Unit.Packs)]
    [InlineData(10, Unit.Packs)]
    public void IncreaseQuantity_WhenArgumentsAreValid_ShouldReturnSuccess(decimal newQuantity, Unit unit)
    {
        //arrange
        var orderItemId = OrderItemId.NewOrderItemId();
        var resultOrderItem = OrderItemFactory.Create(orderItemId, unit: unit);
        
        Assert.True(resultOrderItem.IsSuccess);
        
        var orderItem = resultOrderItem.Value;
        
        //act
        var updateOrderItem = orderItem.IncreaseQuantity(newQuantity);
        
        //assert
        Assert.True(updateOrderItem.IsSuccess);
        Assert.Equal(newQuantity, orderItem.RequiredQuantity);
    }
}