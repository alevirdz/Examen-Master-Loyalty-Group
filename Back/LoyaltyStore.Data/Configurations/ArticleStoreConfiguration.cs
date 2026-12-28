using LoyaltyStore.Entities.Articles;
using LoyaltyStore.Entities.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoyaltyStore.Data.Configurations;

public class ArticleStoreConfiguration : IEntityTypeConfiguration<ArticleStore>
{
    public void Configure(EntityTypeBuilder<ArticleStore> builder)
    {
        builder.ToTable("ArticleStores");
        builder.HasKey(articleStore => new { articleStore.ArticleId, articleStore.StoreId });

        builder.HasOne<Store>()
            .WithMany()
            .HasForeignKey(articleStore => articleStore.StoreId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
