using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OperatingSystem = NexaWorks.Models.Entities.OperatingSystem;

namespace NexaWorks.Data.Configurations;

public class OperatingSystemConfiguration : IEntityTypeConfiguration<OperatingSystem>
{
    public void Configure(EntityTypeBuilder<OperatingSystem> builder)
    {
        builder.Property(os => os.Name).HasMaxLength(50).IsRequired();

        builder.HasData(
            new OperatingSystem { Id = 1, Name = "Linux" },
            new OperatingSystem { Id = 2, Name = "MacOS" },
            new OperatingSystem { Id = 3, Name = "Windows" },
            new OperatingSystem { Id = 4, Name = "Android" },
            new OperatingSystem { Id = 5, Name = "iOS" },
            new OperatingSystem { Id = 6, Name = "Windows Mobile" });
    }
}