using CustomerManagement.Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CustomerManagement.Infrastructure.Persistence.Configurations;

internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(customer => customer.Id);

        builder.Property(customer => customer.Name)
            .HasMaxLength(Customer.NameMaxLength)
            .IsRequired();

        builder.Property(customer => customer.Address)
            .HasMaxLength(Customer.AddressMaxLength)
            .IsRequired();

        builder.HasOne(customer => customer.CustomerType)
            .WithMany()
            .HasForeignKey(customer => customer.CustomerTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
