using LoyaltyStore.Business.Articles;
using LoyaltyStore.Business.Common;
using LoyaltyStore.Business.Customers;
using LoyaltyStore.Business.Purchases;
using LoyaltyStore.Business.Stores;
using LoyaltyStore.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LoyaltyStore.Data;

public static class DataServiceRegistration
{
    public static IServiceCollection AddDataLayer(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<LoyaltyStoreDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IStoreRepository, StoreRepository>();
        services.AddScoped<IArticleRepository, ArticleRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ICustomerArticleRepository, CustomerArticleRepository>();

        return services;
    }

    public static async Task ApplyMigrationsAsync(this IServiceProvider serviceProvider)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<LoyaltyStoreDbContext>();

        await context.Database.MigrateAsync();
    }
}
