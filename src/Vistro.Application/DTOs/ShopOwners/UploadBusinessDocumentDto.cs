namespace Vistro.Application.DTOs.ShopOwners;

public sealed class UploadBusinessDocumentDto
{
    public string OriginalFileName { get; init; } = string.Empty;
    public string ContentType { get; init; } = string.Empty;
    public long FileSize { get; init; }
    public Stream Content { get; init; } = Stream.Null;
}
