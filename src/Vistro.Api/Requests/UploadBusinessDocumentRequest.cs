using Microsoft.AspNetCore.Http;

namespace Vistro.Api.Requests;

public sealed class UploadBusinessDocumentRequest
{
    public IFormFile? File { get; init; }
}
