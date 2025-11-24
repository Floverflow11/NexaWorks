using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OperatingSystem = NexaWorks.Models.Entities.OperatingSystem;
using Version = NexaWorks.Models.Entities.Version;

namespace NexaWorks.Data.Configurations;

public class VersionConfiguration : IEntityTypeConfiguration<Version>
{
    public void Configure(EntityTypeBuilder<Version> builder)
    {
        builder.Property(v => v.Number).HasMaxLength(20).IsRequired();

        builder.HasData(
            new Version { Id = 1, Number = "1.0" },
            new Version { Id = 2, Number = "1.1" },
            new Version { Id = 3, Number = "1.2" },
            new Version { Id = 4, Number = "1.3" },
            new Version { Id = 5, Number = "1.0" },
            new Version { Id = 6, Number = "2.0" },
            new Version { Id = 7, Number = "2.1" },
            new Version { Id = 8, Number = "1.0" },
            new Version { Id = 9, Number = "1.1" },
            new Version { Id = 10, Number = "2.0" },
            new Version { Id = 11, Number = "1.0" },
            new Version { Id = 12, Number = "1.1" });

        builder
            .HasMany(v => v.OperatingSystems)
            .WithMany(os => os.Versions)
            .UsingEntity<Dictionary<string, object>>(
                "VersionOperatingSystem",
                j => j.HasOne<OperatingSystem>()
                    .WithMany()
                    .HasForeignKey("OperatingSystemId"),
                j => j.HasOne<Version>()
                    .WithMany()
                    .HasForeignKey("VersionId"),
                j =>
                {
                    j.HasKey("VersionId", "OperatingSystemId");
                    j.HasData(
                        new { VersionId = 1, OperatingSystemId = 1 },
                        new { VersionId = 1, OperatingSystemId = 3 },
                        new { VersionId = 2, OperatingSystemId = 1 },
                        new { VersionId = 2, OperatingSystemId = 2 },
                        new { VersionId = 2, OperatingSystemId = 3 },
                        new { VersionId = 3, OperatingSystemId = 1 },
                        new { VersionId = 3, OperatingSystemId = 2 },
                        new { VersionId = 3, OperatingSystemId = 3 },
                        new { VersionId = 3, OperatingSystemId = 4 },
                        new { VersionId = 3, OperatingSystemId = 5 },
                        new { VersionId = 3, OperatingSystemId = 6 },
                        new { VersionId = 4, OperatingSystemId = 2 },
                        new { VersionId = 4, OperatingSystemId = 3 },
                        new { VersionId = 4, OperatingSystemId = 4 },
                        new { VersionId = 4, OperatingSystemId = 5 },
                        new { VersionId = 5, OperatingSystemId = 2 },
                        new { VersionId = 5, OperatingSystemId = 5 },
                        new { VersionId = 6, OperatingSystemId = 2 },
                        new { VersionId = 6, OperatingSystemId = 4 },
                        new { VersionId = 6, OperatingSystemId = 5 },
                        new { VersionId = 7, OperatingSystemId = 2 },
                        new { VersionId = 7, OperatingSystemId = 3 },
                        new { VersionId = 7, OperatingSystemId = 4 },
                        new { VersionId = 7, OperatingSystemId = 5 },
                        new { VersionId = 8, OperatingSystemId = 1 },
                        new { VersionId = 8, OperatingSystemId = 2 },
                        new { VersionId = 9, OperatingSystemId = 1 },
                        new { VersionId = 9, OperatingSystemId = 2 },
                        new { VersionId = 9, OperatingSystemId = 3 },
                        new { VersionId = 9, OperatingSystemId = 4 },
                        new { VersionId = 9, OperatingSystemId = 5 },
                        new { VersionId = 9, OperatingSystemId = 6 },
                        new { VersionId = 10, OperatingSystemId = 2 },
                        new { VersionId = 10, OperatingSystemId = 3 },
                        new { VersionId = 10, OperatingSystemId = 4 },
                        new { VersionId = 10, OperatingSystemId = 5 },
                        new { VersionId = 11, OperatingSystemId = 2 },
                        new { VersionId = 11, OperatingSystemId = 3 },
                        new { VersionId = 11, OperatingSystemId = 4 },
                        new { VersionId = 11, OperatingSystemId = 5 },
                        new { VersionId = 12, OperatingSystemId = 2 },
                        new { VersionId = 12, OperatingSystemId = 3 },
                        new { VersionId = 12, OperatingSystemId = 4 },
                        new { VersionId = 12, OperatingSystemId = 5 });
                });
    }
}