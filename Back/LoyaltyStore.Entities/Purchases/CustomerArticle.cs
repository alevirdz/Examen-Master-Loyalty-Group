using LoyaltyStore.Entities.Common;

namespace LoyaltyStore.Entities.Purchases;

public class CustomerArticle
{
    private CustomerArticle()
    {
    }

    public CustomerArticle(Guid customerId, Guid articleId, int quantity, decimal unitPrice, DateTime purchasedAt)
    {
        Id = Guid.CreateVersion7();
        CustomerId = customerId;
        ArticleId = articleId;
        Quantity = Guard.RequirePositive(quantity, nameof(Quantity));
        UnitPrice = Guard.RequirePositive(unitPrice, nameof(UnitPrice));
        PurchasedAt = purchasedAt;
    }

    public Guid Id { get; private set; }

    public Guid CustomerId { get; private set; }

    public Guid ArticleId { get; private set; }

    public int Quantity { get; private set; }

    public decimal UnitPrice { get; private set; }

    public DateTime PurchasedAt { get; private set; }

    public decimal CalculateTotal()
    {
        return Quantity * UnitPrice;
    }
}
