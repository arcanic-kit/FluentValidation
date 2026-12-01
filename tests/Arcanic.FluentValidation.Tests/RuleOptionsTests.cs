using Arcanic.FluentValidation.Tests.Data.Models;

namespace Arcanic.FluentValidation.Tests;

public class RuleOptionsTests
{
    [Fact]
    public void WithMessage_WithPlaceholders_ReplacesThem()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotEqual("x").WithMessage("{PropertyName} can't be '{PropertyValue}' (was compared to {ComparisonValue}).");

        // Act
        var failure = Assert.Single(validator.Validate(new Person { Surname = "x" }).Errors);

        // Assert
        Assert.Equal("Surname can't be 'x' (was compared to x).", failure.ErrorMessage);
    }

    [Fact]
    public void WithMessage_WithFunctions_UsesInstanceAndValue()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotEmpty().WithMessage(x => $"Person {x.Id} needs a surname.");
        validator.RuleFor(x => x.Age).GreaterThan(0).WithMessage((x, age) => $"{age} is not an age for {x.Id}.");

        // Act
        var result = validator.Validate(new Person { Id = 7, Age = -1 });

        // Assert
        Assert.Equal(["Person 7 needs a surname.", "-1 is not an age for 7."], result.Errors.Select(e => e.ErrorMessage));
    }

    [Fact]
    public void WithMessage_AppliesOnlyToPrecedingValidator()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotNull().WithMessage("custom").Length(5, 10);

        // Act
        var result = validator.Validate(new Person { Surname = "abc" });

        // Assert
        Assert.StartsWith("'Surname' must be between", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public void WithName_ChangesMessageButNotPath()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotEmpty().WithName("Last name");
        validator.RuleFor(x => x.Forename).NotEmpty().WithName(x => $"First name of {x.Id}");

        // Act
        var result = validator.Validate(new Person { Id = 3 });

        // Assert
        Assert.Equal("'Last name' must not be empty.", result.Errors[0].ErrorMessage);
        Assert.Equal("Surname", result.Errors[0].PropertyName);
        Assert.Equal("'First name of 3' must not be empty.", result.Errors[1].ErrorMessage);
    }

    [Fact]
    public void OverridePropertyName_ChangesPathAndMessage()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotEmpty().OverridePropertyName("LastName");
        validator.RuleFor(x => x.Forename).NotEmpty().OverridePropertyName(x => x.Email);

        // Act
        var result = validator.Validate(new Person());

        // Assert
        Assert.Equal(["LastName", "Email"], result.Errors.Select(e => e.PropertyName));
        Assert.Equal("'Last Name' must not be empty.", result.Errors[0].ErrorMessage);
    }

    [Fact]
    public void WithErrorCode_ReplacesDefaultCode()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotEmpty().WithErrorCode("Person.SurnameRequired");

        // Act
        var failure = Assert.Single(validator.Validate(new Person()).Errors);

        // Assert
        Assert.Equal("Person.SurnameRequired", failure.ErrorCode);
        Assert.Equal("'Surname' must not be empty.", failure.ErrorMessage);
    }

    [Fact]
    public void WithSeverityAndState_AreAttachedToFailures()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotEmpty().WithSeverity(Severity.Warning).WithState(x => x.Id);
        validator.RuleFor(x => x.Age).GreaterThan(0).WithSeverity((_, age) => age < -10 ? Severity.Error : Severity.Info).WithState((_, age) => age * 2);

        // Act
        var result = validator.Validate(new Person { Id = 5, Age = -1 });

        // Assert
        Assert.Equal(Severity.Warning, result.Errors[0].Severity);
        Assert.Equal(5, result.Errors[0].CustomState);
        Assert.Equal(Severity.Info, result.Errors[1].Severity);
        Assert.Equal(-2, result.Errors[1].CustomState);
    }

    [Fact]
    public void WithMessage_WithoutValidator_Throws()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        var rule = validator.RuleFor(x => x.Surname);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => ((IRuleBuilderOptions<Person, string?>)rule).WithMessage("x"));
    }

    [Fact]
    public void RuleFor_WithNestedMember_UsesFullPathAndSplitName()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Address!.Line1).NotEmpty();

        // Act
        var failure = Assert.Single(validator.Validate(new Person { Address = new Address() }).Errors);

        // Assert
        Assert.Equal("Address.Line1", failure.PropertyName);
        Assert.Equal("'Address Line1' must not be empty.", failure.ErrorMessage);
    }

    [Fact]
    public void RuleFor_WithMethodCallAndNoName_IsModelLevelRule()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.ToString()).Must(_ => false);

        // Act
        var failure = Assert.Single(validator.Validate(new Person()).Errors);

        // Assert
        Assert.Equal(string.Empty, failure.PropertyName);
        Assert.Equal("The specified condition was not met for ''.", failure.ErrorMessage);
    }

    [Fact]
    public void RuleFor_WholeObject_IsModelLevelRule()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x).Must(x => x.Surname is not null || x.Forename is not null).WithMessage("A name is required.");

        // Act
        var failure = Assert.Single(validator.Validate(new Person()).Errors);

        // Assert
        Assert.Equal(string.Empty, failure.PropertyName);
        Assert.Equal("A name is required.", failure.ErrorMessage);
    }

    [Fact]
    public void RuleFor_WholeObjectInChildValidator_UsesParentPath()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Address).ChildRules(address => address.RuleFor(x => x).Must(x => x.Line1 is not null));

        // Act
        var failure = Assert.Single(validator.Validate(new Person { Address = new Address() }).Errors);

        // Assert
        Assert.Equal("Address", failure.PropertyName);
    }

    [Fact]
    public void RuleFor_WholeObjectWithName_UsesName()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x).Must(_ => false).WithName("Person");

        // Act
        var failure = Assert.Single(validator.Validate(new Person()).Errors);

        // Assert
        Assert.Equal("Person", failure.PropertyName);
        Assert.Equal("The specified condition was not met for 'Person'.", failure.ErrorMessage);
    }

    [Fact]
    public void RuleFor_WithMethodCallAndName_UsesName()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname + x.Forename).NotEmpty().OverridePropertyName("FullName");

        // Act
        var failure = Assert.Single(validator.Validate(new Person()).Errors);

        // Assert
        Assert.Equal("FullName", failure.PropertyName);
    }

    [Fact]
    public void Validators_RunInDeclarationOrder()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotNull().NotEmpty().MinimumLength(2);
        validator.RuleFor(x => x.Forename).NotNull();

        // Act
        var result = validator.Validate(new Person());

        // Assert
        Assert.Equal(["NotNullValidator", "NotEmptyValidator", "NotNullValidator"], result.Errors.Select(e => e.ErrorCode));
    }

    [Fact]
    public void InlineValidator_Add_DeclaresRule()
    {
        // Arrange
        var validator = new InlineValidator<Person>
        {
            v => v.RuleFor(x => x.Surname).NotNull(),
        };

        // Act
        var result = validator.Validate(new Person());

        // Assert
        Assert.Single(result.Errors);
    }
}
