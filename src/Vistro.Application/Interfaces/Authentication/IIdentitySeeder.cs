namespace Vistro.Application.Interfaces.Authentication;

public interface IIdentitySeeder
{
    Task SeedAsync(CancellationToken cancellationToken);
}
