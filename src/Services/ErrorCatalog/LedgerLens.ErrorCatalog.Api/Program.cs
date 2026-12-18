using LedgerLens.ErrorCatalog.Api;
using LedgerLens.ErrorCatalog.Database;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
var connectionString = builder.Configuration.GetConnectionString("error-catalog-db")
    ?? throw new InvalidOperationException("ConnectionStrings:error-catalog-db is required.");
builder.Services.AddDbContext<ErrorCatalogDbContext>(options => options.UseNpgsql(connectionString,
    npgsql => npgsql.MigrationsAssembly("LedgerLens.ErrorCatalog.Migrations")));
builder.Services.AddScoped<ErrorMessageResolver>();
var app = builder.Build();
app.MapDefaultEndpoints("error-catalog-api");

app.MapGet("/internal/v1/error-messages/get-list", async (ErrorCatalogDbContext db, CancellationToken cancellationToken) =>
{
    var version = await db.States.AsNoTracking().Where(x => x.Id == 1)
        .Select(x => x.Version).SingleAsync(cancellationToken);
    var messages = await db.Messages.AsNoTracking()
        .OrderBy(x => x.Code).ThenBy(x => x.Culture)
        .Select(x => new PublishedErrorMessage(x.Code, x.Culture, x.Title, x.Detail, x.Version))
        .ToListAsync(cancellationToken);
    return Results.Ok(new { data = messages, meta = new { version } });
}).WithName("ErrorMessagesGetList");

app.MapPost("/v1/error-messages/get-one", async (
    ErrorMessageResolveRequest request, HttpContext context, ErrorMessageResolver resolver) =>
{
    if (string.IsNullOrWhiteSpace(request.Code) || request.Code.Length > 160 ||
        request.Values is { Length: > 8 } || request.Values?.Any(x => x is null || x.Length > 320) == true)
        return Results.BadRequest();
    var culture = request.Culture ?? context.Request.Headers.AcceptLanguage.ToString();
    var message = await resolver.ResolveAsync(request.Code, culture, request.Values ?? [], context.RequestAborted);
    return Results.Ok(new { data = message, meta = new { correlationId = context.TraceIdentifier } });
}).WithName("ErrorMessagesGetOne");

app.Run();
public partial class Program;
