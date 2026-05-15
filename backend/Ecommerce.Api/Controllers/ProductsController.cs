using Ecommerce.Application.DTOs.Products;
using Ecommerce.Application.UseCases.Product;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly CreateProductUseCase _createUseCase;
        private readonly ListProductsUseCase _listUseCase;
        private readonly Ecommerce.Application.Interfaces.Services.ICacheService _cacheService;

        public ProductsController(
            CreateProductUseCase createUseCase,
            ListProductsUseCase listUseCase,
            Ecommerce.Application.Interfaces.Services.ICacheService cacheService)
        {
            _createUseCase = createUseCase;
            _listUseCase = listUseCase;
            _cacheService = cacheService;
        }

        [HttpPost("test-cache")]
        public async Task<IActionResult> SetTestCache([FromQuery] string key, [FromQuery] string value)
        {
            await _cacheService.SetAsync(key, value, TimeSpan.FromMinutes(5));
            return Ok(new { Message = $"Valor '{value}' salvo no cache com a chave '{key}' por 5 minutos." });
        }

        [HttpGet("test-cache")]
        public async Task<IActionResult> GetTestCache([FromQuery] string key)
        {
            var value = await _cacheService.GetAsync<string>(key);
            if (value == null) return NotFound(new { Message = "Chave não encontrada no cache." });
            return Ok(new { Key = key, Value = value });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductRequest request)
        {
            var id = await _createUseCase.ExecuteAsync(request);
            return Ok(id);
        }

        [HttpGet]
        public async Task<IActionResult> Get(int page = 1, int pageSize = 10)
        {
            var products = await _listUseCase.ExecuteAsync(page, pageSize);
            return Ok(products);
        }
    }
}
