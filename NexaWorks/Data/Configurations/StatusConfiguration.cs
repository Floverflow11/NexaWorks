using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexaWorks.Models.Entities;

namespace NexaWorks.Data.Configurations;

public class StatusConfiguration : IEntityTypeConfiguration<Status>
{
    public void Configure(EntityTypeBuilder<Status> builder)
    {
        builder.Property(s => s.Name).HasMaxLength(50).IsRequired();

        builder.HasData(
            new Product { Id = 1, Name = "En Cours" },
            new Product { Id = 2, Name = "Résolu" });
    }
}