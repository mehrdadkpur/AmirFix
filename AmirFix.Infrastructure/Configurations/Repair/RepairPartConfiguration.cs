using AmirFix.Domain.Entities.Repair;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace AmirFix.Infrastructure.Persistence.Configurations;

public sealed class RepairPartConfiguration : IEntityTypeConfiguration<RepairPart>
{
    public void Configure(EntityTypeBuilder<RepairPart> builder)
    {
        builder.ToTable("RepairParts");
        builder.HasKey(x => x.Id);
    }
}