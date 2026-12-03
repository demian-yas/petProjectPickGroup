using CSharpFunctionalExtensions;
using PickGroup.OrderService.Domain.Common;
using PickGroup.OrderService.Domain.Orders;
using PickGroup.OrderService.Domain.Orders.OrdersIds;
using PickGroup.OrderService.Domain.Orders.OrderValueObjects;

namespace PickGroup.OrderService.Domain.Orders;

public class Order : Common.Entity<OrderId>
{
    private readonly List<OrderItem> _items = [];

    // ef core
    private Order(OrderId id) : base(id) { }

    private Order(
        OrderId orderId, 
        string orderNumber,
        string? externalId,
        string customerName,
        string managerName,
        string managerPhoneNumber,
        string deliveryAddress,
        DeliverySchedule deliverySchedule,
        string? comment) : base(orderId)
    {
        OrderNumber = orderNumber;
        ExternalId = externalId;
        CustomerName = customerName;
        ManagerName = managerName;
        ManagerPhoneNumber = managerPhoneNumber;
        DeliveryAddress = deliveryAddress;
        DeliverySchedule = deliverySchedule;
        Comment = comment;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = null;
    }
    
    // Номер, который видят сотрудники
    public string OrderNumber { get; private set; } = null!;

    // ID заказа во внешней системе, например 1С
    public string? ExternalId { get; private set; }
    
    // Компания/ИП, которая заказала
    public string CustomerName { get; private set; } = null!;

    // Имя человека, который принял заказ
    public string ManagerName { get; private set; } = null!;
    
    // Номер телефона менеджера
    // VO ?
    public string ManagerPhoneNumber { get; private set; } = null!;
    
    // Позиции заказа
    public IReadOnlyCollection<OrderItem> Items => _items;

    // Текущее состояние заказа
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    
    // Версия состава заказа
    public int Version { get; private set; } = 1;
    
    // Адрес доставки
    public string DeliveryAddress { get; private set; } = null!;
    
    // Указанное время для доставки
    public DeliverySchedule DeliverySchedule { get; private set; } = null!;
    
    // Комментарий от склада/заказчика
    public string? Comment { get; private set; }
    
    // Время создания
    public DateTime CreatedAt { get; private set; }
    
    // Время последнего изменения
    public DateTime? UpdatedAt { get; private set; }

    public static Result<Order, Error> Create(
        OrderId orderId, 
        string orderNumber,
        string? externalId,
        string customerName,
        string managerName,
        string managerPhoneNumber,
        string deliveryAddress,
        DeliverySchedule deliverySchedule,
        string? comment,
        IEnumerable<OrderItem> items)
    {
        if (orderId is null)
            return Errors.General.ValueIsEmpty(nameof(orderId));
        
        if (string.IsNullOrWhiteSpace(orderNumber))
            return Errors.General.ValueIsEmpty(nameof(orderNumber));
        
        if (string.IsNullOrWhiteSpace(customerName))
            return Errors.General.ValueIsEmpty(nameof(customerName));
        
        if (string.IsNullOrWhiteSpace(managerName))
            return Errors.General.ValueIsEmpty(nameof(managerName));
        
        if (string.IsNullOrWhiteSpace(managerPhoneNumber))
            return Errors.General.ValueIsEmpty(nameof(managerPhoneNumber));
        
        if (string.IsNullOrWhiteSpace(deliveryAddress))
            return Errors.General.ValueIsEmpty(nameof(deliveryAddress));
        
        if (deliverySchedule is null)
            return Errors.General.ValueIsEmpty(nameof(deliverySchedule));
        
        var order = new Order(
            orderId, 
            orderNumber, 
            externalId, 
            customerName,
            managerName, 
            managerPhoneNumber, 
            deliveryAddress, 
            deliverySchedule,
            comment);

        var addItemsResult = order.AddItemsInternal(items);
        
        if (addItemsResult.IsFailure)
            return addItemsResult.Error;
        
        return order;
    }

    public UnitResult<Error> AddItem(OrderItem item)
    {
        if (!Modify())
            return Errors.Order.CanNotModify(Status);
        
        if (item is null)
            return Errors.General.ValueIsEmpty(nameof(item));
        
        if (_items.Any(i => i.Id == item.Id))
            return Errors.General.AlreadyExist(item.Id.Value);
        
        _items.Add(item);
        
        Version++;
        UpdatedAt = DateTime.UtcNow;
        
        return Result.Success<Error>();
    }

    public UnitResult<Error> AddItems(IEnumerable<OrderItem> items)
    {
        if (!Modify())
            return Errors.Order.CanNotModify(Status);
        
        var addItemResult = AddItemsInternal(items);
        
        if (addItemResult.IsFailure)
            return addItemResult.Error;
        
        Version++;
        UpdatedAt = DateTime.UtcNow;
        
        return Result.Success<Error>();
    }

    public UnitResult<Error> IncreaseItemQuantity(OrderItemId orderItemId, decimal newQuantity)
    {
        if (orderItemId is null)
            return Errors.General.ValueIsEmpty(nameof(orderItemId));
        
        if (!Modify())
            return Errors.Order.CanNotModify(Status);
        
        var item = _items.FirstOrDefault(i => i.Id == orderItemId);
        
        if (item is null)
            return Errors.General.NotFound(orderItemId.Value);
        
        var oldQuantity = item.RequiredQuantity;
        
        var itemIncreaseResult = item.IncreaseQuantity(newQuantity);
        
        if (itemIncreaseResult.IsFailure)
            return itemIncreaseResult.Error;

        if (oldQuantity < item.RequiredQuantity)
        {
            Version++;
            UpdatedAt = DateTime.UtcNow;
        }
        
        return Result.Success<Error>();
    }
    
    private UnitResult<Error> AddItemsInternal(IEnumerable<OrderItem> items)
    {
        if (items is null)
            return Errors.General.ValueIsEmpty(nameof(items));
        
        var itemsToAdd = items.ToList();
        
        if (itemsToAdd.Count == 0)
            return Errors.General.ValueIsEmpty(nameof(itemsToAdd));
        
        var existingItemsIds = _items.Select(i => i.Id).ToHashSet();

        foreach (var item in itemsToAdd)
        {
            if (item is null)
                return Errors.General.ValueIsEmpty(nameof(items));
            
            if (!existingItemsIds.Add(item.Id))
                return Errors.General.AlreadyExist(item.Id.Value);
        }
        
        _items.AddRange(itemsToAdd);
        
        return Result.Success<Error>();
    }

    private bool Modify()
    {
        return Status is OrderStatus.Pending 
            or OrderStatus.ReadyForPicking 
            or OrderStatus.InProgress;
    }
}