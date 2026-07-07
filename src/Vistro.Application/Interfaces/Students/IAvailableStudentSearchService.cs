using Vistro.Application.DTOs.Students;

namespace Vistro.Application.Interfaces.Students;

public interface IAvailableStudentSearchService
{
    Task<AvailableStudentSearchResponseDto> SearchAsync(
        string shopOwnerUserId,
        AvailableStudentSearchRequestDto request,
        CancellationToken cancellationToken);
}
