namespace Vistro.Application.DTOs.Admin;

public sealed record AdminDownloadDocumentResponseDto(
    Stream Content,
    string ContentType,
    string FileName);
