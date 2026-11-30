using AmirFix.Domain.Entities.Finance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AmirFix.Infrastructure.Persistence.Configurations;

public sealed class FinanceAccountTransactionConfiguration : IEntityTypeConfiguration<FinanceAccountTransaction>
{
    public void Configure(EntityTypeBuilder<FinanceAccountTransaction> builder)
    {
        builder.ToTable("FinanceAccountTransactions");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.FinanceAccountId, x.TransactionDate });
        builder.Property(x => x.Amount).HasPrecision(18, 2);
        builder.HasOne<FinanceAccount>().WithMany().HasForeignKey(x => x.FinanceAccountId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.Description).HasMaxLength(500);
    }
}
