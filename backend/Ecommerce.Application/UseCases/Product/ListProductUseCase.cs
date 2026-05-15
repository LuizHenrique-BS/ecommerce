using Ecommerce.Domain.Entities;
using Ecommerce.Application.Interfaces.Repositories;
using Ecommerce.Application.Interfaces.Services;

namespace Ecommerce.Application.UseCases.Product
{
    public class ListProductsUseCase
    {
        private readonly IProductRepository _repository;
        private readonly ICacheService _cache;

        public ListProductsUseCase(IProductRepository repository, ICacheService cache)
        {
            _repository = repository;
            _cache = cache;
        }

        public async Task<IEnumerable<ProductEntity>> ExecuteAsync(int page, int pageSize)
        {
            var cacheKey = $"products:page={page}:size={pageSize}";

            var cached = await _cache.GetAsync<IEnumerable<ProductEntity>>(cacheKey);
            if (cached != null)
                return cached;

            var products = await _repository.GetAllAsync(page, pageSize);

            await _cache.SetAsync(cacheKey, products, TimeSpan.FromSeconds(60));

            return products;
        }
    }
}
