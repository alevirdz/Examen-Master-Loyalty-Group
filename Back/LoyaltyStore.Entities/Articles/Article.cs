using LoyaltyStore.Entities.Common;

namespace LoyaltyStore.Entities.Articles;

public class Article
{
    private readonly List<ArticleStore> _articleStores = new();

    private Article()
    {
    }

    public Article(string code, string description, decimal price, int stock)
    {
        Id = Guid.CreateVersion7();
        UpdateDetails(code, description, price, stock);
    }

    public Guid Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public decimal Price { get; private set; }

    public string? ImagePath { get; private set; }

    public int Stock { get; private set; }

    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public IReadOnlyCollection<ArticleStore> ArticleStores => _articleStores.AsReadOnly();

    public void UpdateDetails(string code, string description, decimal price, int stock)
    {
        Code = Guard.RequireText(code, nameof(Code)).ToUpperInvariant();
        Description = Guard.RequireText(description, nameof(Description));
        Price = Guard.RequirePositive(price, nameof(Price));
        Stock = Guard.RequireNonNegative(stock, nameof(Stock));
    }

    public void ChangeImage(string imagePath)
    {
        ImagePath = Guard.RequireText(imagePath, nameof(ImagePath));
    }

    public void DecreaseStock(int quantity)
    {
        Guard.RequirePositive(quantity, nameof(quantity));

        if (quantity > Stock)
        {
            throw new DomainException($"Stock insuficiente de {Description}, disponibles: {Stock}");
        }

        Stock -= quantity;
    }

    public void AssignToStores(IReadOnlyCollection<Guid> storeIds, DateTime assignedAt)
    {
        _articleStores.RemoveAll(articleStore => !storeIds.Contains(articleStore.StoreId));

        var newStoreIds = storeIds
            .Distinct()
            .Except(_articleStores.Select(articleStore => articleStore.StoreId))
            .ToList();

        _articleStores.AddRange(newStoreIds.Select(storeId => new ArticleStore(storeId, assignedAt)));
    }
}
