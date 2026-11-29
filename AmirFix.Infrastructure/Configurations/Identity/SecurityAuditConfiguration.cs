using AmirFix.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace AmirFix.Infrastructure.Persistence.Configurations.Identity;

public sealed class SecurityAuditConfiguration : IEntityTypeConfiguration<SecurityAudit>
{
    public void Configure(EntityTypeBuilder<SecurityAudit> builder)
    {
        builder.ToTable("SecurityAudits"); builder.HasKey(x => x.Id);
        builder.Property(x => x.Action).IsRequired().HasMaxLength(100);
        builder.Property(x => x.EntityName).IsRequired().HasMaxLength(150);
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.SetNull);
    }
}