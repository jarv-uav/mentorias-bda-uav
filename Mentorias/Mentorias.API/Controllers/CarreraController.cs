using Mentorias.API.Data;
using Mentorias.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mentorias.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarreraController : ControllerBase
{
    private readonly MentoriasDbContext _context;

    public CarreraController(MentoriasDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Carrera>>> GetAll()
    {
        return await _context.Carreras.ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Carrera>> GetById(int id)
    {
        var carrera = await _context.Carreras.FindAsync(id);
        if (carrera == null)
        {
            return NotFound();
        }

        return carrera;
    }

    [HttpPost]
    public async Task<ActionResult<Carrera>> Create(Carrera carrera)
    {
        var escuelaExiste = await _context.Escuelas.AnyAsync(e => e.IdEscuela == carrera.IdEscuela);
        if (!escuelaExiste)
        {
            return BadRequest(new { message = $"La escuela con ID {carrera.IdEscuela} no existe." });
        }

        _context.Carreras.Add(carrera);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = carrera.IdCarrera }, carrera);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Carrera carrera)
    {
        if (id != carrera.IdCarrera)
        {
            return BadRequest();
        }

        var escuelaExiste = await _context.Escuelas.AnyAsync(e => e.IdEscuela == carrera.IdEscuela);
        if (!escuelaExiste)
        {
            return BadRequest(new { message = $"La escuela con ID {carrera.IdEscuela} no existe." });
        }

        _context.Entry(carrera).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var exists = await _context.Carreras.AnyAsync(c => c.IdCarrera == id);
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
        var carrera = await _context.Carreras.FindAsync(id);
        if (carrera == null)
        {
            return NotFound();
        }

        _context.Carreras.Remove(carrera);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}