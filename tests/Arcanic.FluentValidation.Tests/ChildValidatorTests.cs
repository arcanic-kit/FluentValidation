using Arcanic.FluentValidation.Tests.Data.Models;
using Arcanic.FluentValidation.Tests.Data.Validators;

namespace Arcanic.FluentValidation.Tests;

public class ChildValidatorTests
{
    [Fact]
    public void SetValidator_PrefixesChildPaths()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Address).SetValidator(new AddressValidator());

        // Act
        var result = validator.Validate(new Person { Address = new Address { Postcode = "123" } });

        // Assert
        Assert.Equal(["Address.Line1", "Address.Postcode"], result.Errors.Select(e => e.PropertyName));
        Assert.Equal("'Line1' must not be empty.", result.Errors[0].ErrorMessage);
    }

    [Fact]
    public void SetValidator_WithNullValue_SkipsChild()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Address).SetValidator(new AddressValidator());

        // Act
        var result = validator.Validate(new Person());

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void SetValidator_AfterNotNull_ReportsBoth()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Address).NotNull().SetValidator(new AddressValidator());

        // Act
        var result = validator.Validate(new Person());

        // Assert
        Assert.Equal("Address", Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public void SetValidator_WithProvider_UsesInstance()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Address).SetValidator(person => person.Id > 0 ? (IValidator<Address>)new AddressValidator() : new InlineValidator<Address>());

        // Act
        var skipped = validator.Validate(new Person { Id = 0, Address = new Address() });
        var validated = validator.Validate(new Person { Id = 1, Address = new Address() });

        // Assert
        Assert.True(skipped.IsValid);
        Assert.False(validated.IsValid);
    }

    [Fact]
    public void SetValidator_DeeplyNested_BuildsFullPath()
    {
        // Arrange
        var countryValidator = new InlineValidator<Country>();
        countryValidator.RuleFor(x => x.Name).NotEmpty();

        var addressValidator = new InlineValidator<Address>();
        addressValidator.RuleFor(x => x.Country).SetValidator(countryValidator);

        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Address).SetValidator(addressValidator);

        // Act
        var failure = Assert.Single(validator.Validate(new Person { Address = new Address { Country = new Country() } }).Errors);

        // Assert
        Assert.Equal("Address.Country.Name", failure.PropertyName);
    }

    [Fact]
    public void SetValidator_WithValidatorOfBaseType_Works()
    {
        // Arrange
        var petValidator = new InlineValidator<Pet>();
        petValidator.RuleFor(x => x.Name).NotEmpty();

        var dogValidator = new InlineValidator<Dog>();
        dogValidator.Include(petValidator);

        // Act
        var failure = Assert.Single(dogValidator.Validate(new Dog { Breed = "Collie" }).Errors);

        // Assert
        Assert.Equal("Name", failure.PropertyName);
    }

    [Fact]
    public void ChildRules_DeclaresInlineRules()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Address).ChildRules(address =>
        {
            address.RuleFor(x => x.Line1).NotEmpty();
            address.RuleFor(x => x.Postcode).NotEmpty();
        });

        // Act
        var result = validator.Validate(new Person { Address = new Address { Line1 = "1 Main St" } });

        // Assert
        Assert.Equal("Address.Postcode", Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public void SetInheritanceValidator_PicksValidatorFromRuntimeType()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Pet).SetInheritanceValidator(v =>
        {
            v.Add(new DogValidator());
            v.Add(new CatValidator());
        });

        // Act
        var dog = validator.Validate(new Person { Pet = new Dog() });
        var cat = validator.Validate(new Person { Pet = new Cat { Lives = 10 } });

        // Assert
        Assert.Equal("Pet.Breed", Assert.Single(dog.Errors).PropertyName);
        Assert.Equal("Pet.Lives", Assert.Single(cat.Errors).PropertyName);
    }

    [Fact]
    public void Include_RunsRulesOfOtherValidatorOnSameObject()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.Include(new PersonNameValidator());
        validator.RuleFor(x => x.Email).NotEmpty();

        // Act
        var result = validator.Validate(new Person());

        // Assert
        Assert.Equal(["Surname", "Forename", "Email"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void Include_InsideChildValidator_KeepsChildPath()
    {
        // Arrange
        var lineValidator = new InlineValidator<Address>();
        lineValidator.RuleFor(x => x.Line1).NotEmpty();

        var addressValidator = new InlineValidator<Address>();
        addressValidator.Include(lineValidator);

        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Address).SetValidator(addressValidator);

        // Act
        var failure = Assert.Single(validator.Validate(new Person { Address = new Address() }).Errors);

        // Assert
        Assert.Equal("Address.Line1", failure.PropertyName);
    }

    [Fact]
    public void Include_WithWhenBlock_IsConditional()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.When(x => x.Id > 0, () => validator.Include(new PersonNameValidator()));

        // Act & Assert
        Assert.True(validator.Validate(new Person { Id = 0 }).IsValid);
        Assert.False(validator.Validate(new Person { Id = 1 }).IsValid);
    }
}

public class CollectionTests
{
    [Fact]
    public void RuleForEach_ReportsElementIndexes()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleForEach(x => x.Nicknames).NotEmpty();

        // Act
        var result = validator.Validate(new Person { Nicknames = ["ok", "", null] });

        // Assert
        Assert.Equal(["Nicknames[1]", "Nicknames[2]"], result.Errors.Select(e => e.PropertyName));
        Assert.Equal("'Nicknames' must not be empty.", result.Errors[0].ErrorMessage);
        Assert.Equal(1, result.Errors[0].FormattedMessagePlaceholderValues!["CollectionIndex"]);
    }

    [Fact]
    public void RuleForEach_WithCollectionIndexPlaceholder_FormatsMessage()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleForEach(x => x.Nicknames).NotEmpty().WithMessage("Nickname #{CollectionIndex} is empty.");

        // Act
        var failure = Assert.Single(validator.Validate(new Person { Nicknames = ["a", ""] }).Errors);

        // Assert
        Assert.Equal("Nickname #1 is empty.", failure.ErrorMessage);
    }

    [Fact]
    public void RuleForEach_WithNullCollection_Succeeds()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleForEach(x => x.Nicknames).NotEmpty();

        // Act
        var result = validator.Validate(new Person { Nicknames = null! });

        // Assert
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(null, new string[0])]
    [InlineData(new[] { "ok", "" }, new[] { "Tags[1]" })]
    public void RuleForEach_WithNullableCollectionProperty_SkipsNullAndValidatesElements(string[]? tags, string[] expectedPaths)
    {
        // Arrange: a nullable collection is selected without '!'.
        var validator = new InlineValidator<Person>();
        validator.RuleForEach(x => x.Tags).NotEmpty();

        // Act
        var result = validator.Validate(new Person { Tags = tags?.ToList() });

        // Assert
        Assert.Equal(expectedPaths, result.Errors.Select(e => e.PropertyName));
    }

    [Theory]
    [InlineData(null, new string[0])]
    [InlineData(new[] { "ok", "" }, new[] { "Tags[1]" })]
    public void ForEach_WithNullableCollectionProperty_SkipsNullAndValidatesElements(string[]? tags, string[] expectedPaths)
    {
        // Arrange: a nullable collection is selected without '!'.
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Tags).ForEach(tag => tag.NotEmpty());

        // Act
        var result = validator.Validate(new Person { Tags = tags?.ToList() });

        // Assert
        Assert.Equal(expectedPaths, result.Errors.Select(e => e.PropertyName));
    }

    [Theory]
    [InlineData(null, new string[0])]
    [InlineData(new[] { "ok", "toolong" }, new[] { "Tags[1]" })]
    public void TransformForEach_WithNullableCollectionProperty_SkipsNullAndValidatesElements(string[]? tags, string[] expectedPaths)
    {
        // Arrange: a nullable collection is selected without '!'.
        var validator = new InlineValidator<Person>();
        validator.TransformForEach(x => x.Tags, tag => tag.Length).LessThan(3);

        // Act
        var result = validator.Validate(new Person { Tags = tags?.ToList() });

        // Assert
        Assert.Equal(expectedPaths, result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void RuleForEach_WithChildValidator_PrefixesElementPath()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleForEach(x => x.Orders).SetValidator(new OrderValidator());

        // Act
        var result = validator.Validate(new Person { Orders = [new Order { ProductName = "A", Amount = 1 }, new Order { ProductName = "B" }] });

        // Assert
        Assert.Equal("Orders[1].Amount", Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public void RuleForEach_WithWhere_KeepsOriginalIndexes()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleForEach(x => x.Orders).Where(order => order.ProductName != "skip").ChildRules(order =>
        {
            order.RuleFor(x => x.Amount).GreaterThan(0);
        });

        // Act
        var result = validator.Validate(new Person { Orders = [new Order { ProductName = "skip" }, new Order()] });

        // Assert
        Assert.Equal("Orders[1].Amount", Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public void RuleForEach_WithOverrideIndexer_UsesCustomIndexer()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleForEach(x => x.Orders)
            .OverrideIndexer((_, _, order, _) => $"[{order.ProductName}]")
            .ChildRules(order => order.RuleFor(x => x.Amount).GreaterThan(0));

        // Act
        var failure = Assert.Single(validator.Validate(new Person { Orders = [new Order { ProductName = "Book" }] }).Errors);

        // Assert
        Assert.Equal("Orders[Book].Amount", failure.PropertyName);
    }

    [Fact]
    public void ForEach_ValidatesCollectionThenElements()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Nicknames).NotEmpty().ForEach(nickname => nickname.NotEmpty().MaximumLength(3));

        // Act
        var empty = validator.Validate(new Person { Nicknames = [] });
        var invalid = validator.Validate(new Person { Nicknames = ["ok", "toolong"] });

        // Assert
        Assert.Equal("Nicknames", Assert.Single(empty.Errors).PropertyName);
        var failure = Assert.Single(invalid.Errors);
        Assert.Equal("Nicknames[1]", failure.PropertyName);
        Assert.Equal("The length of 'Nicknames' must be 3 characters or fewer. You entered 7 characters.", failure.ErrorMessage);
    }

    [Fact]
    public void TransformForEach_ValidatesTransformedElements()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.TransformForEach(x => x.Orders, order => order.Amount).GreaterThan(0);

        // Act
        var failure = Assert.Single(validator.Validate(new Person { Orders = [new Order { Amount = 1 }, new Order { Amount = -1 }] }).Errors);

        // Assert
        Assert.Equal("Orders[1]", failure.PropertyName);
        Assert.Equal(-1m, failure.AttemptedValue);
    }

    [Fact]
    public void Transform_ValidatesTransformedValue()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.Transform(x => x.Surname, surname => surname?.Trim()).NotEmpty();

        // Act
        var failure = Assert.Single(validator.Validate(new Person { Surname = "   " }).Errors);

        // Assert
        Assert.Equal("Surname", failure.PropertyName);
        Assert.Equal(string.Empty, failure.AttemptedValue);
    }
}
