using CleanArch.Domain;
using CleanArch.Domain.Orders.Repository;
using CleanArch.Domain.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArch.Infrastructure.Persistent.Memory.Orders
{
    public class OrderRepository : IOrderRepository
    {
        private Context _context;
        private Order _order;

        public OrderRepository(Context context)
        {
            _context = context;
        }

        public void Add(Order order)
        {
            _context.Orders.Add(order);
        }

        public List<Order> GetAll()
        {
            return _context.Orders;
        }

        public Order GetById(Guid id)
        {
            return _context.Orders.FirstOrDefault(f=>f.Id == id);
        }

        public void SaveChanges()
        {
            throw new NotImplementedException();
        }

        public void Update(Order order)
        {
            var oldOrder = GetById(order.Id);
            _context.Orders.Remove(oldOrder);
            Add(order);
        }
    }
}
