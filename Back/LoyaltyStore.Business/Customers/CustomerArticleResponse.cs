namespace LoyaltyStore.Business.Customers;

public record CustomerArticleResponse(
    Guid Id,
    Guid ArticleId,
    string ArticleCode,
    string ArticleDescription,
    int Quantity,
    decimal UnitPrice,
    DateTime PurchasedAt);
