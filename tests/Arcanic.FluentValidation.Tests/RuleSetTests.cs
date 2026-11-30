using Arcanic.FluentValidation.Tests.Data.Models;

namespace Arcanic.FluentValidation.Tests;

public class RuleSetTests
{
    private static InlineValidator<Person> CreateValidator()
    {
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Id).GreaterThan(0);
        validator.RuleSet("Names", () =>
        {
            validator.RuleFor(x => x.Surname).NotEmpty();
            validator.RuleFor(x => x.Forename).NotEmpty();
        });
        validator.RuleSet("Contact, Strict", () => validator.RuleFor(x => x.Email).NotEmpty());

        return validator;
    }

    [Fact]
    public void Validate_WithoutOptions_RunsOnlyRulesOutsideRuleSets()
    {
        // Act
        var result = CreateValidator().Validate(new Person());

        // Assert
        Assert.Equal("Id", Assert.Single(result.Errors).PropertyName);
        Assert.Equal(["default"], result.RuleSetsExecuted);
    }

    [Fact]
    public void IncludeRuleSets_RunsOnlyThoseRuleSets()
    {
        // Act
        var result = CreateValidator().Validate(new Person(), options => options.IncludeRuleSets("Names"));

        // Assert
        Assert.Equal(["Surname", "Forename"], result.Errors.Select(e => e.PropertyName));
        Assert.Equal(["Names"], result.RuleSetsExecuted);
    }

    [Fact]
    public void IncludeRuleSets_IsCaseInsensitive_AndSupportsMultipleNamesPerRuleSet()
    {
        // Act
        var result = CreateValidator().Validate(new Person(), options => options.IncludeRuleSets("strict"));

        // Assert
        Assert.Equal("Email", Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public void IncludeRulesNotInRuleSet_AddsDefaultRules()
    {
        // Act
        var result = CreateValidator().Validate(new Person(), options => options.IncludeRuleSets("Contact").IncludeRulesNotInRuleSet());

        // Assert
        Assert.Equal(["Id", "Email"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void IncludeAllRuleSets_RunsEveryRule()
    {
        // Act
        var result = CreateValidator().Validate(new Person(), options => options.IncludeAllRuleSets());

        // Assert
        Assert.Equal(4, result.Errors.Count);
    }

    [Fact]
    public void RuleSet_AppliesToChildValidatorRules()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleSet("Address", () =>
        {
            validator.RuleFor(x => x.Address).ChildRules(address => address.RuleFor(x => x.Line1).NotEmpty());
            validator.RuleFor(x => x.Nicknames).ForEach(nickname => nickname.NotEmpty());
        });

        // Act
        var withoutRuleSet = validator.Validate(new Person { Address = new Address(), Nicknames = [""] });
        var withRuleSet = validator.Validate(new Person { Address = new Address(), Nicknames = [""] }, options => options.IncludeRuleSets("Address"));

        // Assert
        Assert.True(withoutRuleSet.IsValid);
        Assert.Equal(["Address.Line1", "Nicknames[0]"], withRuleSet.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void SetValidator_WithRuleSets_RunsThoseRuleSetsOfTheChild()
    {
        // Arrange
        var addressValidator = new InlineValidator<Address>();
        addressValidator.RuleFor(x => x.Line1).NotEmpty();
        addressValidator.RuleSet("Postal", () => addressValidator.RuleFor(x => x.Postcode).NotEmpty());

        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Address).SetValidator(addressValidator, "Postal");

        // Act
        var result = validator.Validate(new Person { Address = new Address() });

        // Assert
        Assert.Equal("Address.Postcode", Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public void Include_OutsideRuleSets_RunsRuleSetsOfIncludedValidator()
    {
        // Arrange
        var included = new InlineValidator<Person>();
        included.RuleSet("Names", () => included.RuleFor(x => x.Surname).NotEmpty());

        var validator = new InlineValidator<Person>();
        validator.Include(included);

        // Act
        var result = validator.Validate(new Person(), options => options.IncludeRuleSets("Names"));

        // Assert
        Assert.Equal("Surname", Assert.Single(result.Errors).PropertyName);
    }
}

public class PropertySelectionTests
{
    [Fact]
    public void IncludeProperties_WithNames_ValidatesOnlyThem()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotEmpty();
        validator.RuleFor(x => x.Forename).NotEmpty();
        validator.RuleFor(x => x.Email).NotEmpty();

        // Act
        var result = validator.Validate(new Person(), options => options.IncludeProperties("Surname", "Email"));

        // Assert
        Assert.Equal(["Surname", "Email"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void IncludeProperties_WithExpressions_ValidatesOnlyThem()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotEmpty();
        validator.RuleFor(x => x.Forename).NotEmpty();

        // Act
        var result = validator.Validate(new Person(), options => options.IncludeProperties(x => x.Forename));

        // Assert
        Assert.Equal("Forename", Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public void IncludeProperties_WithNestedPath_ReachesChildRule()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Address).ChildRules(address =>
        {
            address.RuleFor(x => x.Line1).NotEmpty();
            address.RuleFor(x => x.Postcode).NotEmpty();
        });

        // Act
        var result = validator.Validate(new Person { Address = new Address() }, options => options.IncludeProperties("Address.Postcode"));

        // Assert
        Assert.Equal("Address.Postcode", Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public void IncludeProperties_WithCollectionPaths_FiltersElements()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleForEach(x => x.Orders).ChildRules(order =>
        {
            order.RuleFor(x => x.Amount).GreaterThan(0);
            order.RuleFor(x => x.ProductName).NotEmpty();
        });

        var person = new Person { Orders = [new Order(), new Order()] };

        // Act
        var single = validator.Validate(person, options => options.IncludeProperties("Orders[1].Amount"));
        var wildcard = validator.Validate(person, options => options.IncludeProperties("Orders[].Amount"));

        // Assert
        Assert.Equal("Orders[1].Amount", Assert.Single(single.Errors).PropertyName);
        Assert.Equal(["Orders[0].Amount", "Orders[1].Amount"], wildcard.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void IncludeProperties_WithParentPath_ValidatesWholeChild()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Address).ChildRules(address =>
        {
            address.RuleFor(x => x.Line1).NotEmpty();
            address.RuleFor(x => x.Postcode).NotEmpty();
        });
        validator.RuleFor(x => x.Surname).NotEmpty();

        // Act
        var result = validator.Validate(new Person { Address = new Address() }, options => options.IncludeProperties("Address"));

        // Assert
        Assert.Equal(["Address.Line1", "Address.Postcode"], result.Errors.Select(e => e.PropertyName));
    }
}
