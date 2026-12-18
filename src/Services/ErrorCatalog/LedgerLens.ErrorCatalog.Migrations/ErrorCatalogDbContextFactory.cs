using LedgerLens.ErrorCatalog.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LedgerLens.ErrorCatalog.Migrations;

public sealed class ErrorCatalogDbContextFactory : IDesignTimeDbContextFactory<ErrorCatalogDbContext>
{
    public ErrorCatalogDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__error-catalog-db")
            ?? throw new InvalidOperationException("Set ConnectionStrings__error-catalog-db before running ErrorCatalog database tooling.");
        var options = new DbContextOptionsBuilder<ErrorCatalogDbContext>()
            .UseNpgsql(connectionString, npgsql => npgsql.MigrationsAssembly(typeof(ErrorCatalogDbContextFactory).Assembly.FullName))
            .Options;
        return new ErrorCatalogDbContext(options);
    }
}
