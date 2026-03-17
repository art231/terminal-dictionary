using Microsoft.EntityFrameworkCore;
using TerminalDictionary.Domain.Entities;
using System.Reflection;

namespace TerminalDictionary.Infrastructure.Data;

public class DellinDictionaryDbContext : DbContext
{
    public DbSet<Office> Offices { get; set; }

    public DellinDictionaryDbContext(DbContextOptions<DellinDictionaryDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // Это для миграций и тестов
            optionsBuilder.UseNpgsql("Host=localhost;Database=TerminalDictionary;Username=postgres;Password=postgres");
        }
    }
}