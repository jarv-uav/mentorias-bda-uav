using Mentorias.API.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Mentorias.Tests;

public static class TestDbContextFactory
{
    public static MentoriasDbContext Create(string? dbName = null)
    {
        var options = new DbContextOptionsBuilder<MentoriasDbContext>()
            .UseInMemoryDatabase(databaseName: dbName ?? Guid.NewGuid().ToString())
            .Options;

        return new MentoriasDbContext(options);
    }
}
