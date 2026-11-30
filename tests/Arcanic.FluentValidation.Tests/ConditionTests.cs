using Arcanic.FluentValidation.Tests.Data.Models;

namespace Arcanic.FluentValidation.Tests;

public class ConditionTests
{
    [Fact]
    public void When_WithFalseCondition_SkipsAllPrecedingValidators()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotNull().MinimumLength(10).When(x => x.Id > 0);

        // Act
        var result = validator.Validate(new Person { Id = 0 });

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void When_WithCurrentValidator_OnlySkipsLastValidator()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotNull().MinimumLength(10).When(x => x.Id > 0, ApplyConditionTo.CurrentValidator);

        // Act
        var result = validator.Validate(new Person { Id = 0 });

        // Assert
        Assert.Equal("NotNullValidator", Assert.Single(result.Errors).ErrorCode);
    }

    [Fact]
    public void Unless_WithTrueCondition_SkipsValidators()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotNull().Unless(x => x.Id == 0);

        // Act & Assert
        Assert.True(validator.Validate(new Person { Id = 0 }).IsValid);
        Assert.False(validator.Validate(new Person { Id = 1 }).IsValid);
    }

    [Fact]
    public void When_WithContext_ReceivesRootContextData()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotNull().When((_, context) => context.RootContextData.ContainsKey("strict"));

        var context = new ValidationContext<Person>(new Person());
        context.RootContextData["strict"] = true;

        // Act
        var result = validator.Validate(context);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void WhenBlock_WithFalseCondition_DoesNotReadGuardedProperties()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.When(x => x.Address is not null, () =>
        {
            validator.RuleFor(x => x.Address!.Line1).NotEmpty();
            validator.RuleFor(x => x.Address!.Postcode).NotEmpty();
        });

        // Act
        var result = validator.Validate(new Person { Address = null });

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void WhenBlockWithOtherwise_RunsTheMatchingBranch()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.When(x => x.Age >= 18, () =>
        {
            validator.RuleFor(x => x.Email).NotEmpty();
        }).Otherwise(() =>
        {
            validator.RuleFor(x => x.Surname).NotEmpty();
        });

        // Act
        var adult = validator.Validate(new Person { Age = 30 });
        var minor = validator.Validate(new Person { Age = 10 });

        // Assert
        Assert.Equal("Email", Assert.Single(adult.Errors).PropertyName);
        Assert.Equal("Surname", Assert.Single(minor.Errors).PropertyName);
    }

    [Fact]
    public void WhenBlock_EvaluatesConditionOncePerValidation()
    {
        // Arrange
        var evaluations = 0;
        var validator = new InlineValidator<Person>();
        validator.When(_ => { evaluations++; return true; }, () =>
        {
            validator.RuleFor(x => x.Surname).NotNull();
            validator.RuleFor(x => x.Forename).NotNull();
            validator.RuleFor(x => x.Email).NotNull();
        }).Otherwise(() => validator.RuleFor(x => x.Age).GreaterThan(0));

        // Act
        validator.Validate(new Person());

        // Assert
        Assert.Equal(1, evaluations);
    }

    [Fact]
    public void UnlessBlock_WithTrueCondition_SkipsRules()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.Unless(x => x.Id == 0, () => validator.RuleFor(x => x.Surname).NotNull());

        // Act & Assert
        Assert.True(validator.Validate(new Person { Id = 0 }).IsValid);
        Assert.False(validator.Validate(new Person { Id = 1 }).IsValid);
    }

    [Fact]
    public void NestedWhenBlocks_CombineConditions()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.When(x => x.Id > 0, () =>
        {
            validator.When(x => x.Age > 0, () => validator.RuleFor(x => x.Surname).NotNull());
        });

        // Act & Assert
        Assert.True(validator.Validate(new Person { Id = 1, Age = 0 }).IsValid);
        Assert.True(validator.Validate(new Person { Id = 0, Age = 1 }).IsValid);
        Assert.False(validator.Validate(new Person { Id = 1, Age = 1 }).IsValid);
    }
}

public class CascadeModeTests
{
    [Fact]
    public void RuleCascade_ContinueByDefault_RunsAllValidators()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotNull().NotEmpty();

        // Act
        var result = validator.Validate(new Person());

        // Assert
        Assert.Equal(2, result.Errors.Count);
    }

    [Fact]
    public void RuleCascade_Stop_StopsAfterFirstFailure()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).Cascade(CascadeMode.Stop).NotNull().NotEmpty();

        // Act
        var result = validator.Validate(new Person());

        // Assert
        Assert.Equal("NotNullValidator", Assert.Single(result.Errors).ErrorCode);
    }

    [Fact]
    public void RuleLevelCascadeMode_OnValidator_AppliesToEveryRule()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotNull().NotEmpty();
        validator.RuleFor(x => x.Forename).NotNull().NotEmpty();
        validator.RuleLevelCascadeMode = CascadeMode.Stop;

        // Act
        var result = validator.Validate(new Person());

        // Assert
        Assert.Equal(["Surname", "Forename"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void RuleCascade_OverridesValidatorLevel()
    {
        // Arrange
        var validator = new InlineValidator<Person> { RuleLevelCascadeMode = CascadeMode.Stop };
        validator.RuleFor(x => x.Surname).Cascade(CascadeMode.Continue).NotNull().NotEmpty();

        // Act
        var result = validator.Validate(new Person());

        // Assert
        Assert.Equal(2, result.Errors.Count);
    }

    [Fact]
    public void ClassLevelCascadeMode_Stop_SkipsRulesAfterFirstFailingRule()
    {
        // Arrange
        var validator = new InlineValidator<Person> { ClassLevelCascadeMode = CascadeMode.Stop };
        validator.RuleFor(x => x.Surname).NotNull().NotEmpty();
        validator.RuleFor(x => x.Forename).NotNull();

        // Act
        var result = validator.Validate(new Person());

        // Assert
        Assert.Equal(["Surname", "Surname"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void RuleForEachCascade_Stop_StopsAtFirstFailingElement()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleForEach(x => x.Nicknames).Cascade(CascadeMode.Stop).NotNull().NotEmpty();

        // Act
        var result = validator.Validate(new Person { Nicknames = ["ok", null, ""] });

        // Assert
        var failure = Assert.Single(result.Errors);
        Assert.Equal("Nicknames[1]", failure.PropertyName);
        Assert.Equal("NotNullValidator", failure.ErrorCode);
    }
}
