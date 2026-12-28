namespace LoyaltyStore.Entities.Articles;

public class ArticleStore
{
    private ArticleStore()
    {
    }

    internal ArticleStore(Guid storeId, DateTime assignedAt)
    {
        StoreId = storeId;
        AssignedAt = assignedAt;
    }

    public Guid ArticleId { get; private set; }

    public Guid StoreId { get; private set; }

    public DateTime AssignedAt { get; private set; }
}
