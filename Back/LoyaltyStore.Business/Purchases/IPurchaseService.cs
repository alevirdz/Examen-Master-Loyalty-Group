namespace LoyaltyStore.Business.Purchases;

public interface IPurchaseService
{
    Task PurchaseArticlesAsync(Guid customerId, PurchaseRequest request, CancellationToken cancellationToken);
}
