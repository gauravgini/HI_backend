using System.Text.Json;

namespace HiService.Tests.Conformance;

public static class ConformanceScenarioLoader
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public static IReadOnlyCollection<ConformanceScenario> LoadAll()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Conformance", "Fixtures", "hi-service-v5.0.1-scenarios.json");
        using var stream = File.OpenRead(path);
        return JsonSerializer.Deserialize<List<ConformanceScenario>>(stream, Options) ?? [];
    }
}
