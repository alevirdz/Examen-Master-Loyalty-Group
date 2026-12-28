using LoyaltyStore.Business.Common;
using LoyaltyStore.Business.Stores;
using LoyaltyStore.Entities.Articles;

namespace LoyaltyStore.Business.Articles;

public class ArticleService : IArticleService
{
    private readonly IArticleRepository _articleRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly IImageStorage _imageStorage;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public ArticleService(
        IArticleRepository articleRepository,
        IStoreRepository storeRepository,
        IImageStorage imageStorage,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _articleRepository = articleRepository;
        _storeRepository = storeRepository;
        _imageStorage = imageStorage;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<ArticleResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var articles = await _articleRepository.GetAllAsync(cancellationToken);

        return articles.Select(ArticleResponse.FromArticle).ToList();
    }

    public async Task<ArticleResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var article = await GetArticleOrThrowAsync(id, cancellationToken);

        return ArticleResponse.FromArticle(article);
    }

    public async Task<ArticleResponse> CreateAsync(ArticleRequest request, CancellationToken cancellationToken)
    {
        var article = new Article(request.Code, request.Description, request.Price, request.Stock);

        await EnsureCodeIsAvailableAsync(article.Code, article.Id, cancellationToken);
        await EnsureStoresExistAsync(request.StoreIds, cancellationToken);

        article.AssignToStores(request.StoreIds, GetCurrentDate());
        _articleRepository.Add(article);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ArticleResponse.FromArticle(article);
    }

    public async Task<ArticleResponse> UpdateAsync(Guid id, ArticleRequest request, CancellationToken cancellationToken)
    {
        var article = await GetArticleOrThrowAsync(id, cancellationToken);

        article.UpdateDetails(request.Code, request.Description, request.Price, request.Stock);

        await EnsureCodeIsAvailableAsync(article.Code, article.Id, cancellationToken);
        await EnsureStoresExistAsync(request.StoreIds, cancellationToken);

        article.AssignToStores(request.StoreIds, GetCurrentDate());
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ArticleResponse.FromArticle(article);
    }

    public async Task<ArticleResponse> ChangeImageAsync(
        Guid id,
        Stream content,
        string fileExtension,
        CancellationToken cancellationToken)
    {
        var article = await GetArticleOrThrowAsync(id, cancellationToken);
        var previousImagePath = article.ImagePath;

        article.ChangeImage(await _imageStorage.SaveAsync(content, fileExtension, cancellationToken));
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        DeleteImageIfExists(previousImagePath);

        return ArticleResponse.FromArticle(article);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var article = await GetArticleOrThrowAsync(id, cancellationToken);

        if (await _articleRepository.HasPurchasesAsync(id, cancellationToken))
        {
            throw new ConflictException("No se puede eliminar un artículo con compras");
        }

        _articleRepository.Remove(article);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        DeleteImageIfExists(article.ImagePath);
    }

    private async Task<Article> GetArticleOrThrowAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _articleRepository.FindByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("No se encontró el artículo");
    }

    private async Task EnsureCodeIsAvailableAsync(string code, Guid articleId, CancellationToken cancellationToken)
    {
        if (await _articleRepository.IsCodeUsedByAnotherArticleAsync(code, articleId, cancellationToken))
        {
            throw new ConflictException($"Ya existe un artículo con el código {code}");
        }
    }

    private async Task EnsureStoresExistAsync(IReadOnlyCollection<Guid> storeIds, CancellationToken cancellationToken)
    {
        var existingStoreIds = await _storeRepository.GetExistingIdsAsync(storeIds, cancellationToken);

        if (storeIds.Except(existingStoreIds).Any())
        {
            throw new NotFoundException("No se encontró una de las tiendas seleccionadas");
        }
    }

    private void DeleteImageIfExists(string? imagePath)
    {
        if (imagePath is not null)
        {
            _imageStorage.Delete(imagePath);
        }
    }

    private DateTime GetCurrentDate()
    {
        return _timeProvider.GetUtcNow().UtcDateTime;
    }
}
