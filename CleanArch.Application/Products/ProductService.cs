using CleanArch.Application.Products.DTOs;
using CleanArch.Domain.Products;
using CleanArch.Domain.Products.Repository;

namespace CleanArch.Application.Products
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public void AddProduct(AddProductDto command)
        {
            _productRepository.Add(new Product(command.Title, command.Price));
            _productRepository.Save();
        }

        public void EditProduct(EditProductDto command)
        {
            var product = _productRepository.GetById(command.Id);
            product.Edit(command.Title, command.Price);
            _productRepository.Update(product);
            _productRepository.Save();
        }

        public ProductDto GetProductById(Guid productId)
        {
            var product = _productRepository.GetById(productId);
            return new ProductDto
            {
                Title = product.Title,
                Price = product.Price,
                Id = productId
            };
        }

        public List<ProductDto> GetProductList()
        {
            return _productRepository.GetAll().Select(x => new ProductDto()
            {
                Price = x.Price,
                Id = x.Id,
                Title = x.Title
            }).ToList();
        }

    }
}