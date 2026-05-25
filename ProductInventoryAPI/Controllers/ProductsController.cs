using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductInventoryAPI.Data;
using ProductInventoryAPI.Models;
using ProductInventoryAPI.DTOs;

namespace ProductInventoryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }



        // post
        [HttpPost("Create")]
public async Task<IActionResult> CreateProduct(CreateProductDto dto)
{
    // 🔁 DTO → Model mapping
    var product = new Product
    {
        Name = dto.Name,
        Description = dto.Description,
        Price = dto.Price,
        StockQuantity = dto.StockQuantity,
        Category = dto.Category,
        IsActive = true
    };

    _context.Products.Add(product);
    await _context.SaveChangesAsync();

    return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
}

        // get all
       [HttpGet("GetAll")]
public async Task<IActionResult> GetAllProducts(
    string? category,
     string? sort, 
     string? search,
     int page = 1,
     int pageSize = 5)
{
    var query = _context.Products.AsQueryable();

    // 🔍 Filter by category
    if (!string.IsNullOrEmpty(category))
    {
        query = query.Where(p => p.Category == category);
    }

    // 🔍 Search by name or description
    if (!string.IsNullOrEmpty(search))
    {
        var s = search.ToLower();
        query = query.Where(p =>
            p.Name.ToLower().Contains(s) ||
            p.Description.ToLower().Contains(s));
    }

     // 🔽 Sort by price
    if (!string.IsNullOrEmpty(sort))
    {
        switch (sort.ToLower())
        {
            case "price_asc":
                query = query.OrderBy(p => p.Price);
                break;

            case "price_desc":
                query = query.OrderByDescending(p => p.Price);
                break;
        }
    }


     // 📄 Pagination
    var totalRecords = await query.CountAsync();

    var products = await query
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    var result = products.Select(p => new ProductDto
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        Price = p.Price,
        StockQuantity = p.StockQuantity,
        Category = p.Category
    });

    return Ok(new
    {
        TotalRecords = totalRecords,
        Page = page,
        PageSize = pageSize,
        Data = result
    });
}


        //get by id
        [HttpGet("{id}")]
public async Task<IActionResult> GetProductById(int id)
{
    var product = await _context.Products.FindAsync(id);

    if (product == null)
        return NotFound();

    // 🔁 Model → DTO
    var result = new ProductDto
    {
        Id = product.Id,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        StockQuantity = product.StockQuantity,
        Category = product.Category
    };

    return Ok(result);
}


        //put
        [HttpPut("{id}")]
public async Task<IActionResult> UpdateProduct(int id, CreateProductDto dto)
{
    var product = await _context.Products.FindAsync(id);

    if (product == null)
        return NotFound();

    // 🔁 Update mapping
    product.Name = dto.Name;
    product.Description = dto.Description;
    product.Price = dto.Price;
    product.StockQuantity = dto.StockQuantity;
    product.Category = dto.Category;

    await _context.SaveChangesAsync();

    return NoContent();
}



        //delete
        [HttpDelete("{id}")]
public async Task<IActionResult> DeleteProduct(int id)
{
    var product = await _context.Products.FindAsync(id);

    if (product == null)
        return NotFound();

    product.IsActive = false;

    await _context.SaveChangesAsync();

    return NoContent();
}


        //low-stock
        [HttpGet("low-stock")]
public async Task<IActionResult> GetLowStockProducts()
{
    var products = await _context.Products
        .Where(p => p.StockQuantity < 5 && p.IsActive)
        .ToListAsync();

    var result = products.Select(p => new ProductDto
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        Price = p.Price,
        StockQuantity = p.StockQuantity,
        Category = p.Category
    });

    return Ok(result);
}
    }
}