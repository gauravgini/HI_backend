namespace HiService.Contracts.Identifiers;

public sealed record IhiSearchRequest(
    string GivenName,
    string FamilyName,
    DateOnly DateOfBirth,
    string Sex,
    string? MedicareCardNumber,
    string? DvaFileNumber);

public sealed record HpioSearchRequest(
    string OrganisationName,
    string? Hpio,
    string? Abn);

public sealed record HpiiSearchRequest(
    string GivenName,
    string FamilyName,
    string? ProviderNumber,
    string? AhpraRegistrationNumber);

public sealed record IdentifierSearchResponse(
    bool Success,
    string IdentifierType,
    string? Identifier,
    string CorrelationId,
    string? FaultCode,
    string? FaultReason);
