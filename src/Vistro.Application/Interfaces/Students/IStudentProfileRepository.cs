using Vistro.Domain.Entities;
using Vistro.Application.DTOs.Students;

namespace Vistro.Application.Interfaces.Students;

public interface IStudentProfileRepository
{
    Task<StudentProfile?> GetByUserIdAsync(string userId, CancellationToken cancellationToken);
    Task<StudentProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<(IReadOnlyCollection<StudentProfile> Items, int TotalCount)> SearchAvailableAsync(
        AvailableStudentSearchRequestDto request,
        CancellationToken cancellationToken);
    Task<bool> ExistsForUserAsync(string userId, CancellationToken cancellationToken);
    Task AddAsync(StudentProfile profile, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
