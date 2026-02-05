using CleanArch.Application.Orders.DTOs;
using CleanArch.Domain;
using CleanArch.Domain.Orders.Repository;

namespace CleanArch.Application
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public void AddOrder(AddOrderDto command)
        {
            var order = new Order(command.ProductId, command.Count, command.Price);
            _orderRepository.Add(order);
            _orderRepository.SaveChanges();
        }

        public void FinallyOrder(FinallyOrderDto command)
        {
            var order = _orderRepository.GetById(command.OrderId);
            order.Finally();
            _orderRepository.Update(order);
            _orderRepository.SaveChanges();
        }

        public OrderDto GetOrderById(Guid id)
        {
            var order = _orderRepository.GetById(id);
            return new OrderDto()
            {
                Count = order.Count,
                Price = order.Price,
                Id = order.Id,
                ProductId = order.ProductId
            };
        }

        public List<OrderDto> GetOrders()
        {
            return _orderRepository.GetAll().Select(order=>new OrderDto()
            {
                Count = order.Count,
                Price = order.Price,
                Id = order.Id,
                ProductId = order.ProductId
            }).ToList(); 
        }


    }
}
