using Framework.DTOs;

namespace SalinasWPF.Stores;

public class OrderItemStore
{
    private List<OrderItemDto> _orderItems = new();

    public event Action? OrderItemsChanged;

    public IEnumerable<OrderItemDto> OrderItems => _orderItems;

    public void SetOrderItems(List<OrderItemDto> orderItems)
    {
        _orderItems = orderItems;
        OrderItemsChanged?.Invoke();
    }

    public void AddOrderItem(OrderItemDto orderItem)
    {
        _orderItems.Add(orderItem);
        OrderItemsChanged?.Invoke();
    }

    public void UpdateOrderItem(OrderItemDto orderItem)
    {
        var index = _orderItems.FindIndex(o => o.Id == orderItem.Id);
        if (index >= 0)
        {
            _orderItems[index] = orderItem;
            OrderItemsChanged?.Invoke();
        }
    }

    public void RemoveOrderItem(int id)
    {
        var orderItem = _orderItems.FirstOrDefault(o => o.Id == id);
        if (orderItem != null)
        {
            _orderItems.Remove(orderItem);
            OrderItemsChanged?.Invoke();
        }
    }
}
