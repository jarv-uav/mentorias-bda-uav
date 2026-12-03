using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mentorias.Data;
using Mentorias.Domain;

namespace Mentorias.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarrerasController : ControllerBase
{
    private readonly MentoriasDbContext _context;
    public CarrerasController(MentoriasDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Carrera>>> GetAll()
        => await _context.Carreras.AsNoTracking().ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Carrera>> GetById(int id)
        => await _context.Carreras.FindAsync(id) is { } item ? Ok(item) : NotFound();

    [HttpPost]
    public async Task<ActionResult<Carrera>> Create(Carrera entity)
    {
        _context.Carreras.Add(entity);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.IdCarrera }, entity);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Carrera entity)
    {
        if (id != entity.IdCarrera) return BadRequest();
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (await _context.Carreras.FindAsync(id) is not { } item) return NotFound();
        _context.Carreras.Remove(item);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
