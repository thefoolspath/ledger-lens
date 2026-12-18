using LedgerLens.IdentityAccessDemo.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace LedgerLens.IdentityAccessDemo.Database;

public sealed class IdentityAccessDemoDbContext(DbContextOptions<IdentityAccessDemoDbContext> options) : DbContext(options)
{
    public DbSet<UserRecord> Users => Set<UserRecord>();
    public DbSet<ErrorMessageRecord> ErrorMessages => Set<ErrorMessageRecord>();
    public DbSet<ErrorMessageRevisionRecord> ErrorMessageRevisions => Set<ErrorMessageRevisionRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var users = modelBuilder.Entity<UserRecord>();
        users.ToTable("users");
        users.HasKey(x => x.Id);
        users.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        users.Property(x => x.Email).HasColumnName("email").HasMaxLength(320).IsRequired();
        users.Property(x => x.NormalizedEmail).HasColumnName("normalized_email").HasMaxLength(320).IsRequired();
        users.Property(x => x.CreateRequestId).HasColumnName("create_request_id").IsRequired();
        users.Property(x => x.DisplayName).HasColumnName("display_name").HasMaxLength(200).IsRequired();
        users.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
        users.HasIndex(x => x.NormalizedEmail).IsUnique();
        users.HasIndex(x => x.CreateRequestId).IsUnique();

        var messages = modelBuilder.Entity<ErrorMessageRecord>();
        messages.ToTable("error_messages");
        messages.HasKey(x => new { x.Code, x.Culture });
        messages.Property(x => x.Code).HasColumnName("code").HasMaxLength(160).IsRequired();
        messages.Property(x => x.Culture).HasColumnName("culture").HasMaxLength(10).IsRequired();
        messages.Property(x => x.Title).HasColumnName("title").HasMaxLength(300).IsRequired();
        messages.Property(x => x.Detail).HasColumnName("detail").HasMaxLength(2000).IsRequired();
        messages.Property(x => x.Version).HasColumnName("version").IsRequired();
        messages.Property(x => x.UpdatedAt).HasColumnName("updated_at").IsRequired();

        var revisions = modelBuilder.Entity<ErrorMessageRevisionRecord>();
        revisions.ToTable("error_message_revisions");
        revisions.HasKey(x => x.Id);
        revisions.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        revisions.Property(x => x.Code).HasColumnName("code").HasMaxLength(160).IsRequired();
        revisions.Property(x => x.Culture).HasColumnName("culture").HasMaxLength(10).IsRequired();
        revisions.Property(x => x.Title).HasColumnName("title").HasMaxLength(300).IsRequired();
        revisions.Property(x => x.Detail).HasColumnName("detail").HasMaxLength(2000).IsRequired();
        revisions.Property(x => x.Version).HasColumnName("version").IsRequired();
        revisions.Property(x => x.Editor).HasColumnName("editor").HasMaxLength(100).IsRequired();
        revisions.Property(x => x.UpdatedAt).HasColumnName("updated_at").IsRequired();
        revisions.HasIndex(x => new { x.Code, x.Culture, x.Version }).IsUnique();
    }
}
