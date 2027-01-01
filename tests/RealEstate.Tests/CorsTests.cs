using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace RealEstate.Tests;

public sealed class CorsTests : IDisposable
{
    private readonly List<string> _tempDirectories = new();
    private readonly List<WebApplicationFactory<Program>> _factories = new();

    private WebApplicationFactory<Program> CreateFactory(Action<IWebHostBuilder>? configure = null)
    {
        var tempDirectory = Path.Combine(Path.GetTempPath(), $"realestate-cors-tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDirectory);
        _tempDirectories.Add(tempDirectory);

        var dbPath = Path.Combine(tempDirectory, "test.db");

        var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={dbPath}");
            configure?.Invoke(builder);
        });

        _factories.Add(factory);
        return factory;
    }

    [Fact]
    public async Task Request_WithDefaultFrontendOrigin_ReturnsAccessControlAllowOriginHeader()
    {
        const string expectedOrigin = "http://localhost:5173";
        var factory = CreateFactory();
        using var client = factory.CreateClient();

        using var request = new HttpRequestMessage(HttpMethod.Get, "/health");
        request.Headers.Add("Origin", expectedOrigin);

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.TryGetValues("Access-Control-Allow-Origin", out var values));
        Assert.Contains(expectedOrigin, values);
    }

    [Fact]
    public async Task Request_WithDisallowedOrigin_DoesNotReturnAccessControlAllowOriginHeader()
    {
        var factory = CreateFactory();
        using var client = factory.CreateClient();

        using var request = new HttpRequestMessage(HttpMethod.Get, "/health");
        request.Headers.Add("Origin", "http://disallowed-origin.example.test");

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public async Task Request_WithConfiguredOriginOverride_AllowsConfiguredOrigin()
    {
        const string customOrigin = "http://localhost:4173";
        var factory = CreateFactory(builder =>
            builder.UseSetting("Cors:AllowedOrigins:0", customOrigin));
        using var client = factory.CreateClient();

        using var request = new HttpRequestMessage(HttpMethod.Get, "/health");
        request.Headers.Add("Origin", customOrigin);

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.TryGetValues("Access-Control-Allow-Origin", out var values));
        Assert.Contains(customOrigin, values);
    }

    [Fact]
    public async Task GetListings_WithFrontendOrigin_InProductionEnvironment_ReturnsOkAndCorsHeaders()
    {
        const string origin = "http://localhost:5173";
        var factory = CreateFactory(builder => builder.UseEnvironment("Production"));
        using var client = factory.CreateClient();

        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/listings");
        request.Headers.Add("Origin", origin);

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.TryGetValues("Access-Control-Allow-Origin", out var allowOriginValues));
        Assert.Contains(origin, allowOriginValues);
        Assert.True(response.Headers.TryGetValues("Access-Control-Allow-Credentials", out var allowCredentialsValues));
        Assert.Contains("true", allowCredentialsValues);
    }

    [Fact]
    public async Task PreflightOptions_Appointments_WithFrontendOrigin_ReturnsNoContentAndCorsHeaders()
    {
        const string origin = "http://localhost:5173";
        var factory = CreateFactory(builder => builder.UseEnvironment("Production"));
        using var client = factory.CreateClient();

        using var request = new HttpRequestMessage(HttpMethod.Options, "/api/appointments");
        request.Headers.Add("Origin", origin);
        request.Headers.Add("Access-Control-Request-Method", "POST");
        request.Headers.Add("Access-Control-Request-Headers", "authorization,content-type");

        var response = await client.SendAsync(request);

        Assert.True(
            response.StatusCode is HttpStatusCode.NoContent or HttpStatusCode.OK,
            $"Expected 204 NoContent or 200 OK for CORS preflight, but received {(int)response.StatusCode} ({response.StatusCode}).");
        Assert.True(response.Headers.TryGetValues("Access-Control-Allow-Origin", out var allowOriginValues));
        Assert.Contains(origin, allowOriginValues);
        Assert.True(response.Headers.TryGetValues("Access-Control-Allow-Credentials", out var allowCredentialsValues));
        Assert.Contains("true", allowCredentialsValues);
    }

    public void Dispose()
    {
        foreach (var factory in _factories)
        {
            factory.Dispose();
        }

        SqliteConnection.ClearAllPools();

        foreach (var dir in _tempDirectories)
        {
            if (Directory.Exists(dir))
            {
                Directory.Delete(dir, recursive: true);
            }
        }
    }
}
