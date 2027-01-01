using Microsoft.AspNetCore.DataProtection;
using RealEstate.Core.Authorization;

namespace RealEstate.Api.Authorization;

public static class RealEstateAuthorization
{
    public const string ManageProperties = "ManageProperties";

    public static IServiceCollection AddRealEstateAuthorization(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(new EphemeralDataProtectionProvider()
            .CreateProtector("RealEstate.Auth.v1").ToTimeLimitedDataProtector());
        services.AddAuthentication("Bearer")
            .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, SessionHandler>("Bearer", null);
        services.AddAuthorizationBuilder().AddPolicy(ManageProperties, policy =>
            policy.RequireAuthenticatedUser().RequireRole("Agent", "Admin"));

        var threshold = configuration.GetValue<TimeSpan?>("Appointments:LateCancellationThreshold");
        services.AddSingleton(new AppointmentCancellationPolicy(TimeProvider.System, threshold));
        services.AddSingleton<AppointmentCancellationAccess>();
        return services;
    }
}
