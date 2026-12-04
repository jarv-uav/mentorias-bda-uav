using Mentorias.API.Data;
using Mentorias.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mentorias.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoordinacionController : ControllerBase
{
    private readonly MentoriasDbContext _context;

    public CoordinacionController(MentoriasDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Coordinacion>>> GetAll()
    {
        return await _context.Coordinaciones.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Coordinacion>> GetById(string id)
    {
        var coordinador = await _context.Coordinaciones.FindAsync(id);
        if (coordinador == null)
        {
            return NotFound();
        }

        return coordinador;
    }

    [HttpPost]
    public async Task<ActionResult<Coordinacion>> Create(Coordinacion coordinador)
    {
        var exists = await _context.Coordinaciones.AnyAsync(c => c.IdCoordinador == coordinador.IdCoordinador);
        if (exists)
        {
            return Conflict();
        }

        _context.Coordinaciones.Add(coordinador);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = coordinador.IdCoordinador }, coordinador);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, Coordinacion coordinador)
    {
        if (id != coordinador.IdCoordinador)
        {
            return BadRequest();
        }

        _context.Entry(coordinador).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var exists = await _context.Coordinaciones.AnyAsync(c => c.IdCoordinador == id);
            if (!exists)
            {
                return NotFound();
            }

            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var coordinador = await _context.Coordinaciones.FindAsync(id);
        if (coordinador == null)
        {
            return NotFound();
        }

        _context.Coordinaciones.Remove(coordinador);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}