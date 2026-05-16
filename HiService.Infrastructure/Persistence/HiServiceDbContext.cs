using HiService.Domain.Audit;
using HiService.Domain.Identifiers;
using HiService.Domain.Organisations;
using HiService.Domain.Security;
using HiService.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace HiService.Infrastructure.Persistence;

public sealed class HiServiceDbContext : DbContext
{
    public HiServiceDbContext(DbContextOptions<HiServiceDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Organisation> Organisations => Set<Organisation>();
    public DbSet<IdentifierRequest> IdentifierRequests => Set<IdentifierRequest>();
    public DbSet<IdentifierResponse> IdentifierResponses => Set<IdentifierResponse>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<CertificateRecord> Certificates => Set<CertificateRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("hi");

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasIndex(x => x.SubjectId).IsUnique();
            entity.Property(x => x.SubjectId).HasMaxLength(200).IsRequired();
            entity.Property(x => x.DisplayName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.OrganisationId).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Role).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Organisation>(entity =>
        {
            entity.ToTable("organisations");
            entity.HasIndex(x => x.Hpio).IsUnique();
            entity.Property(x => x.Hpio).HasMaxLength(16).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<IdentifierRequest>(entity =>
        {
            entity.ToTable("identifier_requests");
            entity.Property(x => x.IdentifierType).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(x => x.RequestPayload).HasColumnType("jsonb").IsRequired();
            entity.Property(x => x.OrganisationId).HasMaxLength(50).IsRequired();
            entity.Property(x => x.UserId).HasMaxLength(200).IsRequired();
            entity.Property(x => x.CorrelationId).HasMaxLength(100).IsRequired();
            entity.Property(x => x.SourceIp).HasMaxLength(64).IsRequired();
            entity.HasOne(x => x.Response)
                .WithOne(x => x.IdentifierRequest)
                .HasForeignKey<IdentifierResponse>(x => x.IdentifierRequestId);
        });

        modelBuilder.Entity<IdentifierResponse>(entity =>
        {
            entity.ToTable("identifier_responses");
            entity.Property(x => x.Identifier).HasMaxLength(32);
            entity.Property(x => x.ResponsePayload).HasColumnType("xml").IsRequired();
            entity.Property(x => x.FaultCode).HasMaxLength(200);
            entity.Property(x => x.FaultReason).HasMaxLength(1000);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("audit_logs");
            entity.HasIndex(x => x.CorrelationId);
            entity.Property(x => x.UserId).HasMaxLength(200).IsRequired();
            entity.Property(x => x.OrganisationId).HasMaxLength(50).IsRequired();
            entity.Property(x => x.RequestType).HasMaxLength(100).IsRequired();
            entity.Property(x => x.CorrelationId).HasMaxLength(100).IsRequired();
            entity.Property(x => x.SourceIp).HasMaxLength(64).IsRequired();
        });

        modelBuilder.Entity<CertificateRecord>(entity =>
        {
            entity.ToTable("certificates");
            entity.HasIndex(x => x.Thumbprint).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Thumbprint).HasMaxLength(128).IsRequired();
            entity.Property(x => x.Purpose).HasMaxLength(100).IsRequired();
        });
    }
}
