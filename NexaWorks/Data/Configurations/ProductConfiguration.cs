using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexaWorks.Models.Entities;
using Version = NexaWorks.Models.Entities.Version;

namespace NexaWorks.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.Property(p => p.Name).HasMaxLength(50).IsRequired();

        builder.HasData(
            new Product { Id = 1, Name = "Trader en Herbe" },
            new Product { Id = 2, Name = "Maître des Investissements" },
            new Product { Id = 3, Name = "Planificateur d’Entraînement" },
            new Product { Id = 4, Name = "Planificateur d’Anxiété Sociale" });

        builder
            .HasMany(p => p.Versions)
            .WithMany(v => v.Products)
            .UsingEntity<Dictionary<string, object>>(
                "ProductVersion",
                j => j.HasOne<Version>()
                    .WithMany()
                    .HasForeignKey("VersionId"),
                j => j.HasOne<Product>()
                    .WithMany()
                    .HasForeignKey("ProductId"),
                j =>
                {
                    j.HasKey("ProductId", "VersionId");
                    j.HasData(
                        new { ProductId = 1, VersionId = 1 },
                        new { ProductId = 1, VersionId = 2 },
                        new { ProductId = 1, VersionId = 3 },
                        new { ProductId = 1, VersionId = 4 },
                        new { ProductId = 2, VersionId = 5 },
                        new { ProductId = 2, VersionId = 6 },
                        new { ProductId = 2, VersionId = 7 },
                        new { ProductId = 3, VersionId = 8 },
                        new { ProductId = 3, VersionId = 9 },
                        new { ProductId = 3, VersionId = 10 },
                        new { ProductId = 4, VersionId = 11 },
                        new { ProductId = 4, VersionId = 12 }
                    );
                });
    }
}