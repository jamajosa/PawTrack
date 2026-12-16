using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PawTrack.Api.DTOs;
using PawTrack.Migrator.Data;
using PawTrack.Migrator.Entities;

namespace PawTrack.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatController : ControllerBase
{
    private readonly PawTrackDbContext _context;

    public CatController(PawTrackDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var cats = await _context.Cats
            .AsNoTracking()
            .ToListAsync();

        return Ok(cats);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var cat = await _context.Cats
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cat == null)
        {
            return NotFound();
        }

        return Ok(cat);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Cat request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            ModelState.AddModelError(nameof(request.Name), "Name is required.");
        }

        if (request.WeightInKg <= 0)
        {
            ModelState.AddModelError(nameof(request.WeightInKg), "Weight must be greater than zero.");
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var cat = new Cat
        {
            Name = request.Name.Trim(),
            WeightInKg = request.WeightInKg,
            BirthDate = request.BirthDate
        };

        _context.Cats.Add(cat);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = cat.Id }, cat);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> Put(
    int id,
    UpdateCatDto dto)
    {
        var cat = await _context.Cats.FindAsync(id);

        if (cat == null)
            return NotFound();

        if (dto.WeightInKg.HasValue)
            cat.WeightInKg = dto.WeightInKg.Value;

        if (dto.Name != null)
            cat.Name = dto.Name;

        if (dto.BirthDate.HasValue)
            cat.BirthDate = dto.BirthDate;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var cat = await _context.Cats
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cat == null)
        {
            return NotFound();
        }

        _context.Cats.Remove(cat);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}