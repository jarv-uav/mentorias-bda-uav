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
}