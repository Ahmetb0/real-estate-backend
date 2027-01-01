using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RealEstate.Api.Authorization;

namespace RealEstate.Tests;

public class PropertyAuthorizationTests
{
    [Theory]
    [InlineData("Agent", true, true)]
    [InlineData("Agent", false, false)]
    [InlineData("Admin", true, true)]
    [InlineData("Admin", false, false)]
    [InlineData("Client", true, false)]
    [InlineData("Customer", true, false)]
    public async Task ManageProperties_RequiresAuthenticatedAgentOrAdmin(string role, bool authenticated, bool allowed)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddRealEstateAuthorization(new ConfigurationBuilder().Build());
        using var provider = services.BuildServiceProvider();
        var authorization = provider.GetRequiredService<IAuthorizationService>();
        var user = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.Role, role)], authenticated ? "Test" : null));

        var result = await authorization.AuthorizeAsync(user, RealEstateAuthorization.ManageProperties);

        Assert.Equal(allowed, result.Succeeded);
    }
}
