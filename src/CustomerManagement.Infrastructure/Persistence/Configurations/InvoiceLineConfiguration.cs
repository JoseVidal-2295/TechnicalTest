using CustomerManagement.Domain.Invoicing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CustomerManagement.Infrastructure.Persistence.Configurations;

internal sealed class InvoiceLineConfiguration : IEntityTypeConfiguration<InvoiceLine>
{
    public void Configure(EntityTypeBuilder<InvoiceLine> builder)
    {
        builder.ToTable("InvoiceLines");
        builder.HasKey(line => line.Id);

        builder.Property(line => line.ItemCode)
            .HasMaxLength(InvoiceLine.ItemCodeMaxLength)
            .IsRequired();

        builder.Property(line => line.UnitPrice).HasPrecision(18, 2);
        builder.Property(line => line.TaxPercentage).HasPrecision(5, 2);
        builder.Property(line => line.SubTotal).HasPrecision(18, 2);
        builder.Property(line => line.TaxAmount).HasPrecision(18, 2);
        builder.Property(line => line.Total).HasPrecision(18, 2);
    }
}
