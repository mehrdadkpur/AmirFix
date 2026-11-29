using AmirFix.Domain.Entities.Repair;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace AmirFix.Infrastructure.Persistence.Configurations;

public sealed class RepairDeviceConfiguration : IEntityTypeConfiguration<RepairDevice>
{
    public void Configure(EntityTypeBuilder<RepairDevice> builder)
    {
        builder.ToTable("RepairDevices");
        builder.HasKey(x => x.Id);
    }
}