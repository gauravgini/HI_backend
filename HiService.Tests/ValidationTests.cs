using FluentValidation.TestHelper;
using HiService.Contracts.Identifiers;

namespace HiService.Tests;

public sealed class ValidationTests
{
    [Fact]
    public void IhiSearch_requires_core_demographics()
    {
        var validator = new IhiSearchRequestValidator();

        var result = validator.TestValidate(new IhiSearchRequest("", "", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)), "X", null, null));

        result.ShouldHaveValidationErrorFor(x => x.GivenName);
        result.ShouldHaveValidationErrorFor(x => x.FamilyName);
        result.ShouldHaveValidationErrorFor(x => x.DateOfBirth);
        result.ShouldHaveValidationErrorFor(x => x.Sex);
    }

    [Fact]
    public void HpioSearch_accepts_valid_hpio()
    {
        var validator = new HpioSearchRequestValidator();

        var result = validator.TestValidate(new HpioSearchRequest("", "8003621234567890", null));

        result.ShouldNotHaveValidationErrorFor(x => x.Hpio);
    }
}
