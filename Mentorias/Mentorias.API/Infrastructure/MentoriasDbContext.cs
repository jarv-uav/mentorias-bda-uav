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
    public DbSet<Coordinacion> Coordinaciones => Set<Coordinacion>();
    public DbSet<Carrera> Carreras => Set<Carrera>();
    public DbSet<Escuela> Escuelas => Set<Escuela>();
    public DbSet<CarreraMentor> CarreraMentores => Set<CarreraMentor>();
    public DbSet<Mentoria> Mentorias => Set<Mentoria>();
    public DbSet<Semaforo> Semaforos => Set<Semaforo>();
    public DbSet<Mentor> Mentores => Set<Mentor>();
    public DbSet<HorarioDisponible> HorariosDisponibles => Set<HorarioDisponible>();
}
