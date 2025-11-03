using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommerceCheckOut.MVC.Data;
using EcommerceCheckOut.MVC.Models;
using System.Text.Json;


namespace EcommerceCheckOut.MVC.Controllers;

[Area("Api")]
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public ProductsController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    // GET: api/products
    [HttpGet]
    public async Task<ActionResult<List<Product>>> GetProducts()
    {
        return await _context.Products.ToListAsync();
    }

    // GET: api/products/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        return product == null ? NotFound() : product;
    }

    // POST: api/products (Admin-only, single product)
    // [HttpPost]
    // [Authorize(Roles = "Admin")]
    // [Consumes("multipart/form-data")] // for file upload
    // public async Task<ActionResult<Product>> CreateProduct([FromForm] ProductCreateDto dto, IFormFile? image)
    // {
    //     string? imagePath = null;

    //     if (image != null && image.Length > 0)
    //     {
    //         var uploadsFolder = Path.Combine(_env.WebRootPath, "images");
    //         if (!Directory.Exists(uploadsFolder))
    //             Directory.CreateDirectory(uploadsFolder);

    //         var uniqueFileName = $"{Guid.NewGuid()}_{image.FileName}";
    //         var filePath = Path.Combine(uploadsFolder, uniqueFileName);

    //         using (var stream = new FileStream(filePath, FileMode.Create))
    //         {
    //             await image.CopyToAsync(stream);
    //         }

    //         imagePath = $"images/{uniqueFileName}";
    //     }

    //     var product = new Product
    //     {
    //         Name = dto.Name,
    //         Description = dto.Description,
    //         Price = dto.Price,
    //         Stock = dto.Stock,
    //         ImageUrl = imagePath ?? dto.ImageUrl,
    //         CreatedAt = DateTime.UtcNow
    //     };

    //     _context.Products.Add(product);
    //     await _context.SaveChangesAsync();

    //     return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    // }

    // POST: api/products/bulk (Admin-only, multiple products)
   [HttpPost("bulk")]
[Authorize(Roles = "Admin")]
public async Task<ActionResult> CreateProducts([FromBody] JsonElement input)
{
    List<ProductCreateDto>? dtos = null;

    if (input.ValueKind == JsonValueKind.Array)
    {
        dtos = System.Text.Json.JsonSerializer.Deserialize<List<ProductCreateDto>>(input.GetRawText());
    }
    else if (input.ValueKind == JsonValueKind.Object)
    {
        var single = System.Text.Json.JsonSerializer.Deserialize<ProductCreateDto>(input.GetRawText());
        if (single != null)
            dtos = new List<ProductCreateDto> { single };
    }

    if (dtos == null || dtos.Count == 0)
        return BadRequest("Invalid or empty request body");

    var products = dtos.Select(dto => new Product
    {
        Name = dto.Name,
        Description = dto.Description,
        Price = dto.Price,
        Stock = dto.Stock,
        ImageUrl = dto.ImageUrl,
        CreatedAt = DateTime.UtcNow
    }).ToList();

    _context.Products.AddRange(products);
    await _context.SaveChangesAsync();

    return Ok(products);
}



}
