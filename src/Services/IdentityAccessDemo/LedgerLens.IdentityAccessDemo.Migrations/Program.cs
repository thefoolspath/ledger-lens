using LedgerLens.IdentityAccessDemo.Database;
using LedgerLens.IdentityAccessDemo.Migrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text.Json;

var builder = Host.CreateApplicationBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("identity-demo-db")
    ?? throw new InvalidOperationException("ConnectionStrings:identity-demo-db is required.");
builder.Services.AddDbContext<IdentityAccessDemoDbContext>(options =>
    options.UseNpgsql(connectionString,
        npgsql => npgsql.MigrationsAssembly(typeof(IdentityAccessDemoDbContextFactory).Assembly.FullName)));
using var host = builder.Build();
await using var scope = host.Services.CreateAsyncScope();
var db = scope.ServiceProvider.GetRequiredService<IdentityAccessDemoDbContext>();
await db.Database.MigrateAsync();
if (args.Length > 0)
{
    if (args.Length != 2 || args[0] is not ("preview-message" or "publish-message"))
        throw new ArgumentException("Usage: preview-message|publish-message <reviewed-json-file>");
    var json = await File.ReadAllTextAsync(args[1]);
    var request = JsonSerializer.Deserialize<ErrorMessagePublishRequest>(json,
        new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
        ?? throw new ArgumentException("Message publication file is empty.");
    var publisher = new ErrorMessagePublisher(db);
    if (args[0] == "preview-message")
    {
        var preview = await publisher.PreviewAsync(request, CancellationToken.None);
        Console.WriteLine(JsonSerializer.Serialize(preview, new JsonSerializerOptions { WriteIndented = true }));
    }
    else
    {
        var version = await publisher.PublishAsync(request, CancellationToken.None);
        Console.WriteLine($"Published {request.Code} ({request.Culture}) version {version}.");
    }
}
