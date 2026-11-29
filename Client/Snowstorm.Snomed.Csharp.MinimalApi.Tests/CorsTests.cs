using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Snowstorm.Snomed.Csharp.ApiClient;
using Snowstorm.Snomed.Csharp.MinimalApi;
using System.Net;
using System.Text;

namespace Snowstorm.Snomed.Csharp.Client.Tests;

[TestFixture]
public sealed class CorsTests
{
    [TestCase("http://localhost:5263")]
    [TestCase("https://localhost:7028")]
    public async Task Get_AllowsDevelopmentOrigin(string origin)
    {
        using var factory = CreateFactory("Development");
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/concepts");
        request.Headers.Add("Origin", origin);

        using var response = await client.SendAsync(request);

        response.Headers.GetValues("Access-Control-Allow-Origin").Should().ContainSingle().Which.Should().Be(origin);
    }

    [Test]
    public async Task GetConceptById_ReturnsDataFromSnowstorm()
    {
        using var handler = new SnowstormHandler();
        using var factory = CreateFactory("Development")
            .WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
                services.AddHttpClient<ISnowstormClient, SnowstormClient>()
                    .ConfigurePrimaryHttpMessageHandler(() => handler)));
        using var httpClient = factory.CreateClient();
        var apiClient = new SnowstormApiClient(httpClient);

        var concept = await apiClient.GetConceptByIdAsync("73211009");

        concept.ConceptId.Should().Be("73211009");
        concept.Name.Should().Be("Diabetes mellitus");
        handler.RequestUri.Should().NotBeNull();
        handler.RequestUri!.Host.Should().Be("localhost");
        handler.RequestUri.Port.Should().Be(8080);
        handler.RequestUri.AbsolutePath.Should().Contain("MAIN");
        handler.RequestUri.Query.Should().Contain("73211009");
    }

    [Test]
    public async Task Preflight_AllowsConfiguredProductionOrigin()
    {
        using var factory = CreateFactory("Production")
            .WithWebHostBuilder(builder => builder.UseSetting("Cors:AllowedOrigins:0", "https://demo.example"));
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Options, "/api/concepts");
        request.Headers.Add("Origin", "https://demo.example");
        request.Headers.Add("Access-Control-Request-Method", "GET");

        using var response = await client.SendAsync(request);

        response.Headers.GetValues("Access-Control-Allow-Origin")
            .Should().ContainSingle().Which.Should().Be("https://demo.example");
    }

    [TestCase("http://localhost:5263", "Development", true)]
    [TestCase("https://untrusted.example", "Development", false)]
    [TestCase("http://localhost:5263", "Production", false)]
    public async Task Preflight_AllowsOnlyConfiguredOrigins(string origin, string environment, bool isAllowed)
    {
        using var factory = CreateFactory(environment);
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Options, "/api/concepts");
        request.Headers.Add("Origin", origin);
        request.Headers.Add("Access-Control-Request-Method", "GET");
        request.Headers.Add("Access-Control-Request-Headers", "content-type");

        using var response = await client.SendAsync(request);

        response.Headers.Contains("Access-Control-Allow-Origin").Should().Be(isAllowed);
        if (isAllowed)
        {
            response.Headers.GetValues("Access-Control-Allow-Origin").Should().ContainSingle().Which.Should().Be(origin);
            response.Headers.GetValues("Access-Control-Allow-Methods").Should().Contain("GET");
        }
    }

    private static WebApplicationFactory<Program> CreateFactory(string environment)
    {
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment(environment);
                builder.UseSetting("Snowstorm:BaseUrl", "http://localhost:8080/");
            });
    }

    private sealed class SnowstormHandler : HttpMessageHandler
    {
        public Uri? RequestUri { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestUri = request.RequestUri;
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"items":[{"conceptId":"73211009","pt":{"term":"Diabetes mellitus","lang":"en"}}]}""",
                    Encoding.UTF8,
                    "application/json")
            };
            return Task.FromResult(response);
        }
    }
}
