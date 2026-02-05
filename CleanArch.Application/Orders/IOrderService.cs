using CleanArch.Application.Orders.DTOs;

namespace CleanArch.Application
{
    public interface IOrderService
    {
        void AddOrder(AddOrderDto command);
        void FinallyOrder(FinallyOrderDto command);
        OrderDto GetOrderById(Guid id);
        List<OrderDto> GetOrders();

    }
}
