using Mentorias.API.Data;
using Mentorias.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mentorias.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HorarioDisponibleController : ControllerBase
{
    private readonly MentoriasDbContext _context;

    public HorarioDisponibleController(MentoriasDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<HorarioDisponible>>> GetHorariosDisponibles()
    {
        return await _context.HorariosDisponibles.ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<HorarioDisponible>> GetHorarioDisponible(int id)
    {
        var horario = await _context.HorariosDisponibles.FindAsync(id);
        if (horario == null)
        {
            return NotFound();
        }
        return horario;
    }

    [HttpPost]
    public async Task<ActionResult<HorarioDisponible>> PostHorarioDisponible(HorarioDisponible horario)
    {
        _context.HorariosDisponibles.Add(horario);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetHorarioDisponible), new { id = horario.IdHorario }, horario);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutHorarioDisponible(int id, HorarioDisponible horario)
    {
        if (id != horario.IdHorario)
        {
            return BadRequest();
        }

        _context.Entry(horario).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.HorariosDisponibles.AnyAsync(e => e.IdHorario == id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteHorarioDisponible(int id)
    {
        var horario = await _context.HorariosDisponibles.FindAsync(id);
        if (horario == null)
        {
            return NotFound();
        }

        _context.HorariosDisponibles.Remove(horario);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
