using Mentorias.API.Data;
using Mentorias.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mentorias.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MentorController : ControllerBase
{
    private readonly MentoriasDbContext _context;

    public MentorController(MentoriasDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Mentor>>> GetMentores()
    {
        return await _context.Mentores.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Mentor>> GetMentor(string id)
    {
        var mentor = await _context.Mentores.FindAsync(id);
        if (mentor == null)
        {
            return NotFound();
        }
        return mentor;
    }

    [HttpPost]
    public async Task<ActionResult<Mentor>> PostMentor(Mentor mentor)
    {
        _context.Mentores.Add(mentor);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetMentor), new { id = mentor.IdMentor }, mentor);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutMentor(string id, Mentor mentor)
    {
        if (id != mentor.IdMentor)
        {
            return BadRequest();
        }

        _context.Entry(mentor).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Mentores.AnyAsync(e => e.IdMentor == id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMentor(string id)
    {
        var mentor = await _context.Mentores.FindAsync(id);
        if (mentor == null)
        {
            return NotFound();
        }

        _context.Mentores.Remove(mentor);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
