using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace HiService.Tests;

public sealed class ApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Identifier_endpoint_requires_authentication()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/identifiers/ihi/search", new
        {
            givenName = "Jane",
            familyName = "Citizen",
            dateOfBirth = "1980-01-01",
            sex = "F"
        });

        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
