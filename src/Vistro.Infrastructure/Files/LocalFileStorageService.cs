using Microsoft.Extensions.Configuration;
using Vistro.Application.Interfaces.Files;

namespace Vistro.Infrastructure.Files;

internal sealed class LocalFileStorageService(IConfiguration configuration) : IFileStorageService
{
    public async Task<StoredFileResult> StoreBusinessDocumentAsync(
        Guid shopOwnerProfileId,
        string originalFileName,
        string contentType,
        Stream content,
        CancellationToken cancellationToken)
    {
        var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var storageRoot = configuration["FileStorage:BusinessDocumentsPath"];

        if (string.IsNullOrWhiteSpace(storageRoot))
        {
            storageRoot = Path.Combine(AppContext.BaseDirectory, "storage", "business-documents");
        }

        var profileDirectory = Path.Combine(storageRoot, shopOwnerProfileId.ToString("N"));
        Directory.CreateDirectory(profileDirectory);

        var filePath = Path.Combine(profileDirectory, fileName);
        await using var fileStream = File.Create(filePath);
        await content.CopyToAsync(fileStream, cancellationToken);

        return new StoredFileResult(fileName, filePath);
    }

    public Task<Stream> GetFileStreamAsync(string filePath, CancellationToken cancellationToken)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("File not found.", filePath);
        }
        return Task.FromResult<Stream>(File.OpenRead(filePath));
    }
}
