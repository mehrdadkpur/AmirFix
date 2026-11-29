using AmirFix.Domain.Entities.Repair;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace AmirFix.Infrastructure.Persistence.Configurations;

public sealed class RepairDiagnosisConfiguration : IEntityTypeConfiguration<RepairDiagnosis>
{
    public void Configure(EntityTypeBuilder<RepairDiagnosis> builder)
    {
        builder.ToTable("RepairDiagnoses");
        builder.HasKey(x => x.Id);
    }
}