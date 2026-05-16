using FluentValidation;

namespace HiService.Contracts.Identifiers;

public sealed class IhiSearchRequestValidator : AbstractValidator<IhiSearchRequest>
{
    public IhiSearchRequestValidator()
    {
        RuleFor(x => x.GivenName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.FamilyName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.DateOfBirth).LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow));
        RuleFor(x => x.Sex).NotEmpty().Must(x => new[] { "M", "F", "I", "N" }.Contains(x))
            .WithMessage("Sex must be one of M, F, I or N.");
        RuleFor(x => x.MedicareCardNumber).MaximumLength(20);
        RuleFor(x => x.DvaFileNumber).MaximumLength(20);
    }
}

public sealed class HpioSearchRequestValidator : AbstractValidator<HpioSearchRequest>
{
    public HpioSearchRequestValidator()
    {
        RuleFor(x => x.OrganisationName).NotEmpty().MaximumLength(200)
            .When(x => string.IsNullOrWhiteSpace(x.Hpio));
        RuleFor(x => x.Hpio).Matches("^800362[0-9]{10}$").When(x => !string.IsNullOrWhiteSpace(x.Hpio));
        RuleFor(x => x.Abn).Matches("^[0-9]{11}$").When(x => !string.IsNullOrWhiteSpace(x.Abn));
    }
}

public sealed class HpiiSearchRequestValidator : AbstractValidator<HpiiSearchRequest>
{
    public HpiiSearchRequestValidator()
    {
        RuleFor(x => x.GivenName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.FamilyName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ProviderNumber).MaximumLength(20);
        RuleFor(x => x.AhpraRegistrationNumber).MaximumLength(30);
    }
}
