namespace PickGroup.OrderService.Domain.Orders;

public enum OrderStatus
{
    Pending, // Заказ ожидает подготовки к сборке
    ReadyForPicking, // Заказ готов к передаче в складской процесс
    InProgress, // Заказ обрабатывается на складе
    ReleasedForDispatch, // Актуальная версия заказа разрешена к отгрузке
    Fulfilled, // Заказ отгружен
    Cancelled // Заказ отменен
}