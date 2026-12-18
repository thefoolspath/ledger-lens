using LedgerLens.ErrorCatalog.Database;
using LedgerLens.ErrorCatalog.Migrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text.Json;

var builder = Host.CreateApplicationBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("error-catalog-db")
    ?? throw new InvalidOperationException("ConnectionStrings:error-catalog-db is required.");
builder.Services.AddDbContext<ErrorCatalogDbContext>(options => options.UseNpgsql(connectionString,
    npgsql => npgsql.MigrationsAssembly(typeof(ErrorCatalogDbContextFactory).Assembly.FullName)));
using var host = builder.Build();
await using var scope = host.Services.CreateAsyncScope();
var db = scope.ServiceProvider.GetRequiredService<ErrorCatalogDbContext>();
await db.Database.MigrateAsync();
if (args.Length > 0)
{
    if (args.Length != 2 || args[0] is not ("preview-message" or "publish-message"))
        throw new ArgumentException("Usage: preview-message|publish-message <reviewed-json-file>");
    var request = JsonSerializer.Deserialize<ErrorMessagePublishRequest>(await File.ReadAllTextAsync(args[1]),
        new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
        ?? throw new ArgumentException("Message publication file is empty.");
    var publisher = new ErrorMessagePublisher(db);
    if (args[0] == "preview-message")
        Console.WriteLine(JsonSerializer.Serialize(await publisher.PreviewAsync(request, CancellationToken.None),
            new JsonSerializerOptions { WriteIndented = true }));
    else
        Console.WriteLine($"Published {request.Code} ({request.Culture}) version {await publisher.PublishAsync(request, CancellationToken.None)}.");
}
