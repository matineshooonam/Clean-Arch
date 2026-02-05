using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArch.Domain.Orders.Repository
{
    public interface IOrderRepository 
    {
        void Add(Order order);
        void Update(Order order);
        void SaveChanges();

        Order GetById(Guid id);
        List<Order> GetAll();
    }
}
