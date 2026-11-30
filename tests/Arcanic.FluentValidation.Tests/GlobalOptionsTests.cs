using System.Globalization;
using Arcanic.FluentValidation.Resources;
using Arcanic.FluentValidation.Tests.Data.Models;

namespace Arcanic.FluentValidation.Tests;

/// <summary>
/// Tests that change <see cref="ValidatorOptions.Global"/>. They run after, and never alongside, the other tests.
/// </summary>
[CollectionDefinition(nameof(GlobalOptionsCollection), DisableParallelization = true)]
public sealed class GlobalOptionsCollection;

[Collection(nameof(GlobalOptionsCollection))]
public sealed class GlobalOptionsTests : IDisposable
{
    private readonly CultureInfo _uiCulture = CultureInfo.CurrentUICulture;

    public void Dispose()
    {
        var global = ValidatorOptions.Global;
        global.LanguageManager = new LanguageManager();
        global.DefaultRuleLevelCascadeMode = CascadeMode.Continue;
        global.DefaultClassLevelCascadeMode = CascadeMode.Continue;
        global.Severity = Severity.Error;
        global.PropertyChainSeparator = ".";
        global.DisplayNameResolver = (_, _, _) => null;
        global.ErrorCodeResolver = validator => validator.Name;
        global.OnFailureCreated = (failure, _, _, _, _) => failure;
        CultureInfo.CurrentUICulture = _uiCulture;
    }

    [Fact]
    public void LanguageManager_WithUnknownCulture_FallsBackToEnglish()
    {
        // Arrange
        CultureInfo.CurrentUICulture = new CultureInfo("fr-CA");
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotEmpty();

        // Act
        var failure = Assert.Single(validator.Validate(new Person()).Errors);

        // Assert
        Assert.Equal("'Surname' must not be empty.", failure.ErrorMessage);
    }

    [Fact]
    public void LanguageManager_WithTranslation_UsesCultureThenParentCulture()
    {
        // Arrange
        var languageManager = new LanguageManager();
        languageManager.AddTranslation("fr", "NotEmptyValidator", "'{PropertyName}' ne doit pas être vide.");
        ValidatorOptions.Global.LanguageManager = languageManager;
        CultureInfo.CurrentUICulture = new CultureInfo("fr-CA");

        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotEmpty();
        validator.RuleFor(x => x.Forename).NotNull();

        // Act
        var result = validator.Validate(new Person());

        // Assert
        Assert.Equal("'Surname' ne doit pas être vide.", result.Errors[0].ErrorMessage);
        Assert.Equal("'Forename' must not be empty.", result.Errors[1].ErrorMessage);
    }

    [Fact]
    public void LanguageManager_WhenDisabled_AlwaysUsesEnglish()
    {
        // Arrange
        var languageManager = new LanguageManager { Enabled = false };
        languageManager.AddTranslation("fr", "NotEmptyValidator", "vide");
        ValidatorOptions.Global.LanguageManager = languageManager;
        CultureInfo.CurrentUICulture = new CultureInfo("fr");

        // Act
        var message = languageManager.GetString("NotEmptyValidator");

        // Assert
        Assert.Equal("'{PropertyName}' must not be empty.", message);
    }

    [Fact]
    public void LanguageManager_WithErrorCodeTranslation_UsesItForThatCode()
    {
        // Arrange
        var languageManager = new LanguageManager();
        languageManager.AddTranslation("en", "Person.SurnameRequired", "A surname is required.");
        ValidatorOptions.Global.LanguageManager = languageManager;

        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotEmpty().WithErrorCode("Person.SurnameRequired");

        // Act
        var failure = Assert.Single(validator.Validate(new Person()).Errors);

        // Assert
        Assert.Equal("A surname is required.", failure.ErrorMessage);
    }

    [Fact]
    public void DefaultCascadeModes_ApplyToValidators()
    {
        // Arrange
        ValidatorOptions.Global.DefaultRuleLevelCascadeMode = CascadeMode.Stop;
        ValidatorOptions.Global.DefaultClassLevelCascadeMode = CascadeMode.Stop;

        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotNull().NotEmpty();
        validator.RuleFor(x => x.Forename).NotNull();

        // Act
        var result = validator.Validate(new Person());

        // Assert
        Assert.Single(result.Errors);
    }

    [Fact]
    public void Severity_DefaultApplies()
    {
        // Arrange
        ValidatorOptions.Global.Severity = Severity.Warning;
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotNull();

        // Act
        var failure = Assert.Single(validator.Validate(new Person()).Errors);

        // Assert
        Assert.Equal(Severity.Warning, failure.Severity);
    }

    [Fact]
    public void Resolvers_CustomizeNamesCodesAndFailures()
    {
        // Arrange
        ValidatorOptions.Global.PropertyChainSeparator = "/";
        ValidatorOptions.Global.DisplayNameResolver = (_, member, _) => member?.Name.ToUpperInvariant();
        ValidatorOptions.Global.ErrorCodeResolver = validator => validator.Name.Replace("Validator", string.Empty, StringComparison.Ordinal);
        ValidatorOptions.Global.OnFailureCreated = (failure, _, _, _, _) =>
        {
            failure.CustomState = "touched";
            return failure;
        };

        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Address).ChildRules(address => address.RuleFor(x => x.Line1).NotEmpty());

        // Act
        var failure = Assert.Single(validator.Validate(new Person { Address = new Address() }).Errors);

        // Assert
        Assert.Equal("Address/Line1", failure.PropertyName);
        Assert.Equal("'LINE1' must not be empty.", failure.ErrorMessage);
        Assert.Equal("NotEmpty", failure.ErrorCode);
        Assert.Equal("touched", failure.CustomState);
    }
}
