using Microsoft.EntityFrameworkCore;
using NexaWorks.Data.Configurations;
using NexaWorks.Models.Entities;
using OperatingSystem = NexaWorks.Models.Entities.OperatingSystem;
using Version = NexaWorks.Models.Entities.Version;

namespace NexaWorks;

public class AppDbContext : DbContext
{
    public DbSet<OperatingSystem> OperatingSystems { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Status> Status { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<Version> Versions { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        optionsBuilder.UseSqlServer(
            "Server=localhost;Database=NexaWorks;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OperatingSystemConfiguration).Assembly);
    }
}