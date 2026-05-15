using Ecommerce.Application.DTOs.Products;
using Ecommerce.Application.Interfaces.Repositories;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.UseCases.Product
{
    public class CreateProductUseCase
    {
        private readonly IProductRepository _repository;

        public CreateProductUseCase(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> ExecuteAsync(CreateProductRequest request)
        {
            var product = new ProductEntity(
                request.Name,
                request.Description,
                request.Price,
                request.Stock
            );

            await _repository.AddAsync(product);

            return product.Id;
        }
    }
}
