using System.ComponentModel.DataAnnotations;

namespace LoyaltyStore.Business.Purchases;

public record PurchaseRequest([Required, MinLength(1)] IReadOnlyList<PurchaseItemRequest> Items);

public record PurchaseItemRequest(Guid ArticleId, [Range(1, 1000)] int Quantity);
