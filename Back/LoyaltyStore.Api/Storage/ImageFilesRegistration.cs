using Microsoft.Extensions.FileProviders;

namespace LoyaltyStore.Api.Storage;

public static class ImageFilesRegistration
{
    public static WebApplication UseArticleImages(this WebApplication app)
    {
        var imagesDirectory = LocalImageStorage.GetImagesDirectory(app.Environment);
        Directory.CreateDirectory(imagesDirectory);

        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(imagesDirectory),
            RequestPath = LocalImageStorage.RequestPath
        });

        return app;
    }
}
