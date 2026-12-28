using LoyaltyStore.Entities.Articles;
using LoyaltyStore.Entities.Customers;
using LoyaltyStore.Entities.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoyaltyStore.Data.Configurations;

public class CustomerArticleConfiguration : IEntityTypeConfiguration<CustomerArticle>
{
    public void Configure(EntityTypeBuilder<CustomerArticle> builder)
    {
        builder.ToTable("CustomerArticles");
        builder.HasKey(customerArticle => customerArticle.Id);
        builder.Property(customerArticle => customerArticle.Id).ValueGeneratedNever();
        builder.Property(customerArticle => customerArticle.UnitPrice).HasPrecision(18, 2);

        builder.HasOne<Customer>()
            .WithMany()
            .HasForeignKey(customerArticle => customerArticle.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Article>()
            .WithMany()
            .HasForeignKey(customerArticle => customerArticle.ArticleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
