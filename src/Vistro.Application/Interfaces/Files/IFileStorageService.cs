namespace Vistro.Application.Interfaces.Files;

public interface IFileStorageService
{
    Task<StoredFileResult> StoreBusinessDocumentAsync(
        Guid shopOwnerProfileId,
        string originalFileName,
        string contentType,
        Stream content,
        CancellationToken cancellationToken);

    Task<Stream> GetFileStreamAsync(string filePath, CancellationToken cancellationToken);
}
