using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductsController> _logger;
        
        public ProductsController(IProductService productService, ILogger<ProductsController> logger)
        {
            _productService = productService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Getting all products");
            var products = await _productService.GetAllAsync();
            return Ok(products);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            _logger.LogInformation("Getting product with ID: {ProductId}", id);
            
            if (id <= 0)
            {
                _logger.LogWarning("Invalid product ID provided: {ProductId}", id);
                return BadRequest("Product ID must be greater than 0");
            }

            var product = await _productService.GetAsync(id);
            
            if (product == null)
            {
                _logger.LogWarning("Product not found with ID: {ProductId}", id);
                return NotFound($"Product with ID {id} not found");
            }

            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
        {
            _logger.LogInformation("Creating new product");
            
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for product creation");
                return BadRequest(ModelState);
            }

           await _productService.AddAsync(dto);
            _logger.LogInformation("Product created successfully");
            
            return CreatedAtAction(nameof(Get), new { }, dto);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
        {
            _logger.LogInformation("Updating product with ID: {ProductId}", id);
            
            if (id <= 0)
            {
                _logger.LogWarning("Invalid product ID provided for update: {ProductId}", id);
                return BadRequest("Product ID must be greater than 0");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for product update");
                return BadRequest(ModelState);
            }

            await _productService.UpdateAsync(dto);
            _logger.LogInformation("Product updated successfully with ID: {ProductId}", id);
            
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation("Deleting product with ID: {ProductId}", id);
            
            if (id <= 0)
            {
                _logger.LogWarning("Invalid product ID provided for deletion: {ProductId}", id);
                return BadRequest("Product ID must be greater than 0");
            }

            await _productService.DeleteAsync(id);
            _logger.LogInformation("Product deleted successfully with ID: {ProductId}", id);
            
            return NoContent();
        }
    }
}
