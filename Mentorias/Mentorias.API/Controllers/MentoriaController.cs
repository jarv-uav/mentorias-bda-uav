using Mentorias.API.Data;
using Mentorias.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mentorias.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MentoriaController : ControllerBase
{
    private readonly MentoriasDbContext _context;

    public MentoriaController(MentoriasDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Mentoria>>> GetMentorias()
    {
        return await _context.Mentorias.ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Mentoria>> GetMentoria(int id)
    {
        var mentoria = await _context.Mentorias.FindAsync(id);
        if (mentoria == null)
        {
            return NotFound();
        }
        return mentoria;
    }

    [HttpPost]
    public async Task<ActionResult<Mentoria>> PostMentoria(Mentoria mentoria)
    {
        _context.Mentorias.Add(mentoria);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetMentoria), new { id = mentoria.IdMentoria }, mentoria);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutMentoria(int id, Mentoria mentoria)
    {
        if (id != mentoria.IdMentoria)
        {
            return BadRequest();
        }

        _context.Entry(mentoria).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Mentorias.AnyAsync(e => e.IdMentoria == id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteMentoria(int id)
    {
        var mentoria = await _context.Mentorias.FindAsync(id);
        if (mentoria == null)
        {
            return NotFound();
        }

        _context.Mentorias.Remove(mentoria);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
