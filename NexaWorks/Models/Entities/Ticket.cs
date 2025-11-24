namespace NexaWorks.Models.Entities;

public class Ticket
{
    public int Id { get; init; }
    public int ProductId { get; init; }
    public Product Product { get; init; } = null!;
    public int VersionId { get; init; }
    public Version Version { get; init; } = null!;
    public int OperatingSystemId { get; init; }
    public OperatingSystem OperatingSystem { get; init; } = null!;
    public DateOnly CreationDate { get; init; }
    public DateOnly? ResolutionDate { get; init; }
    public int StatusId { get; init; }
    public Status Status { get; init; } = null!;
    public required string Issue { get; init; }
    public string? Solution { get; init; }
}