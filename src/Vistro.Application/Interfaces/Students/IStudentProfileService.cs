using Vistro.Application.DTOs.Students;

namespace Vistro.Application.Interfaces.Students;

public interface IStudentProfileService
{
    Task<StudentProfileResponseDto> CreateProfileAsync(string userId, RegisterStudentDto request, CancellationToken cancellationToken);
    Task<StudentProfileResponseDto?> GetProfileForStudentAsync(string userId, CancellationToken cancellationToken);
    Task<StudentProfileResponseDto?> GetProfileByIdForAdminAsync(Guid profileId, CancellationToken cancellationToken);
    Task<StudentProfileResponseDto> UpdateProfileAsync(string userId, UpdateStudentProfileDto request, CancellationToken cancellationToken);
    Task DeleteProfileAsync(string userId, CancellationToken cancellationToken);
}
