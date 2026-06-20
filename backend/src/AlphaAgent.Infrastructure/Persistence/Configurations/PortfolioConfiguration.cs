using AlphaAgent.Domain.Portfolios;
using AlphaAgent.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlphaAgent.Infrastructure.Persistence.Configurations;

internal sealed class PortfolioConfiguration : IEntityTypeConfiguration<Portfolio>
{
    public void Configure(EntityTypeBuilder<Portfolio> builder)
    {
        builder.ToTable("portfolios");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();
        builder.Ignore(p => p.DomainEvents);

        builder.Property(p => p.Name).IsRequired().HasMaxLength(128);
        builder.Property(p => p.CreatedOnUtc).IsRequired();

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        ConfigureStrategy(builder);
        ConfigureHoldings(builder);
    }

    private static void ConfigureStrategy(EntityTypeBuilder<Portfolio> builder)
    {
        // StrategyConfig is a value object, so map it as an inline complex type
        // (columns on the portfolios table) rather than an owned entity with its
        // own identity.
        builder.ComplexProperty(p => p.Strategy, strategy =>
        {
            strategy.Property(s => s.Type).HasConversion<string>().HasColumnName("Strategy").HasMaxLength(20);
            strategy.Property(s => s.StartingCash).HasColumnName("StartingCash").HasPrecision(18, 2);
            strategy.Property(s => s.MaxPositionFraction).HasColumnName("MaxPositionFraction").HasPrecision(5, 4);
        });
    }

    private static void ConfigureHoldings(EntityTypeBuilder<Portfolio> builder)
    {
        builder.HasMany(p => p.Holdings)
            .WithOne()
            .HasForeignKey(h => h.PortfolioId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(p => p.Holdings)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
