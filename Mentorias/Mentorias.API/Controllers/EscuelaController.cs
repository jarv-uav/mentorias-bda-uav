using Mentorias.API.Data;
using Mentorias.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mentorias.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EscuelaController : ControllerBase
{
    private readonly MentoriasDbContext _context;

    public EscuelaController(MentoriasDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Escuela>>> GetAll()
    {
        return await _context.Escuelas.ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Escuela>> GetById(int id)
    {
        var escuela = await _context.Escuelas.FindAsync(id);
        if (escuela == null)
        {
            return NotFound();
        }

        return escuela;
    }

    [HttpPost]
    public async Task<ActionResult<Escuela>> Create(Escuela escuela)
    {
        _context.Escuelas.Add(escuela);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = escuela.IdEscuela }, escuela);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Escuela escuela)
    {
        if (id != escuela.IdEscuela)
        {
            return BadRequest();
        }

        _context.Entry(escuela).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var exists = await _context.Escuelas.AnyAsync(e => e.IdEscuela == id);
            if (!exists)
            {
                return NotFound();
            }

            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var escuela = await _context.Escuelas.FindAsync(id);
        if (escuela == null)
        {
            return NotFound();
        }

        _context.Escuelas.Remove(escuela);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}