using System.Security.Claims;
using RealEstate.Api.Authorization;
using RealEstate.Core.Authorization;

namespace RealEstate.Tests;

public class AppointmentCancellationAccessTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 29, 10, 0, 0, TimeSpan.Zero);
    private readonly AppointmentCancellationAccess _access = new(new AppointmentCancellationPolicy(new FixedClock()));

    [Theory]
    [InlineData(null, "11", "Client", CancellationDecision.Unauthenticated)]
    [InlineData("Test", null, "Client", CancellationDecision.Forbidden)]
    [InlineData("Test", "11", "Client", CancellationDecision.PendingLateCancel)]
    [InlineData("Test", "22", "Agent", CancellationDecision.PendingLateCancel)]
    [InlineData("Test", "33", "Agent", CancellationDecision.Forbidden)]
    [InlineData("Test", "11", "Agent", CancellationDecision.Forbidden)]
    public void Evaluate_UsesAuthenticatedIdentity(string? scheme, string? id, string role, CancellationDecision expected)
    {
        var claims = new List<Claim> { new(ClaimTypes.Role, role) };
        if (id is not null)
        {
            claims.Add(new Claim(ClaimTypes.NameIdentifier, id));
        }

        var user = new ClaimsPrincipal(new ClaimsIdentity(claims, scheme));

        Assert.Equal(expected, _access.Evaluate(user, 11, 22, Now.AddMinutes(30)));
    }

    [Fact]
    public void Evaluate_DoesNotCombineClaimsAcrossIdentities()
    {
        var authenticated = new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "22")], "Test");
        var unauthenticated = new ClaimsIdentity([new Claim(ClaimTypes.Role, "Agent")]);
        var user = new ClaimsPrincipal([authenticated, unauthenticated]);

        Assert.Equal(CancellationDecision.Forbidden, _access.Evaluate(user, 11, 22, Now.AddMinutes(30)));
    }

    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }
}
