using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using weblego_backend_aspdotnet.Models.DTOs;
using weblego_backend_aspdotnet.Services.Interfaces;

namespace weblego_backend_aspdotnet.Controllers
{
    [ApiController]
    [Route("api/admin/products")]
    [Authorize]
    public class AdminProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public AdminProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("themes")]
        public async Task<IActionResult> GetThemes()
        {
            var themes = await _productService.GetProductThemesAsync();
            return Ok(themes);
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _productService.GetAdminProductsAsync();
            return Ok(products);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _productService.GetAdminProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] AdminProductUpsertRequestDto request)
        {
            var created = await _productService.CreateAdminProductAsync(request);
            return CreatedAtAction(nameof(GetProduct), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] AdminProductUpsertRequestDto request)
        {
            var updated = await _productService.UpdateAdminProductAsync(id, request);
            if (updated == null)
            {
                return NotFound();
            }
            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var deleted = await _productService.DeleteAdminProductAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpPost("{id:int}/images")]
        [RequestSizeLimit(100 * 1024 * 1024)]
        public async Task<IActionResult> UploadImages(int id, [FromForm] IFormFileCollection files, [FromForm] int? startingOrder)
        {
            if (files == null || files.Count == 0)
            {
                return BadRequest(new { Message = "Chưa chọn file để upload" });
            }

            var uploaded = await _productService.UploadProductImagesAsync(id, files, startingOrder);
            return Ok(uploaded);
        }
    }
}
