using LoyaltyStore.Api.Storage;
using LoyaltyStore.Business.Articles;
using LoyaltyStore.Business.Authentication;
using LoyaltyStore.Business.Customers;
using LoyaltyStore.Business.Purchases;
using LoyaltyStore.Business.Stores;

namespace LoyaltyStore.Api;

public static class BusinessServiceRegistration
{
    public static IServiceCollection AddBusinessLayer(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IImageStorage, LocalImageStorage>();
        services.AddScoped<IStoreService, StoreService>();
        services.AddScoped<IArticleService, ArticleService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IPurchaseService, PurchaseService>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<AdministratorInitializer>();

        return services;
    }

    public static async Task CreateAdministratorIfMissingAsync(this IServiceProvider serviceProvider)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var administratorInitializer = scope.ServiceProvider.GetRequiredService<AdministratorInitializer>();

        await administratorInitializer.CreateAdministratorIfMissingAsync(CancellationToken.None);
    }
}
