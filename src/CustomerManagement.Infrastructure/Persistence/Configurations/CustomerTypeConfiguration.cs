using CustomerManagement.Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CustomerManagement.Infrastructure.Persistence.Configurations;

internal sealed class CustomerTypeConfiguration : IEntityTypeConfiguration<CustomerType>
{
    public void Configure(EntityTypeBuilder<CustomerType> builder)
    {
        builder.ToTable("CustomerTypes");
        builder.HasKey(customerType => customerType.Id);

        builder.Property(customerType => customerType.Description)
            .HasMaxLength(CustomerType.DescriptionMaxLength)
            .IsRequired();

        builder.HasIndex(customerType => customerType.Description).IsUnique();
    }
}
