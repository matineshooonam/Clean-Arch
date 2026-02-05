using CleanArch.Domain;
using CleanArch.Domain.Products;

namespace CleanArch.Infrastructure.Persistent.Memory
{
    public class Context
    {
        public List<Product> Products { get; set; }
        public List<Order> Orders { get; set; }
    }
}
