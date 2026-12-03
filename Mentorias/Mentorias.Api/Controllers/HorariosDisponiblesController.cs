using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mentorias.Data;
using Mentorias.Domain;

namespace Mentorias.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HorariosDisponiblesController : ControllerBase
{
    private readonly MentoriasDbContext _context;
    public HorariosDisponiblesController(MentoriasDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<HorarioDisponible>>> GetAll()
        => await _context.HorariosDisponibles.AsNoTracking().ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<HorarioDisponible>> GetById(int id)
        => await _context.HorariosDisponibles.FindAsync(id) is { } item ? Ok(item) : NotFound();

    [HttpPost]
    public async Task<ActionResult<HorarioDisponible>> Create(HorarioDisponible entity)
    {
        _context.HorariosDisponibles.Add(entity);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.IdHorario }, entity);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, HorarioDisponible entity)
    {
        if (id != entity.IdHorario) return BadRequest();
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (await _context.HorariosDisponibles.FindAsync(id) is not { } item) return NotFound();
        _context.HorariosDisponibles.Remove(item);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
