namespace Vistro.Application.DTOs.Admin;

public sealed class AdminDashboardStatsDto
{
    public int TotalUsers { get; init; }
    public int ActiveUsers { get; init; }
    public int Students { get; init; }
    public int ShopOwners { get; init; }
    public int PendingShopOwners { get; init; }
    public int ApprovedShopOwners { get; init; }
    public int PendingBusinessDocuments { get; init; }
    public int PublishedJobPostings { get; init; }
    public int PendingJobApplications { get; init; }
    public int ActiveMessages { get; init; }
}
