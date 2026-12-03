using Mentorias.API.Data;
using Microsoft.EntityFrameworkCore;

namespace Mentorias.API.Infrastructure;

public class MentoriasDbContext : DbContext
{
    public MentoriasDbContext(DbContextOptions<MentoriasDbContext> options)
        : base(options)
    {
    }

    public DbSet<EstadoMentoria> EstadosMentoria => Set<EstadoMentoria>();
    public DbSet<Mentoria> Mentorias => Set<Mentoria>();
    public DbSet<Semaforo> Semaforos => Set<Semaforo>();
    public DbSet<Mentor> Mentores => Set<Mentor>();
    public DbSet<HorarioDisponible> HorariosDisponibles => Set<HorarioDisponible>();
}
