using LoyaltyStore.Business.Articles;

namespace LoyaltyStore.Api.Storage;

public class LocalImageStorage : IImageStorage
{
    public const string RequestPath = "/images";

    private readonly string _imagesDirectory;

    public LocalImageStorage(IWebHostEnvironment environment)
    {
        _imagesDirectory = GetImagesDirectory(environment);
    }

    public static string GetImagesDirectory(IWebHostEnvironment environment)
    {
        return Path.Combine(environment.ContentRootPath, "uploads");
    }

    public async Task<string> SaveAsync(Stream content, string fileExtension, CancellationToken cancellationToken)
    {
        var fileName = $"{Guid.NewGuid():N}{fileExtension}";

        await using var file = File.Create(Path.Combine(_imagesDirectory, fileName));
        await content.CopyToAsync(file, cancellationToken);

        return $"{RequestPath}/{fileName}";
    }

    public void Delete(string imagePath)
    {
        File.Delete(Path.Combine(_imagesDirectory, Path.GetFileName(imagePath)));
    }
}
