using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PawTrack.Migrator.Data;
using PawTrack.Migrator.Entities;

namespace PawTrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FoodProductController : ControllerBase
{
    private readonly PawTrackDbContext _context;

    public FoodProductController(PawTrackDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var foodProducts = await _context.FoodProducts      
            .AsNoTracking()
            .ToListAsync();

        return Ok(foodProducts);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var foodProduct = await _context.FoodProducts
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == id);

        if (foodProduct == null)
        {
            return NotFound();
        }

        return Ok(foodProduct);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] FoodProduct request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            ModelState.AddModelError(nameof(request.Name), "Name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Brand))
        {
            ModelState.AddModelError(nameof(request.Brand), "Brand is required.");
        }

        if (request.PackageWeightInGrams <= 0)
        {
            ModelState.AddModelError(nameof(request.PackageWeightInGrams), "Package weight must be greater than zero.");
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var foodProduct = new FoodProduct
        {
            Name = request.Name.Trim(),
            Brand = request.Brand.Trim(),
            PackageWeightInGrams = request.PackageWeightInGrams
        };

        _context.FoodProducts.Add(foodProduct);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = foodProduct.Id }, foodProduct);
    }
}