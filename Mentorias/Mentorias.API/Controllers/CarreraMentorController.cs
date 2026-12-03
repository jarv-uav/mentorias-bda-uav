using Mentorias.API.Data;
using Mentorias.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mentorias.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarreraMentorController : ControllerBase
{
    private readonly MentoriasDbContext _context;

    public CarreraMentorController(MentoriasDbContext context)
    {
        _context = context;
    }

    // GET: api/CarreraMentor
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CarreraMentor>>> GetAll()
    {
        return await _context.CarreraMentores.ToListAsync();
    }

    // GET: api/CarreraMentor/1/M001
    [HttpGet("{carreraId:int}/{mentorId}")]
    public async Task<ActionResult<CarreraMentor>> GetById(int carreraId, string mentorId)
    {
        var relacion = await _context.CarreraMentores.FindAsync(carreraId, mentorId);
        if (relacion == null)
        {
            return NotFound();
        }

        return relacion;
    }

    // POST: api/CarreraMentor
    [HttpPost]
    public async Task<ActionResult<CarreraMentor>> Create(CarreraMentor relacion)
    {
        var exists = await _context.CarreraMentores.AnyAsync(cm =>
            cm.CarreraIdCarrera == relacion.CarreraIdCarrera &&
            cm.MentorIdMentor == relacion.MentorIdMentor);

        if (exists)
        {
            return Conflict(new { message = "Esta relación carrera-mentor ya existe." });
        }

        var carreraExiste = await _context.Carreras.AnyAsync(c => c.IdCarrera == relacion.CarreraIdCarrera);
        if (!carreraExiste)
        {
            return BadRequest(new { message = $"La carrera con ID {relacion.CarreraIdCarrera} no existe." });
        }

        var mentorExiste = await _context.Mentores.AnyAsync(m => m.IdMentor == relacion.MentorIdMentor);
        if (!mentorExiste)
        {
            return BadRequest(new { message = $"El mentor con ID '{relacion.MentorIdMentor}' no existe." });
        }

        _context.CarreraMentores.Add(relacion);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { carreraId = relacion.CarreraIdCarrera, mentorId = relacion.MentorIdMentor },
            relacion);
    }

    // DELETE: api/CarreraMentor/1/M001
    [HttpDelete("{carreraId:int}/{mentorId}")]
    public async Task<IActionResult> Delete(int carreraId, string mentorId)
    {
        var relacion = await _context.CarreraMentores.FindAsync(carreraId, mentorId);
        if (relacion == null)
        {
            return NotFound();
        }

        _context.CarreraMentores.Remove(relacion);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}