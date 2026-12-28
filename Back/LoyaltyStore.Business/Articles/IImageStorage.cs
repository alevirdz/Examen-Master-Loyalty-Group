namespace LoyaltyStore.Business.Articles;

public interface IImageStorage
{
    Task<string> SaveAsync(Stream content, string fileExtension, CancellationToken cancellationToken);

    void Delete(string imagePath);
}
