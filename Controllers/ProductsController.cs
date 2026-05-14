using EFCore.Dtos;
using EFCore.Repositories.Interfaces;
using EFCore.Services;
using Microsoft.AspNetCore.Mvc;

namespace EFCore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly InvoiceService _invoiceService;

        public ProductsController(IProductRepository productRepository, InvoiceService invoiceService)
        {
            _productRepository = productRepository;
            _invoiceService = invoiceService;
        }

        [HttpGet]
        public async Task<ActionResult<PaginatedResult<ProductDto>>> GetProducts([FromQuery] ProductFilter filter)
        {
            var result = await _productRepository.GetProductsAsync(filter);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpPost]
        public async Task<ActionResult> CreateProduct([FromBody] ProductCreateDto dto)
        {
            await _productRepository.CreateAsync(dto);
            return CreatedAtAction(nameof(GetProduct), new { id = 0 }, dto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateProduct(int id, [FromBody] ProductCreateDto dto)
        {
            await _productRepository.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            await _productRepository.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("invoice")]
        public async Task<ActionResult<InvoiceDto>> CalculateInvoice([FromBody] InvoiceRequest request)
        {
            var invoice = await _invoiceService.CalculateInvoiceAsync(request);
            return Ok(invoice);
        }
    }
}