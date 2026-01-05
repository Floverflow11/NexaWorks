using Microsoft.EntityFrameworkCore;
using NexaWorks.Models.Entities;

namespace NexaWorks;

public class TicketQueryBuilder
{
    private IQueryable<Ticket> _query;

    public TicketQueryBuilder(AppDbContext context)
    {
        _query = context.Tickets
            .Include(t => t.Product)
            .Include(t => t.Version)
            .Include(t => t.OperatingSystem)
            .Include(t => t.Status)
            .AsQueryable();
    }

    public TicketQueryBuilder WithProduct(int productId)
    {
        _query = _query.Where(t => t.ProductId == productId);
        return this;
    }

    public TicketQueryBuilder WithVersion(int versionId)
    {
        _query = _query.Where(t => t.VersionId == versionId);
        return this;
    }

    public TicketQueryBuilder WithStatus(TicketStatus status)
    {
        _query = _query.Where(t => t.StatusId == (int)status);
        return this;
    }

    public TicketQueryBuilder WithCreationDateRange(DateOnly? start, DateOnly? end)
    {
        if (start.HasValue)
        {
            _query = _query.Where(t => t.CreationDate >= start.Value);
        }

        if (end.HasValue)
        {
            _query = _query.Where(t => t.CreationDate <= end.Value);
        }

        return this;
    }

    public TicketQueryBuilder WithResolutionDateRange(DateOnly? start, DateOnly? end)
    {
        if (start.HasValue)
        {
            _query = _query.Where(t => t.ResolutionDate >= start.Value);
        }

        if (end.HasValue)
        {
            _query = _query.Where(t => t.ResolutionDate <= end.Value);
        }

        return this;
    }

    public TicketQueryBuilder WithKeywords(List<string> keywords)
    {
        _query = _query.Where(t => keywords.Any(k => t.Issue.Contains(k)));

        return this;
    }

    public async Task<List<Ticket>> ExecuteAsync()
    {
        return await _query.ToListAsync();
    }
}