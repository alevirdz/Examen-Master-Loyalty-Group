using LoyaltyStore.Entities.Articles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoyaltyStore.Data.Configurations;

public class ArticleConfiguration : IEntityTypeConfiguration<Article>
{
    public void Configure(EntityTypeBuilder<Article> builder)
    {
        builder.ToTable("Articles");
        builder.HasKey(article => article.Id);
        builder.Property(article => article.Id).ValueGeneratedNever();
        builder.Property(article => article.Code).HasMaxLength(50);
        builder.Property(article => article.Description).HasMaxLength(500);
        builder.Property(article => article.Price).HasPrecision(18, 2);
        builder.Property(article => article.ImagePath).HasMaxLength(500);
        builder.Property(article => article.RowVersion).IsRowVersion();
        builder.HasIndex(article => article.Code).IsUnique();

        builder.HasMany(article => article.ArticleStores)
            .WithOne()
            .HasForeignKey(articleStore => articleStore.ArticleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
