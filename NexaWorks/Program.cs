using NexaWorks;

var context = new AppDbContext();

var service = new TicketDemoService(context);

await service.RunQueriesAsync();

Console.ReadKey();