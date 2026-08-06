using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Configuration;
using Vistro.Application.Interfaces.Files;

namespace Vistro.Infrastructure.Files;

internal sealed class AzureBlobFileStorageService(IConfiguration configuration) : IFileStorageService
{
    public async Task<StoredFileResult> StoreBusinessDocumentAsync(
        Guid shopOwnerProfileId,
        string originalFileName,
        string contentType,
        Stream content,
        CancellationToken cancellationToken)
    {
        var connectionString = configuration["AzureBlobStorage:ConnectionString"]
            ?? configuration["AzureBlobStorageConnectionString"];

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Azure Blob Storage connection string is missing.");
        }

        var containerName = configuration["AzureBlobStorage:BusinessDocumentsContainer"]
            ?? configuration["AzureBlobStorageBusinessDocumentsContainer"];

        if (string.IsNullOrWhiteSpace(containerName))
        {
            containerName = "business-documents";
        }

        var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var blobName = $"{shopOwnerProfileId:N}/{fileName}";

        var containerClient = new BlobContainerClient(connectionString, containerName);
        await containerClient.CreateIfNotExistsAsync(
            PublicAccessType.None,
            cancellationToken: cancellationToken);

        var blobClient = containerClient.GetBlobClient(blobName);
        await blobClient.UploadAsync(
            content,
            new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = contentType
                }
            },
            cancellationToken);

        return new StoredFileResult(fileName, blobName);
    }

    public async Task<Stream> GetFileStreamAsync(string filePath, CancellationToken cancellationToken)
    {
        var connectionString = configuration["AzureBlobStorage:ConnectionString"]
            ?? configuration["AzureBlobStorageConnectionString"];

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Azure Blob Storage connection string is missing.");
        }

        var containerName = configuration["AzureBlobStorage:BusinessDocumentsContainer"]
            ?? configuration["AzureBlobStorageBusinessDocumentsContainer"]
            ?? "business-documents";

        var containerClient = new BlobContainerClient(connectionString, containerName);
        var blobClient = containerClient.GetBlobClient(filePath);
        var downloadInfo = await blobClient.DownloadStreamingAsync(cancellationToken: cancellationToken);
        return downloadInfo.Value.Content;
    }
}
