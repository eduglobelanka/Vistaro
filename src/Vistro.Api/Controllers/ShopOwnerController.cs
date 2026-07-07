using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vistro.Api.Requests;
using Vistro.Application.Common;
using Vistro.Application.DTOs.ShopOwners;
using Vistro.Application.Interfaces.ShopOwners;
using Vistro.Domain.Enums;

namespace Vistro.Api.Controllers;

[ApiController]
[Route("api/shop-owner")]
[Authorize(Roles = UserRole.ShopOwner)]
public sealed class ShopOwnerController(IShopOwnerProfileService shopOwnerProfileService) : ControllerBase
{
    [HttpPost("profile")]
    [ProducesResponseType(typeof(ApiResponse<ShopOwnerProfileResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ShopOwnerProfileResponseDto>>> CreateProfile(
        CreateShopOwnerProfileDto request,
        CancellationToken cancellationToken)
    {
        var response = await shopOwnerProfileService.CreateProfileAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<ShopOwnerProfileResponseDto>.Success(response, "Shop owner profile created."));
    }

    [HttpGet("profile")]
    [ProducesResponseType(typeof(ApiResponse<ShopOwnerProfileResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ShopOwnerProfileResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ShopOwnerProfileResponseDto>>> GetProfile(CancellationToken cancellationToken)
    {
        var response = await shopOwnerProfileService.GetProfileAsync(GetCurrentUserId(), cancellationToken);
        return response is null
            ? NotFound(ApiResponse<ShopOwnerProfileResponseDto>.Failure("Shop owner profile was not found."))
            : Ok(ApiResponse<ShopOwnerProfileResponseDto>.Success(response));
    }

    [HttpPut("profile")]
    [ProducesResponseType(typeof(ApiResponse<ShopOwnerProfileResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ShopOwnerProfileResponseDto>>> UpdateProfile(
        UpdateShopOwnerProfileDto request,
        CancellationToken cancellationToken)
    {
        var response = await shopOwnerProfileService.UpdateProfileAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<ShopOwnerProfileResponseDto>.Success(response, "Shop owner profile updated."));
    }

    [HttpDelete("profile")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> DeleteProfile(CancellationToken cancellationToken)
    {
        await shopOwnerProfileService.DeleteProfileAsync(GetCurrentUserId(), cancellationToken);
        return Ok(ApiResponse<object>.Success(new { }, "Shop owner profile deleted."));
    }

    [HttpPost("business-documents")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ApiResponse<BusinessDocumentResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<BusinessDocumentResponseDto>>> UploadBusinessDocument(
        [FromForm] UploadBusinessDocumentRequest form,
        CancellationToken cancellationToken)
    {
        var file = form.File;
        if (file is null)
        {
            return BadRequest(ApiResponse<BusinessDocumentResponseDto>.Failure("A business document file is required."));
        }

        if (file.Length == 0)
        {
            return BadRequest(ApiResponse<BusinessDocumentResponseDto>.Failure("Uploaded file cannot be empty."));
        }

        await using var stream = file.OpenReadStream();
        var request = new UploadBusinessDocumentDto
        {
            OriginalFileName = file.FileName,
            ContentType = file.ContentType,
            FileSize = file.Length,
            Content = stream
        };

        var response = await shopOwnerProfileService.UploadBusinessDocumentAsync(GetCurrentUserId(), request, cancellationToken);
        return Ok(ApiResponse<BusinessDocumentResponseDto>.Success(response, "Business document uploaded."));
    }

    [HttpGet("business-documents")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<BusinessDocumentResponseDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<BusinessDocumentResponseDto>>>> GetBusinessDocuments(
        CancellationToken cancellationToken)
    {
        var response = await shopOwnerProfileService.GetBusinessDocumentsAsync(GetCurrentUserId(), cancellationToken);
        return Ok(ApiResponse<IReadOnlyCollection<BusinessDocumentResponseDto>>.Success(response));
    }

    [HttpDelete("business-documents/{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> DeleteBusinessDocument(
        Guid id,
        CancellationToken cancellationToken)
    {
        await shopOwnerProfileService.DeleteBusinessDocumentAsync(GetCurrentUserId(), id, cancellationToken);
        return Ok(ApiResponse<object>.Success(new { }, "Business document deleted."));
    }

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Authenticated user id was not found.");
    }
}
