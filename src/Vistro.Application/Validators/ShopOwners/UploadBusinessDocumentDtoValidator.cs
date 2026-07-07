using FluentValidation;
using Vistro.Application.DTOs.ShopOwners;

namespace Vistro.Application.Validators.ShopOwners;

public sealed class UploadBusinessDocumentDtoValidator : AbstractValidator<UploadBusinessDocumentDto>
{
    private static readonly string[] AllowedExtensions = [".pdf", ".jpg", ".jpeg", ".png"];
    private static readonly string[] AllowedContentTypes = ["application/pdf", "image/jpeg", "image/png"];
    private const long MaxFileSize = 5 * 1024 * 1024;

    public UploadBusinessDocumentDtoValidator()
    {
        RuleFor(request => request.OriginalFileName).NotEmpty().MaximumLength(255);
        RuleFor(request => request.ContentType)
            .NotEmpty()
            .Must(contentType => AllowedContentTypes.Contains(contentType, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Only PDF, JPG, JPEG, and PNG files are allowed.");
        RuleFor(request => request.FileSize).InclusiveBetween(1, MaxFileSize);
        RuleFor(request => request.Content).Must(stream => stream.CanRead).WithMessage("Uploaded file cannot be read.");
        RuleFor(request => request.OriginalFileName)
            .Must(fileName => AllowedExtensions.Contains(Path.GetExtension(fileName), StringComparer.OrdinalIgnoreCase))
            .WithMessage("Only PDF, JPG, JPEG, and PNG files are allowed.");
    }
}
