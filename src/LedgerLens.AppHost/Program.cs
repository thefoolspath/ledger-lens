using Aspire.Hosting.ApplicationModel;
using Microsoft.Extensions.Configuration;
using System.Reflection;

var builder = DistributedApplication.CreateBuilder(args);
builder.Configuration.AddUserSecrets(Assembly.GetExecutingAssembly(), optional: true);
builder.Configuration.AddCommandLine(args);

var usePersistentVolumes = !bool.TryParse(
    builder.Configuration["LedgerLens:Runtime:UsePersistentVolumes"],
    out var configuredUsePersistentVolumes) || configuredUsePersistentVolumes;
var postgresPassword = usePersistentVolumes
    ? builder.AddParameter("postgres-password", secret: true)
    : builder.AddParameter("postgres-password", new GenerateParameterDefault(), secret: true);
var postgres = builder.AddPostgres("postgres", password: postgresPassword)
    .WithImage("postgres", "18.4");

var portfolioDatabase = postgres.AddDatabase("portfolio-db", "ledgerlens_portfolio");
var marketDatabase = postgres.AddDatabase("market-db", "ledgerlens_market");
var slipDatabase = postgres.AddDatabase("slip-db", "ledgerlens_slip");
var researchDatabase = postgres.AddDatabase("research-db", "ledgerlens_research");
var operationsDatabase = postgres.AddDatabase("operations-db", "ledgerlens_operations");
var identityDatabase = postgres.AddDatabase("identity-demo-db", "ledgerlens_identity_demo");
var errorCatalogDatabase = postgres.AddDatabase("error-catalog-db", "ledgerlens_error_catalog");

var messaging = builder.AddNats("messaging")
    .WithJetStream();
var fixedUserId = builder.AddParameter("fixed-user-id", secret: true);
var fixedUserEmail = builder.AddParameter("fixed-user-email", secret: true);

if (usePersistentVolumes)
{
    postgres.WithDataVolume("ledgerlens-postgres-data");
    messaging.WithDataVolume("ledgerlens-nats-data");
}

var portfolioMigrations = builder.AddProject<Projects.LedgerLens_PortfolioCore_Migrations>("portfolio-migrations")
    .WithReference(portfolioDatabase)
    .WaitFor(portfolioDatabase);
var identityMigrations = builder.AddProject<Projects.LedgerLens_IdentityAccessDemo_Migrations>("identity-demo-migrations")
    .WithReference(identityDatabase)
    .WaitFor(identityDatabase);
var errorCatalogMigrations = builder.AddProject<Projects.LedgerLens_ErrorCatalog_Migrations>("error-catalog-migrations")
    .WithReference(errorCatalogDatabase)
    .WaitFor(errorCatalogDatabase);
var errorCatalog = builder.AddProject<Projects.LedgerLens_ErrorCatalog_Api>("error-catalog-api")
    .WithReference(errorCatalogDatabase)
    .WaitForCompletion(errorCatalogMigrations)
    .WithHttpHealthCheck("/health");
var identity = builder.AddProject<Projects.LedgerLens_IdentityAccessDemo_Api>("identity-demo-api")
    .WithReference(identityDatabase).WithReference(errorCatalog)
    .WaitForCompletion(identityMigrations)
    .WithHttpHealthCheck("/health");
var portfolio = builder.AddProject<Projects.LedgerLens_PortfolioCore_Api>("portfolio-api")
    .WithReference(portfolioDatabase).WithReference(messaging).WithReference(errorCatalog)
    .WithEnvironment("LedgerLens__FixedUser__Id", fixedUserId)
    .WithEnvironment("LedgerLens__FixedUser__Email", fixedUserEmail)
    .WaitForCompletion(portfolioMigrations).WaitFor(messaging)
    .WithHttpHealthCheck("/health");
var market = builder.AddProject<Projects.LedgerLens_MarketData_Api>("market-api")
    .WithReference(marketDatabase).WithReference(messaging).WithReference(errorCatalog)
    .WaitFor(marketDatabase).WaitFor(messaging)
    .WithHttpHealthCheck("/health");
var slips = builder.AddProject<Projects.LedgerLens_SlipImport_Api>("slip-api")
    .WithReference(slipDatabase).WithReference(messaging).WithReference(errorCatalog)
    .WaitFor(slipDatabase).WaitFor(messaging)
    .WithHttpHealthCheck("/health");
var research = builder.AddProject<Projects.LedgerLens_Research_Api>("research-api")
    .WithReference(researchDatabase).WithReference(messaging).WithReference(errorCatalog)
    .WaitFor(researchDatabase).WaitFor(messaging)
    .WithHttpHealthCheck("/health");
var operations = builder.AddProject<Projects.LedgerLens_Operations_Api>("operations-api")
    .WithReference(operationsDatabase).WithReference(messaging).WithReference(errorCatalog)
    .WaitFor(operationsDatabase).WaitFor(messaging)
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.LedgerLens_SlipImport_Worker>("slip-worker")
    .WithReference(slipDatabase).WithReference(messaging)
    .WaitFor(slipDatabase).WaitFor(messaging)
    .WithHttpHealthCheck("/health");

var gateway = builder.AddProject<Projects.LedgerLens_Gateway>("gateway")
    .WithExternalHttpEndpoints()
    .WithReference(portfolio).WithReference(market).WithReference(slips)
    .WithReference(research).WithReference(operations).WithReference(identity).WithReference(errorCatalog)
    .WaitFor(identity)
    .WithHttpHealthCheck("/health");

builder.AddJavaScriptApp("web", "../../web/ledgerlens-web")
    .WithRunScript("start")
    .WithHttpEndpoint(targetPort: 4200, name: "http")
    .WithReference(gateway)
    .WaitFor(gateway)
    .WithHttpHealthCheck("/")
    .WithExternalHttpEndpoints();

builder.Build().Run();
