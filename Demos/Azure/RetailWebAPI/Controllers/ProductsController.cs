
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RetailWebAPI.Data;
using RetailWebAPI.Models;
using RetailWebAPI.DTOs;

namespace RetailWebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly RetailDbContext _context;

    public ProductsController(RetailDbContext context)
    {
        _context = context;
    }

    // Convert Entity to Response DTO
    private static ProductResponseDto ToDto(Product product)
    {
        return new ProductResponseDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Category = product.Category,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }

    // ==========================================
    // 1. GET: Retrieve all products
    // ==========================================

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductResponseDto>>>
        GetProducts()
    {
        var products = await _context.Products
            .AsNoTracking()
            .OrderBy(p => p.ProductId)
            .ToListAsync();

        return Ok(products.Select(ToDto));
    }

    // ==========================================
    // 2. GET: Retrieve product by ID
    // ==========================================

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductResponseDto>>
        GetProduct(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid product ID",
                Detail = "Product ID must be greater than zero.",
                Status = 400
            });
        }

        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductId == id);

        if (product == null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Product not found",
                Detail = $"Product with ID {id} does not exist.",
                Status = 404
            });
        }

        return Ok(ToDto(product));
    }

    // ==========================================
    // 3. GET: Search, filter, sort and paginate
    // ==========================================

    [HttpGet("search")]
    public async Task<IActionResult> SearchProducts(
        [FromQuery] string? keyword,
        [FromQuery] string? category,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] string sortBy = "id",
        [FromQuery] bool descending = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100 ||
            (long)(page - 1) * pageSize > int.MaxValue)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid pagination parameters",
                Detail = "Page must be positive and page size must be between 1 and 100.",
                Status = 400
            });
        }

        if (minPrice < 0 || maxPrice < 0 ||
            (minPrice.HasValue && maxPrice.HasValue &&
             minPrice > maxPrice))
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid price range",
                Detail = "Provide a valid minimum and maximum price.",
                Status = 400
            });
        }

        var query = _context.Products
            .AsNoTracking()
            .AsQueryable();

        // Search
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(p =>
                p.ProductName.Contains(keyword));
        }

        // Filter by category
        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(p =>
                p.Category == category);
        }

        // Filter by minimum price
        if (minPrice.HasValue)
        {
            query = query.Where(p =>
                p.Price >= minPrice.Value);
        }

        // Filter by maximum price
        if (maxPrice.HasValue)
        {
            query = query.Where(p =>
                p.Price <= maxPrice.Value);
        }

        // Sorting
        query = sortBy.ToLowerInvariant() switch
        {
            "price" => descending
                ? query.OrderByDescending(p => p.Price)
                       .ThenBy(p => p.ProductId)
                : query.OrderBy(p => p.Price)
                       .ThenBy(p => p.ProductId),

            "name" => descending
                ? query.OrderByDescending(p => p.ProductName)
                       .ThenBy(p => p.ProductId)
                : query.OrderBy(p => p.ProductName)
                       .ThenBy(p => p.ProductId),

            "stock" => descending
                ? query.OrderByDescending(p => p.StockQuantity)
                       .ThenBy(p => p.ProductId)
                : query.OrderBy(p => p.StockQuantity)
                       .ThenBy(p => p.ProductId),

            _ => descending
                ? query.OrderByDescending(p => p.ProductId)
                : query.OrderBy(p => p.ProductId)
        };

        // Pagination
        var totalRecords = await query.CountAsync();

        var products = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new
        {
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize),
            Data = products.Select(ToDto)
        });
    }

    // ==========================================
    // 4. POST: Create a new product
    // ==========================================

    [HttpPost]
    public async Task<ActionResult<ProductResponseDto>>
        CreateProduct(ProductCreateDto dto)
    {
        var exists = await _context.Products
            .AnyAsync(p => p.ProductName == dto.ProductName);

        if (exists)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Duplicate product",
                Detail = "A product with the same name already exists.",
                Status = 409
            });
        }

        var product = new Product
        {
            ProductName = dto.ProductName,
            Category = dto.Category,
            Price = dto.Price!.Value,
            StockQuantity = dto.StockQuantity!.Value,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _context.Products.Add(product);

        try
        {
            await _context.SaveChangesAsync();
        }
         catch (DbUpdateException ex) //when (
        //     ex.InnerException is SqlException sql &&
        //     sql.Number is 2601 or 2627)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Duplicate product",
                Status = 409
            });
        }

        return CreatedAtAction(
            nameof(GetProduct),
            new { id = product.ProductId },
            ToDto(product));
    }

    // ==========================================
    // 5. PUT: Completely update a product
    // ==========================================

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateProduct(
        int id, ProductUpdateDto dto)
    {
        if (id <= 0)
        {
            return BadRequest("Invalid product ID.");
        }

        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            return NotFound("Product not found.");
        }

        var duplicate = await _context.Products.AnyAsync(p =>
            p.ProductName == dto.ProductName &&
            p.ProductId != id);

        if (duplicate)
        {
            return Conflict("Product name already exists.");
        }

        product.ProductName = dto.ProductName;
        product.Category = dto.Category;
        product.Price = dto.Price!.Value;
        product.StockQuantity = dto.StockQuantity!.Value;
        product.IsActive = dto.IsActive!.Value;
        product.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict("Product changed or was deleted.");
        }
        // catch (DbUpdateException ex) when (
        //     ex.InnerException is SqlException sql &&
        //     sql.Number is 2601 or 2627)
        // {
        //     return Conflict("Product name already exists.");
        // }

        return NoContent();
    }

    // ==========================================
    // 6. PATCH: Partially update a product
    // ==========================================

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> PatchProduct(
        int id, ProductPatchDto dto)
    {
        if (id <= 0)
        {
            return BadRequest("Invalid product ID.");
        }

        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            return NotFound("Product not found.");
        }

        if (dto.ProductName == null &&
            dto.Category == null &&
            dto.Price == null &&
            dto.StockQuantity == null &&
            dto.IsActive == null)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Empty update request",
                Detail = "Provide at least one property to update.",
                Status = 400
            });
        }

        if (dto.ProductName != null)
        {
            if (string.IsNullOrWhiteSpace(dto.ProductName))
            {
                return BadRequest("Product name cannot be empty.");
            }

            var duplicate = await _context.Products.AnyAsync(p =>
                p.ProductName == dto.ProductName &&
                p.ProductId != id);

            if (duplicate)
            {
                return Conflict("Product name already exists.");
            }

            product.ProductName = dto.ProductName;
        }

        if (dto.Category != null)
        {
            if (string.IsNullOrWhiteSpace(dto.Category))
            {
                return BadRequest("Category cannot be empty.");
            }

            product.Category = dto.Category;
        }

        if (dto.Price.HasValue)
        {
            product.Price = dto.Price.Value;
        }

        if (dto.StockQuantity.HasValue)
        {
            product.StockQuantity = dto.StockQuantity.Value;
        }

        if (dto.IsActive.HasValue)
        {
            product.IsActive = dto.IsActive.Value;
        }

        product.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict("Product changed or was deleted.");
        }
        // catch (DbUpdateException ex) when (
        //     ex.InnerException is SqlException sql &&
        //     sql.Number is 2601 or 2627)
        // {
        //     return Conflict("Product name already exists.");
        // }

        return Ok(ToDto(product));
    }

    // ==========================================
    // 7. DELETE: Delete a product
    // ==========================================

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Invalid product ID.");
        }

        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            return NotFound("Product not found.");
        }

        _context.Products.Remove(product);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict("Product was already deleted.");
        }

        return NoContent();
    }
}
