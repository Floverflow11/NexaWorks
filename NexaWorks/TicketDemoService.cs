namespace NexaWorks;

public class TicketDemoService
{
    private readonly AppDbContext _context;

    public TicketDemoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task RunQueriesAsync()
    {
        const int productId = 1;
        const int versionId = 3;

        var startDate = new DateOnly(2023, 1, 1);
        var endDate = new DateOnly(2023, 12, 31);
        var keywords = new List<string> { "encodage", "graphique", "bug" };

        // Obtenir tous les problèmes en cours (tous les produits)
        var query1 = await Query()
            .WithStatus(TicketStatus.NonSolved)
            .ExecuteAsync();

        // Obtenir tous les problèmes en cours pour un produit (toutes les versions)
        var query2 = await Query()
            .WithStatus(TicketStatus.NonSolved)
            .WithProduct(productId)
            .ExecuteAsync();

        // Obtenir tous les problèmes en cours pour un produit (une seule version)
        var query3 = await Query()
            .WithStatus(TicketStatus.NonSolved)
            .WithProduct(productId)
            .WithVersion(versionId)
            .ExecuteAsync();

        // Obtenir tous les problèmes rencontrés au cours d’une période donnée pour un produit (toutes les versions)
        var query4 = await Query()
            .WithProduct(productId)
            .WithCreationDateRange(startDate, endDate)
            .ExecuteAsync();

        // Obtenir tous les problèmes rencontrés au cours d’une période donnée pour un produit (une seule version)
        var query5 = await Query()
            .WithProduct(productId)
            .WithVersion(versionId)
            .WithCreationDateRange(startDate, endDate)
            .ExecuteAsync();

        // Obtenir tous les problèmes en cours contenant une liste de mots-clés (tous les produits)
        var query6 = await Query()
            .WithStatus(TicketStatus.NonSolved)
            .WithKeywords(keywords)
            .ExecuteAsync();

        // Obtenir tous les problèmes en cours pour un produit contenant une liste de mots-clés (toutes les versions)
        var query7 = await Query()
            .WithStatus(TicketStatus.NonSolved)
            .WithProduct(productId)
            .WithKeywords(keywords)
            .ExecuteAsync();

        // Obtenir tous les problèmes en cours pour un produit contenant une liste de mots-clés (une seule version)
        var query8 = await Query()
            .WithStatus(TicketStatus.NonSolved)
            .WithProduct(productId)
            .WithVersion(versionId)
            .WithKeywords(keywords)
            .ExecuteAsync();

        // Obtenir tous les problèmes rencontrés au cours d’une période donnée pour un produit contenant une liste de mots-clés (toutes les versions)
        var query9 = await Query()
            .WithProduct(productId)
            .WithCreationDateRange(startDate, endDate)
            .WithKeywords(keywords)
            .ExecuteAsync();

        // Obtenir tous les problèmes rencontrés au cours d’une période donnée pour un produit contenant une liste de mots-clés (une seule version)
        var query10 = await Query()
            .WithProduct(productId)
            .WithVersion(versionId)
            .WithCreationDateRange(startDate, endDate)
            .WithKeywords(keywords)
            .ExecuteAsync();

        // Obtenir tous les problèmes résolus (tous les produits)
        var query11 = await Query()
            .WithStatus(TicketStatus.Solved)
            .ExecuteAsync();

        // Obtenir tous les problèmes résolus pour un produit (toutes les versions)
        var query12 = await Query()
            .WithStatus(TicketStatus.Solved)
            .WithProduct(productId)
            .ExecuteAsync();

        // Obtenir tous les problèmes résolus pour un produit (une seule version)
        var query13 = await Query()
            .WithStatus(TicketStatus.Solved)
            .WithProduct(productId)
            .WithVersion(versionId)
            .ExecuteAsync();

        // Obtenir tous les problèmes résolus au cours d’une période donnée pour un produit (toutes les versions)
        var query14 = await Query()
            .WithStatus(TicketStatus.Solved)
            .WithProduct(productId)
            .WithResolutionDateRange(startDate, endDate)
            .ExecuteAsync();

        // Obtenir tous les problèmes résolus au cours d’une période donnée pour un produit (une seule version)
        var query15 = await Query()
            .WithStatus(TicketStatus.Solved)
            .WithProduct(productId)
            .WithVersion(versionId)
            .WithResolutionDateRange(startDate, endDate)
            .ExecuteAsync();

        // Obtenir tous les problèmes résolus contenant une liste de mots-clés (tous les produits)
        var query16 = await Query()
            .WithStatus(TicketStatus.Solved)
            .WithKeywords(keywords)
            .ExecuteAsync();

        // Obtenir tous les problèmes résolus pour un produit contenant une liste de mots-clés (toutes les versions)
        var query17 = await Query()
            .WithStatus(TicketStatus.Solved)
            .WithProduct(productId)
            .WithKeywords(keywords)
            .ExecuteAsync();

        // Obtenir tous les problèmes résolus pour un produit contenant une liste de mots-clés (une seule version)
        var query18 = await Query()
            .WithStatus(TicketStatus.Solved)
            .WithProduct(productId)
            .WithVersion(versionId)
            .WithKeywords(keywords)
            .ExecuteAsync();

        // Obtenir tous les problèmes résolus au cours d’une période donnée pour un produit contenant une liste de mots-clés (toutes les versions)
        var query19 = await Query()
            .WithStatus(TicketStatus.Solved)
            .WithProduct(productId)
            .WithResolutionDateRange(startDate, endDate)
            .WithKeywords(keywords)
            .ExecuteAsync();

        // Obtenir tous les problèmes résolus au cours d’une période donnée pour un produit contenant une liste de mots-clés (une seule version)
        var query20 = await Query()
            .WithStatus(TicketStatus.Solved)
            .WithProduct(productId)
            .WithVersion(versionId)
            .WithResolutionDateRange(startDate, endDate)
            .WithKeywords(keywords)
            .ExecuteAsync();

        return;
        TicketQueryBuilder Query() => new(_context);
    }
}