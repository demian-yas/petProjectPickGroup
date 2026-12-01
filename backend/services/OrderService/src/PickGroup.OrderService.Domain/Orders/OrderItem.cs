using CSharpFunctionalExtensions;
using PickGroup.OrderService.Domain.Common;
using PickGroup.OrderService.Domain.Orders.OrdersIds;

namespace PickGroup.OrderService.Domain.Orders;

public class OrderItem : Common.Entity<OrderItemId>
{
    // ef core
    private OrderItem(OrderItemId id) : base(id) { }

    private OrderItem(
        OrderItemId orderItemId,
        string productCode,
        string storageLocationCode,
        string productName,
        bool requiresManufactureDate,
        string? comment,
        decimal requiredQuantity,
        Unit unit) : base(orderItemId)
    {
        ProductCode = productCode;
        StorageLocationCode = storageLocationCode;
        ProductName = productName;
        RequiresManufactureDate = requiresManufactureDate;
        Comment = comment;
        RequiredQuantity = requiredQuantity;
        Unit = unit;
    }

    // Код продукта
    public string ProductCode { get; private set; } = null!;
    
    // Место хранения товара
    public string StorageLocationCode { get; private set; } = null!;
    
    // Наименование товара
    public string ProductName { get; private set; } = null!;
    
    // Наличие сроков товара
    public bool RequiresManufactureDate { get; private set; }
    
    // Комментарий к товару
    public string? Comment { get; private set; }
    
    // Количество товара, который захотел клиент
    public decimal RequiredQuantity { get; private set; }

    // базовая единица
    public Unit Unit { get; private set; }

    public static Result<OrderItem, Error> Create(
        OrderItemId orderItemId,
        string productCode,
        string storageLocationCode,
        string productName,
        bool requiresManufactureDate,
        string? comment,
        decimal requiredQuantity,
        Unit unit)
    {
        if (orderItemId is null)
            return Errors.General.ValueIsEmpty(nameof(orderItemId));
        
        if (string.IsNullOrWhiteSpace(productCode))
            return Errors.General.ValueIsEmpty(nameof(productCode));
        
        if (string.IsNullOrWhiteSpace(storageLocationCode))
            return Errors.General.ValueIsEmpty(nameof(storageLocationCode));
        
        if (string.IsNullOrWhiteSpace(productName))
            return Errors.General.ValueIsEmpty(nameof(productName));

        if (!ValidateQuantity(requiredQuantity, unit))
            return Errors.General.ValueIsInvalid(nameof(requiredQuantity));
        
        var orderItem = new OrderItem(
            orderItemId,
            productCode,
            storageLocationCode,
            productName,
            requiresManufactureDate,
            comment,
            requiredQuantity,
            unit);
        

        return orderItem;
    }

    internal UnitResult<Error> IncreaseQuantity(decimal newQuantity)
    {
        var unit = Unit;
        
        if (newQuantity < RequiredQuantity)
            return Errors.General.ValueIsInvalid(nameof(newQuantity));
        
        if (!ValidateQuantity(newQuantity, unit))
            return Errors.General.ValueIsInvalid(nameof(newQuantity));

        RequiredQuantity = newQuantity;
        
        return Result.Success<Error>();
    }

    private static bool ValidateQuantity(decimal quantity, Unit unit)
    {
        if (quantity <= 0)
            return false;

        if (quantity % 1 != 0 && unit != Unit.Kilograms)
            return false;
        
        return true;
    }
}