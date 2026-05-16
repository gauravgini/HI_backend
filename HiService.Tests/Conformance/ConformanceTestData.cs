using System.Text.Json;
using HiService.Contracts.Identifiers;

namespace HiService.Tests.Conformance;

public static class ConformanceTestData
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public static object LoadRequest(ConformanceScenario scenario)
    {
        var json = File.ReadAllText(FixturePath("requests", scenario.RequestFixture));
        return scenario.IdentifierType.ToUpperInvariant() switch
        {
            "IHI" => JsonSerializer.Deserialize<IhiSearchRequest>(json, Options)
                ?? throw new InvalidOperationException($"Invalid IHI fixture {scenario.RequestFixture}."),
            "HPIO" => JsonSerializer.Deserialize<HpioSearchRequest>(json, Options)
                ?? throw new InvalidOperationException($"Invalid HPIO fixture {scenario.RequestFixture}."),
            "HPII" => JsonSerializer.Deserialize<HpiiSearchRequest>(json, Options)
                ?? throw new InvalidOperationException($"Invalid HPII fixture {scenario.RequestFixture}."),
            _ => throw new NotSupportedException($"Unsupported identifier type {scenario.IdentifierType}.")
        };
    }

    public static string LoadMockResponse(ConformanceScenario scenario) =>
        File.ReadAllText(FixturePath("soapui", "responses", scenario.MockResponse));

    private static string FixturePath(params string[] segments) =>
        Path.Combine([AppContext.BaseDirectory, "Conformance", "Fixtures", .. segments]);
}
