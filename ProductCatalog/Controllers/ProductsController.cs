using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductCatalog.Data;
using ProductCatalog.DTOs;

namespace ProductCatalog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ILogger<ProductsController> _logger;
        private readonly AppDbContext _context;

        public ProductsController(ILogger<ProductsController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        //Get all products
        [HttpGet(Name = "GetProducts")]
         public async Task<IActionResult> GetProducts()
        {
            _logger.LogInformation("GetProducts called");

            try
            {
                var products = await _context.Products
                    .AsNoTracking()
                    .OrderByDescending(p => p.AverageCustomerRating)
                    .Select(p => new ProductSummaryDto
                    {
                        ProductId = p.ProductId,
                        ProductName = p.ProductName,
                        PricePerItem = p.PricePerItem,
                        AverageCustomerRating = p.AverageCustomerRating
                    })
                    .ToListAsync();

                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetProducts: unhandled error");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An unexpected error occurred. Please try again later." });
            }
        }
        //Get products by id
        [HttpGet("{id:int}", Name = "GetProduct")]
        public async Task<ActionResult> GetProduct(int id)
        {
            _logger.LogInformation("GetProduct called with id={ProductId}", id);

            try
            {
                // Project directly to DTO to avoid over-fetching attributes
                var dto = await _context.Products
                    .AsNoTracking()
                    .Where(p => p.ProductId == id)
                    .Select(p => new ProductDto
                    {
                        ProductId = p.ProductId,
                        ProductName = p.ProductName,
                        PricePerItem = p.PricePerItem,
                        AverageCustomerRating = p.AverageCustomerRating
                    })
                    .FirstOrDefaultAsync();

                if (dto is null)
                {
                    _logger.LogWarning("GetProduct: product id={ProductId} not found", id);
                    return NotFound(new { message = $"Product with id {id} was not found." });
                }

                return Ok(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetProduct: unhandled error for id={ProductId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An unexpected error occurred. Please try again later." });
            }

        }
        //Get Product attributes by id
        [HttpGet("{id:int}/attributes", Name = "GetProductAttributes")]
        public async Task<IActionResult> GetProductAttributes(int id)
        {
            _logger.LogInformation("GetProductAttributes called for id={ProductId}", id);

            try
            {
                // Verify the product exists first so we can distinguish
                // "product not found" (404) from "product has no attributes" (200 + [])
                bool productExists = await _context.Products
                    .AsNoTracking()
                    .AnyAsync(p => p.ProductId == id);

                if (!productExists)
                {
                    _logger.LogWarning("GetProductAttributes: product id={ProductId} not found", id);
                    return NotFound(new { message = $"Product with id {id} was not found." });
                }

                var attributes = await _context.ProductAttributes
                    .AsNoTracking()
                    .Where(a => a.ProductId == id)
                    .Select(a => new ProductAttributeDto
                    {
                        AttributeId = a.AttributeId,
                        AttributeName = a.AttributeName,
                        AttributeValue = a.AttributeValue
                    })
                    .ToListAsync();

                return Ok(attributes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetProductAttributes: unhandled error for id={ProductId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An unexpected error occurred. Please try again later." });
            }
        }

    }

}

