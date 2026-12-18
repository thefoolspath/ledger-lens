using Microsoft.EntityFrameworkCore;

namespace LedgerLens.ErrorCatalog.Database;

public sealed class ErrorCatalogDbContext(DbContextOptions<ErrorCatalogDbContext> options) : DbContext(options)
{
    public DbSet<ErrorMessageRecord> Messages => Set<ErrorMessageRecord>();
    public DbSet<ErrorMessageRevisionRecord> Revisions => Set<ErrorMessageRevisionRecord>();
    public DbSet<CatalogStateRecord> States => Set<CatalogStateRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var messages = modelBuilder.Entity<ErrorMessageRecord>();
        messages.ToTable("error_messages");
        messages.HasKey(x => new { x.Code, x.Culture });
        messages.Property(x => x.Code).HasColumnName("code").HasMaxLength(160);
        messages.Property(x => x.Culture).HasColumnName("culture").HasMaxLength(10);
        messages.Property(x => x.Title).HasColumnName("title").HasMaxLength(300).IsRequired();
        messages.Property(x => x.Detail).HasColumnName("detail").HasMaxLength(2000).IsRequired();
        messages.Property(x => x.Version).HasColumnName("version");
        messages.Property(x => x.UpdatedAt).HasColumnName("updated_at");

        var revisions = modelBuilder.Entity<ErrorMessageRevisionRecord>();
        revisions.ToTable("error_message_revisions");
        revisions.HasKey(x => x.Id);
        revisions.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        revisions.Property(x => x.Code).HasColumnName("code").HasMaxLength(160).IsRequired();
        revisions.Property(x => x.Culture).HasColumnName("culture").HasMaxLength(10).IsRequired();
        revisions.Property(x => x.Title).HasColumnName("title").HasMaxLength(300).IsRequired();
        revisions.Property(x => x.Detail).HasColumnName("detail").HasMaxLength(2000).IsRequired();
        revisions.Property(x => x.Version).HasColumnName("version");
        revisions.Property(x => x.Editor).HasColumnName("editor").HasMaxLength(100).IsRequired();
        revisions.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        revisions.HasIndex(x => new { x.Code, x.Culture, x.Version }).IsUnique();

        var states = modelBuilder.Entity<CatalogStateRecord>();
        states.ToTable("catalog_state");
        states.HasKey(x => x.Id);
        states.Property(x => x.Id).HasColumnName("id");
        states.Property(x => x.Version).HasColumnName("version");
    }
}
