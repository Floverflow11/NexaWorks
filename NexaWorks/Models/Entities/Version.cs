namespace NexaWorks.Models.Entities;

public class Version
{
    public int Id { get; init; }
    public required string Number { get; init; }
    public ICollection<Product> Products { get; init; } = [];
    public ICollection<OperatingSystem> OperatingSystems { get; init; } = [];
}