using System.Text.Json.Serialization;

namespace HiService.Tests.Conformance;

public sealed record ConformanceScenario(
    string Id,
    string Requirement,
    string IdentifierType,
    string Operation,
    string Description,
    string RequestFixture,
    string MockResponse,
    string ExpectedOutcome,
    string? ExpectedIdentifier,
    string? ExpectedFaultCode)
{
    [JsonIgnore]
    public bool ExpectsSuccess => string.Equals(ExpectedOutcome, "Success", StringComparison.OrdinalIgnoreCase);
}
