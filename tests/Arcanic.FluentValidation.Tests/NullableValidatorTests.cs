using Arcanic.FluentValidation.Tests.Data.Models;
using Arcanic.FluentValidation.Validators;

namespace Arcanic.FluentValidation.Tests;

public class NullableValidatorTests
{
    [Fact]
    public void NullableComparisonValidator_WithValidatorThatIsNotAComparison_Throws()
    {
        // Arrange
        var predicate = new PredicateValidator<Person, int>((_, _, _) => true);

        // Act
        var exception = Assert.Throws<ArgumentException>(() => new NullableComparisonValidator<Person, int>(predicate));

        // Assert
        Assert.Equal("innerValidator", exception.ParamName);
    }

    [Fact]
    public void NullableRangeValidator_WithValidatorThatIsNotARange_Throws()
    {
        // Arrange
        var predicate = new PredicateValidator<Person, int>((_, _, _) => true);

        // Act
        var exception = Assert.Throws<ArgumentException>(() => new NullableRangeValidator<Person, int>(predicate));

        // Assert
        Assert.Equal("innerValidator", exception.ParamName);
    }

    [Fact]
    public void ComparisonOnNullableProperty_ExposesComparisonMetadata()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.NullableAge).GreaterThan(18).LessThan(x => x.MinimumAge);

        // Act
        var comparisons = validator.CreateDescriptor().GetValidatorsForMember("NullableAge")
            .Select(component => Assert.IsAssignableFrom<IComparisonValidator>(component.Validator))
            .ToList();

        // Assert
        Assert.Collection(
            comparisons,
            fixedValue =>
            {
                Assert.Equal(Comparison.GreaterThan, fixedValue.Comparison);
                Assert.Equal(18, fixedValue.ValueToCompare);
                Assert.Null(fixedValue.MemberToCompare);
            },
            member =>
            {
                Assert.Equal(Comparison.LessThan, member.Comparison);
                Assert.Null(member.ValueToCompare);
                Assert.Equal(nameof(Person.MinimumAge), member.MemberToCompare?.Name);
            });
    }

    [Fact]
    public void RangeOnNullableProperty_ExposesBounds()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.NullableAge).InclusiveBetween(1, 10);

        // Act
        var component = Assert.Single(validator.CreateDescriptor().GetValidatorsForMember("NullableAge"));

        // Assert
        var range = Assert.IsAssignableFrom<IBetweenValidator>(component.Validator);
        Assert.Equal(1, range.From);
        Assert.Equal(10, range.To);
    }

    [Fact]
    public void EqualToAnotherProperty_HasNoValueToCompare()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.PasswordConfirmation).Equal(x => x.Password).NotEqual("secret");

        // Act
        var comparisons = validator.CreateDescriptor().GetValidatorsForMember("PasswordConfirmation")
            .Select(component => Assert.IsAssignableFrom<IComparisonValidator>(component.Validator))
            .ToList();

        // Assert
        Assert.Collection(
            comparisons,
            member =>
            {
                Assert.Null(member.ValueToCompare);
                Assert.Equal(nameof(Person.Password), member.MemberToCompare?.Name);
            },
            fixedValue => Assert.Equal("secret", fixedValue.ValueToCompare));
    }
}
