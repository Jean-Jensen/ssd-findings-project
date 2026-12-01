using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Infrastructure.Postgres.Scaffolding;

public partial class AppDbContext
{
    private readonly FindingDetailsEncryption? _findingDetailsEncryption;

    public AppDbContext(DbContextOptions<AppDbContext> options, FindingDetailsEncryption findingDetailsEncryption)
        : this(options)
    {
        _findingDetailsEncryption = findingDetailsEncryption;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.ReplaceService<IModelCacheKeyFactory, FindingModelCacheKeyFactory>();
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        var encryption = _findingDetailsEncryption
            ?? throw new InvalidOperationException("Finding details encryption must be configured.");

        var finding = modelBuilder.Entity<Finding>();
        finding.Property(entity => entity.Details)
            .HasColumnType("text")
            .HasConversion(details => encryption.Encrypt(details), value => encryption.Decrypt(value));
        finding.ToTable(table => table.HasCheckConstraint("ck_findings_details_encrypted", "left(details, 3) = 'v1:'"));
    }

    private sealed class FindingModelCacheKeyFactory : IModelCacheKeyFactory
    {
        public object Create(DbContext context, bool designTime)
        {
            // The converter captures the encryption instance, so reuse the model only within that instance.
            return (context.GetType(), ((AppDbContext)context)._findingDetailsEncryption, designTime);
        }
    }
}
