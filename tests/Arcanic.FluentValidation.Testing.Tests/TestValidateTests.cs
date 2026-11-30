namespace Arcanic.FluentValidation.Testing.Tests;

public class TestValidateTests
{
    private readonly CustomerValidator _validator = new();

    [Fact]
    public void ShouldHaveValidationErrorFor_WithFailingProperty_ReturnsItsFailures()
    {
        // Act
        var result = _validator.TestValidate(new Customer());

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name)
            .WithErrorMessage("'Name' must not be empty.")
            .WithErrorCode("NotEmptyValidator")
            .WithSeverity(Severity.Error);
    }

    [Fact]
    public void ShouldHaveValidationErrorFor_WithValidProperty_Throws()
    {
        // Arrange
        var result = _validator.TestValidate(new Customer { Name = "Ada" });

        // Act
        var exception = Assert.Throws<ValidationTestException>(() => result.ShouldHaveValidationErrorFor(x => x.Name));

        // Assert
        Assert.StartsWith("Expected a validation error for property 'Name'.", exception.Message);
    }

    [Fact]
    public void ShouldNotHaveValidationErrorFor_WithFailingProperty_Throws()
    {
        // Arrange
        var result = _validator.TestValidate(new Customer());

        // Act
        var exception = Assert.Throws<ValidationTestException>(() => result.ShouldNotHaveValidationErrorFor(x => x.Name));

        // Assert
        Assert.Contains("'Name' must not be empty.", exception.Message);
    }

    [Fact]
    public void ShouldNotHaveAnyValidationErrors_WithValidObject_Passes()
    {
        // Act
        var result = _validator.TestValidate(new Customer { Name = "Ada", Address = new CustomerAddress { City = "London" } });

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
        result.ShouldNotHaveValidationErrorFor("Name");
    }

    [Fact]
    public void ShouldHaveValidationErrorFor_WithNestedAndIndexedPaths_Matches()
    {
        // Act
        var result = _validator.TestValidate(new Customer
        {
            Name = "Ada",
            Address = new CustomerAddress(),
            Orders = [new CustomerOrder { Total = 1 }, new CustomerOrder { Total = 0 }],
        });

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Address!.City);
        result.ShouldHaveValidationErrorFor(x => x.Orders[1].Total).WithMessageArgument("ComparisonValue", 0m);
        result.ShouldNotHaveValidationErrorFor(x => x.Orders[0].Total);
        result.ShouldHaveValidationErrorFor("Orders[1].Total");
    }

    [Fact]
    public void ShouldHaveValidationErrorFor_WithIndexFromVariable_EvaluatesIt()
    {
        // Arrange
        var index = 0;

        // Act
        var result = _validator.TestValidate(new Customer { Name = "Ada", Orders = [new CustomerOrder()] });

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Orders[index].Total);
    }

    [Fact]
    public void WithErrorMessage_WithWrongMessage_ThrowsWithActualMessage()
    {
        // Arrange
        var result = _validator.TestValidate(new Customer());

        // Act
        var exception = Assert.Throws<ValidationTestException>(() => result.ShouldHaveValidationErrorFor(x => x.Name).WithErrorMessage("Nope"));

        // Assert
        Assert.Equal("Expected an error message of 'Nope'. Actual message was ''Name' must not be empty.'.", exception.Message);
    }

    [Fact]
    public void Only_WithOtherFailures_Throws()
    {
        // Arrange
        var result = _validator.TestValidate(new Customer { Address = new CustomerAddress() });

        // Act & Assert
        Assert.Throws<ValidationTestException>(() => result.ShouldHaveValidationErrorFor(x => x.Name).Only());
    }

    [Fact]
    public void Only_WithNoOtherFailures_Passes()
    {
        // Act
        var result = _validator.TestValidate(new Customer());

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name).Only();
    }

    [Fact]
    public void WithoutAssertions_CheckNoMatchedFailureHasValue()
    {
        // Act
        var result = _validator.TestValidate(new Customer());

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name)
            .WithoutErrorCode("Other")
            .WithoutSeverity(Severity.Warning)
            .WithoutErrorMessage("Other");
        Assert.Throws<ValidationTestException>(() => result.ShouldHaveValidationErrorFor(x => x.Name).WithoutErrorCode("NotEmptyValidator"));
    }

    [Fact]
    public void ShouldHaveAnyValidationError_WithValidObject_Throws()
    {
        // Arrange
        var result = _validator.TestValidate(new Customer { Name = "Ada" });

        // Act & Assert
        Assert.Throws<ValidationTestException>(() => result.ShouldHaveAnyValidationError());
    }

    [Fact]
    public async Task TestValidateAsync_WithRuleSets_RunsSelectedRules()
    {
        // Act
        var result = await _validator.TestValidateAsync(new Customer { Name = "Ada" }, options => options.IncludeRuleSets("Strict"), TestContext.Current.CancellationToken);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Email).WithCustomState("strict").Only();
        Assert.Equal(["Strict"], result.RuleSetsExecuted);
    }

    private sealed class Customer
    {
        public string? Name { get; set; }

        public string? Email { get; set; }

        public CustomerAddress? Address { get; set; }

        public List<CustomerOrder> Orders { get; set; } = [];
    }

    private sealed class CustomerAddress
    {
        public string? City { get; set; }
    }

    private sealed class CustomerOrder
    {
        public decimal Total { get; set; }
    }

    private sealed class CustomerValidator : AbstractValidator<Customer>
    {
        public CustomerValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Address).ChildRules(address => address.RuleFor(x => x.City).NotEmpty());
            RuleForEach(x => x.Orders).ChildRules(order => order.RuleFor(x => x.Total).GreaterThan(0m));
            RuleSet("Strict", () => RuleFor(x => x.Email).MustAsync((email, _) => Task.FromResult(email is not null)).WithState(_ => "strict"));
        }
    }
}
