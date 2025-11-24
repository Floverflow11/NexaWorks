namespace NexaWorks.Models.Entities;

public class Product
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public ICollection<Version> Versions { get; init; } = [];
}