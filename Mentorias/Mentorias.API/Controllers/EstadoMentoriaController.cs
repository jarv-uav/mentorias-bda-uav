using Mentorias.API.Data;
using Mentorias.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mentorias.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstadoMentoriaController : ControllerBase
{
    private readonly MentoriasDbContext _context;

    public EstadoMentoriaController(MentoriasDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EstadoMentoria>>> GetAll()
    {
        return await _context.EstadosMentoria.ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EstadoMentoria>> GetById(int id)
    {
        var estado = await _context.EstadosMentoria.FindAsync(id);
        if (estado is null)
        {
            return NotFound();
        }
        return estado;
    }

    [HttpPost]
    public async Task<ActionResult<EstadoMentoria>> Create(EstadoMentoria estado)
    {
        _context.EstadosMentoria.Add(estado);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = estado.IdEstado }, estado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, EstadoMentoria estado)
    {
        if (id != estado.IdEstado)
        {
            return BadRequest();
        }

        _context.Entry(estado).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var exists = await _context.EstadosMentoria.AnyAsync(e => e.IdEstado == id);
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
        var estado = await _context.EstadosMentoria.FindAsync(id);
        if (estado is null)
        {
            return NotFound();
        }

        _context.EstadosMentoria.Remove(estado);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}