using EcobinPaymentService.Repository.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcobinPaymentService.Repository.Persistence.Configurations;

public class PaymentConfiguration
    : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("payments");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(p => p.BidId)
            .HasColumnName("bid_id")
            .HasColumnType("uuid")
            .IsRequired();

        builder.Property(p => p.SellerId)
            .HasColumnName("seller_id")
            .IsRequired();

        builder.Property(p => p.BuyerId)
            .HasColumnName("buyer_id")
            .IsRequired();

        builder.Property(p => p.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(p => p.ActivatedAt)
            .HasColumnName("activated_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired(false);

        builder.Property(p => p.CompletedAt)
            .HasColumnName("completed_at")
            .HasColumnType("timestamp with time zone")
            .IsRequired(false);

        builder.HasIndex(p => p.BidId)
            .IsUnique();

        builder.HasIndex(p => p.SellerId);

        builder.HasIndex(p => p.BuyerId);
    }
}
