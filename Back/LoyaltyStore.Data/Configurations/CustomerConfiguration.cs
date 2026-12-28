using LoyaltyStore.Entities.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoyaltyStore.Data.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(customer => customer.Id);
        builder.Property(customer => customer.Id).ValueGeneratedNever();
        builder.Property(customer => customer.FirstName).HasMaxLength(100);
        builder.Property(customer => customer.LastName).HasMaxLength(150);
        builder.Property(customer => customer.Address).HasMaxLength(300);
        builder.Property(customer => customer.Email).HasMaxLength(256);
        builder.Property(customer => customer.PasswordHash).HasMaxLength(500);
        builder.Property(customer => customer.Role).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(customer => customer.Email).IsUnique();
    }
}
