using AlphaAgent.Domain.Portfolios;
using AlphaAgent.Domain.Trading;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlphaAgent.Infrastructure.Persistence.Configurations;

internal sealed class HoldingConfiguration : IEntityTypeConfiguration<Holding>
{
    public void Configure(EntityTypeBuilder<Holding> builder)
    {
        builder.ToTable("holdings");
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Id).ValueGeneratedNever();
        builder.Ignore(h => h.DomainEvents);

        builder.Property(h => h.Ticker)
            .HasConversion(ticker => ticker.Symbol, symbol => Ticker.From(symbol))
            .HasColumnName("Ticker")
            .HasMaxLength(Ticker.MaxLength)
            .IsRequired();

        builder.Property(h => h.Quantity).HasPrecision(18, 6).IsRequired();

        builder.HasIndex(h => new { h.PortfolioId, h.Ticker }).IsUnique();
    }
}
