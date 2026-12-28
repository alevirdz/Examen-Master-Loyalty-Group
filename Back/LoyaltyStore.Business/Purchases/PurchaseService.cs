using LoyaltyStore.Business.Articles;
using LoyaltyStore.Business.Common;
using LoyaltyStore.Entities.Purchases;

namespace LoyaltyStore.Business.Purchases;

public class PurchaseService : IPurchaseService
{
    private readonly IArticleRepository _articleRepository;
    private readonly ICustomerArticleRepository _customerArticleRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public PurchaseService(
        IArticleRepository articleRepository,
        ICustomerArticleRepository customerArticleRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _articleRepository = articleRepository;
        _customerArticleRepository = customerArticleRepository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task PurchaseArticlesAsync(
        Guid customerId,
        PurchaseRequest request,
        CancellationToken cancellationToken)
    {
        var purchasedAt = _timeProvider.GetUtcNow().UtcDateTime;

        foreach (var item in request.Items)
        {
            await AddPurchasedArticleAsync(customerId, item, purchasedAt, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task AddPurchasedArticleAsync(
        Guid customerId,
        PurchaseItemRequest item,
        DateTime purchasedAt,
        CancellationToken cancellationToken)
    {
        var article = await _articleRepository.FindByIdAsync(item.ArticleId, cancellationToken)
            ?? throw new NotFoundException("Uno de los artículos del carrito ya no existe");

        article.DecreaseStock(item.Quantity);

        _customerArticleRepository.Add(
            new CustomerArticle(customerId, article.Id, item.Quantity, article.Price, purchasedAt));
    }
}
