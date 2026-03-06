using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductCrud.Data;
using ProductCrud.DTOs;
using ProductCrud.Models;

namespace ProductCrud.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public ProductsController(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    /// <param name="category">Фільтр за категорією (необов'язково)</param>
    /// <param name="search">Пошук за назвою (необов'язково)</param>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductReadDto>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] string? category, [FromQuery] string? search)
    {
        var query = _db.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(p => p.Category.ToLower() == category.ToLower());

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.ToLower().Contains(search.ToLower()));

        var products = await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
        return Ok(_mapper.Map<IEnumerable<ProductReadDto>>(products));
    }

    /// <param name="id">ID продукту</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductReadDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null)
            return NotFound(new { message = $"Продукт з ID {id} не знайдено" });

        return Ok(_mapper.Map<ProductReadDto>(product));
    }

    /// <param name="dto">Дані нового продукту</param>
    [HttpPost]
    [ProducesResponseType(typeof(ProductReadDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] ProductCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var product = _mapper.Map<Product>(dto);
        product.CreatedAt = DateTime.UtcNow;

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        var result = _mapper.Map<ProductReadDto>(product);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, result);
    }

    /// <param name="id">ID продукту</param>
    /// <param name="dto">Нові дані продукту</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProductReadDto), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(int id, [FromBody] ProductUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var product = await _db.Products.FindAsync(id);
        if (product is null)
            return NotFound(new { message = $"Продукт з ID {id} не знайдено" });

        _mapper.Map(dto, product);
        product.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return Ok(_mapper.Map<ProductReadDto>(product));
    }

    /// <param name="id">ID продукту</param>
    /// <param name="dto">Поля для оновлення (тільки ті, що потрібно змінити)</param>
    [HttpPatch("{id:int}")]
    [ProducesResponseType(typeof(ProductReadDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Patch(int id, [FromBody] ProductPatchDto dto)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null)
            return NotFound(new { message = $"Продукт з ID {id} не знайдено" });

        if (dto.Name is not null)        product.Name        = dto.Name;
        if (dto.Description is not null) product.Description = dto.Description;
        if (dto.Price.HasValue)          product.Price       = dto.Price.Value;
        if (dto.Stock.HasValue)          product.Stock       = dto.Stock.Value;
        if (dto.Category is not null)    product.Category    = dto.Category;

        product.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(_mapper.Map<ProductReadDto>(product));
    }

    /// <param name="id">ID продукту</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null)
            return NotFound(new { message = $"Продукт з ID {id} не знайдено" });

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("categories")]
    [ProducesResponseType(typeof(IEnumerable<string>), 200)]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _db.Products
            .Select(p => p.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

        return Ok(categories);
    }
}
