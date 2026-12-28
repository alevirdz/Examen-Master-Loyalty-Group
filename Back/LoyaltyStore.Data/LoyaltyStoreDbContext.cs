using LoyaltyStore.Data.Configurations;
using LoyaltyStore.Entities.Articles;
using LoyaltyStore.Entities.Customers;
using LoyaltyStore.Entities.Purchases;
using LoyaltyStore.Entities.Stores;
using Microsoft.EntityFrameworkCore;

namespace LoyaltyStore.Data;

public class LoyaltyStoreDbContext : DbContext
{
    public LoyaltyStoreDbContext(DbContextOptions<LoyaltyStoreDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Store> Stores => Set<Store>();

    public DbSet<Article> Articles => Set<Article>();

    public DbSet<ArticleStore> ArticleStores => Set<ArticleStore>();

    public DbSet<CustomerArticle> CustomerArticles => Set<CustomerArticle>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LoyaltyStoreDbContext).Assembly);
    }
}
