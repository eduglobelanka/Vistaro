using Vistro.Domain.Enums;

namespace Vistro.Application.DTOs.JobApplications;

public sealed class UpdateJobApplicationStatusDto
{
    public JobApplicationStatus Status { get; init; }
}
