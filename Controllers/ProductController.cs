using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.API.DTOs;
using ProductManagement.API.Interfaces;

namespace ProductManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
        {
            var product = await _productService.CreateProductAsync(dto);

            return CreatedAtAction(
                nameof(GetProductsById),
                new { id = product.ProductId },
                product
            );
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var productlist = await _productService.FetchAllProductsAsync();

            return Ok(productlist);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductsById(int id)
        {
            var productbyid = await _productService.GetProductByIdAsync(id);

            if (productbyid == null)
            {
                return NotFound("Product does not exist");
            }

            return Ok(productbyid);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto dto)
        {
            var updatedproduct = await _productService.UpdateProductAsync(id, dto);

            if(updatedproduct == null)
            {
                return NotFound("Product does not exist");
            }

            return Ok(updatedproduct);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var isDeleted = await _productService.DeleteProductAsync(id);

            if (isDeleted == false)
            {
                return NotFound("Product does not exist");
            }

            return NoContent();
        }
    }
}
