using CleanArch.Domain.Products;
using CleanArch.Domain.Products.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArch.Infrastructure.Persistent.Memory.Products
{
    public class ProductRepository : IProductRepository
    {
        private Context _context;
        private Product _product;

        public ProductRepository(Context context, Product product)
        {
            _context = context;
            _product = new List<Product>();
        }

        public void Add(Product product)
        {
            _context.Products.Add(product);
        }

        public List<Product> GetAll()
        {
            return _context.Products;
        }

        public Product GetById(Guid id)
        {
            return _context.Products.FirstOrDefault(i=> i.Id == id)
        }

        public void Remove(Product product)
        {
            _context.Products.Remove(product);
        }

        public void Save()
        {
            _context.Products.s;
        }

        public void Update(Product product)
        {
            var oldProduct = GetById(product.Id);
            _context.Products.Remove(oldProduct);
            Add(product);
        }
    }
}
