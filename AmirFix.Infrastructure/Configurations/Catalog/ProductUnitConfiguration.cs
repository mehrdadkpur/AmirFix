using AmirFix.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace AmirFix.Infrastructure.Persistence.Configurations;

public sealed class ProductUnitConfiguration : IEntityTypeConfiguration<ProductUnit>
{
    public void Configure(EntityTypeBuilder<ProductUnit> builder)
    {
        builder.ToTable("ProductUnits");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
           .HasMaxLength(100)
           .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(200);

        builder.HasMany(x => x.Products)
            .WithOne(x => x.ProductUnit)
            .HasForeignKey(x => x.Id)
            .OnDelete(DeleteBehavior.Restrict);
    }
}