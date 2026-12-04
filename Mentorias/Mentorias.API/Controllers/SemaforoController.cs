using Mentorias.API.Data;
using Mentorias.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mentorias.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SemaforoController : ControllerBase
{
    private readonly MentoriasDbContext _context;

    public SemaforoController(MentoriasDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Semaforo>>> GetSemaforos()
    {
        return await _context.Semaforos.ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Semaforo>> GetSemaforo(int id)
    {
        var semaforo = await _context.Semaforos.FindAsync(id);
        if (semaforo == null)
        {
            return NotFound();
        }
        return semaforo;
    }

    [HttpPost]
    public async Task<ActionResult<Semaforo>> PostSemaforo(Semaforo semaforo)
    {
        _context.Semaforos.Add(semaforo);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetSemaforo), new { id = semaforo.IdSemaforo }, semaforo);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutSemaforo(int id, Semaforo semaforo)
    {
        if (id != semaforo.IdSemaforo)
        {
            return BadRequest();
        }

        _context.Entry(semaforo).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Semaforos.AnyAsync(e => e.IdSemaforo == id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteSemaforo(int id)
    {
        var semaforo = await _context.Semaforos.FindAsync(id);
        if (semaforo == null)
        {
            return NotFound();
        }

        _context.Semaforos.Remove(semaforo);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
