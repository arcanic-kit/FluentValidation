using System.Globalization;
using global::FluentValidation;
using Arcanic.FluentValidation.ParityTests.Data;
using Ours = Arcanic.FluentValidation;
using Theirs = global::FluentValidation;

namespace Arcanic.FluentValidation.ParityTests;

/// <summary>
/// Parity scenarios for options, composition and edge cases beyond the basic validators.
/// </summary>
public class ExtendedParityTests
{
    [Fact]
    public void PlaceholderValues()
    {
        var ours = new Ours.InlineValidator<Customer>();
        ours.RuleFor(x => x.Surname).NotEmpty().Length(2, 5).MinimumLength(3).MaximumLength(4).Length(7).Matches("^[A-Z]");
        ours.RuleFor(x => x.Age).GreaterThan(x => x.MinimumAge).LessThan(150).InclusiveBetween(18, 65).ExclusiveBetween(0, 100);
        ours.RuleFor(x => x.PasswordConfirmation).Equal(x => x.Password).NotEqual("a");
        ours.RuleFor(x => x.Discount).PrecisionScale(4, 2, false);
        ours.RuleFor(x => x.Gender).IsInEnum();
        ours.RuleForEach(x => x.Nicknames).NotEmpty();

        var theirs = new Theirs.InlineValidator<Customer>();
        theirs.RuleFor(x => x.Surname).NotEmpty().Length(2, 5).MinimumLength(3).MaximumLength(4).Length(7).Matches("^[A-Z]");
        theirs.RuleFor(x => x.Age).GreaterThan(x => x.MinimumAge).LessThan(150).InclusiveBetween(18, 65).ExclusiveBetween(0, 100);
        theirs.RuleFor(x => x.PasswordConfirmation).Equal(x => x.Password).NotEqual("a");
        theirs.RuleFor(x => x.Discount).PrecisionScale(4, 2, false);
        theirs.RuleFor(x => x.Gender).IsInEnum();
        theirs.RuleForEach(x => x.Nicknames).NotEmpty();

        foreach (var customer in ParityTests.Samples())
        {
            Parity.AssertSamePlaceholders(ours.Validate(customer), theirs.Validate(customer));
        }
    }

    [Fact]
    public void StateAndSeverityProviders()
    {
        ParityTests.AssertParity(
            v =>
            {
                v.RuleFor(x => x.FirstName).NotEmpty().WithState(x => x.Id).WithSeverity(x => x.Id > 1 ? Ours.Severity.Info : Ours.Severity.Warning);
                v.RuleFor(x => x.Age).LessThan(100).WithState((_, age) => age * 2).WithSeverity((_, age) => age > 150 ? Ours.Severity.Error : Ours.Severity.Info);
                v.RuleForEach(x => x.Orders).Must(o => o.Amount > 0).WithState((_, order) => order.ProductName);
            },
            v =>
            {
                v.RuleFor(x => x.FirstName).NotEmpty().WithState(x => x.Id).WithSeverity(x => x.Id > 1 ? Theirs.Severity.Info : Theirs.Severity.Warning);
                v.RuleFor(x => x.Age).LessThan(100).WithState((_, age) => age * 2).WithSeverity((_, age) => age > 150 ? Theirs.Severity.Error : Theirs.Severity.Info);
                v.RuleForEach(x => x.Orders).Must(o => o.Amount > 0).WithState((_, order) => order.ProductName);
            });
    }

    [Fact]
    public void NamesInsideChildrenAndCollections()
    {
        ParityTests.AssertParity(
            v =>
            {
                v.RuleForEach(x => x.Orders)
                    .OverrideIndexer((_, _, order, index) => $"[{order.ProductName ?? index.ToString(CultureInfo.InvariantCulture)}]")
                    .ChildRules(order =>
                    {
                        order.RuleFor(x => x.Amount).GreaterThan(0).WithName("Order amount");
                        order.RuleFor(x => x.ProductName).NotEmpty().OverridePropertyName("Product");
                    });
                v.RuleForEach(x => x.Nicknames).NotNull().WithName("Alias").OverridePropertyName("Aliases");
                v.RuleFor(x => x.Address).ChildRules(address => address.RuleFor(x => x.Country!.Name).NotEmpty().When(x => x.Country != null));
            },
            v =>
            {
                v.RuleForEach(x => x.Orders)
                    .OverrideIndexer((_, _, order, index) => $"[{order.ProductName ?? index.ToString(CultureInfo.InvariantCulture)}]")
                    .ChildRules(order =>
                    {
                        order.RuleFor(x => x.Amount).GreaterThan(0).WithName("Order amount");
                        order.RuleFor(x => x.ProductName).NotEmpty().OverridePropertyName("Product");
                    });
                v.RuleForEach(x => x.Nicknames).NotNull().WithName("Alias").OverridePropertyName("Aliases");
                v.RuleFor(x => x.Address).ChildRules(address => address!.RuleFor(x => x!.Country!.Name).NotEmpty().When(x => x!.Country != null));
            });
    }

    [Fact]
    public void ModelLevelRules()
    {
        ParityTests.AssertParity(
            v =>
            {
                v.RuleFor(x => x).Must(x => x.Id > 0);
                v.RuleFor(x => x).Must(x => x.FirstName != null).WithMessage("{PropertyName} needs a first name.");
                v.RuleFor(x => x).Must(_ => false).WithName("Customer");
                v.RuleFor(x => x.FirstName + x.Surname).NotEmpty();
                v.RuleFor(x => x.Address).ChildRules(address => address.RuleFor(x => x).Must(x => x.Line1 != null));
                v.RuleForEach(x => x.Orders).ChildRules(order => order.RuleFor(x => x).Must(x => x.Amount > 0));
            },
            v =>
            {
                v.RuleFor(x => x).Must(x => x.Id > 0);
                v.RuleFor(x => x).Must(x => x.FirstName != null).WithMessage("{PropertyName} needs a first name.");
                v.RuleFor(x => x).Must(_ => false).WithName("Customer");
                v.RuleFor(x => x.FirstName + x.Surname).NotEmpty();
                v.RuleFor(x => x.Address).ChildRules(address => address!.RuleFor(x => x).Must(x => x!.Line1 != null));
                v.RuleForEach(x => x.Orders).ChildRules(order => order.RuleFor(x => x).Must(x => x.Amount > 0));
            });
    }

    [Fact]
    public void ChildValidatorsWithRuleSets()
    {
        var oursAddress = new Ours.InlineValidator<Address>();
        oursAddress.RuleFor(x => x.Line1).NotEmpty();
        oursAddress.RuleSet("Postal", () => oursAddress.RuleFor(x => x.Postcode).NotEmpty());
        var oursDog = new Ours.InlineValidator<Dog>();
        oursDog.RuleFor(x => x.Name).NotEmpty();
        oursDog.RuleSet("Strict", () => oursDog.RuleFor(x => x.Breed).NotEmpty());

        var theirsAddress = new Theirs.InlineValidator<Address>();
        theirsAddress.RuleFor(x => x.Line1).NotEmpty();
        theirsAddress.RuleSet("Postal", () => theirsAddress.RuleFor(x => x.Postcode).NotEmpty());
        var theirsDog = new Theirs.InlineValidator<Dog>();
        theirsDog.RuleFor(x => x.Name).NotEmpty();
        theirsDog.RuleSet("Strict", () => theirsDog.RuleFor(x => x.Breed).NotEmpty());

        ParityTests.AssertParity(
            v =>
            {
                v.RuleFor(x => x.Address).SetValidator(oursAddress, "Postal");
                v.RuleFor(x => x.Pet).SetInheritanceValidator(p => p.Add(oursDog, "Strict"));
            },
            v =>
            {
                v.RuleFor(x => x.Address).SetValidator(theirsAddress!, "Postal");
                v.RuleFor(x => x.Pet).SetInheritanceValidator(p => p.Add(theirsDog, "Strict"));
            });
    }

    [Fact]
    public void DependentRulesWithConditionsAndRuleSets()
    {
        var ours = new Ours.InlineValidator<Customer>();
        ours.RuleFor(x => x.FirstName).NotNull().DependentRules(() => ours.RuleFor(x => x.Surname).MaximumLength(5)).When(x => x.Id != 2);
        ours.RuleSet("Deps", () => ours.RuleFor(x => x.Email).NotEmpty().DependentRules(() => ours.RuleFor(x => x.Age).LessThan(100)));

        var theirs = new Theirs.InlineValidator<Customer>();
        theirs.RuleFor(x => x.FirstName).NotNull().DependentRules(() => theirs.RuleFor(x => x.Surname).MaximumLength(5)).When(x => x.Id != 2);
        theirs.RuleSet("Deps", () => theirs.RuleFor(x => x.Email).NotEmpty().DependentRules(() => theirs.RuleFor(x => x.Age).LessThan(100)));

        foreach (var customer in ParityTests.Samples())
        {
            Parity.AssertSameResult(ours.Validate(customer), theirs.Validate(customer));
            Parity.AssertSameResult(
                ours.Validate(customer, o => o.IncludeRuleSets("Deps")),
                theirs.Validate(customer, o => o.IncludeRuleSets("Deps")));
        }
    }

    [Fact]
    public void NullValues()
    {
        ParityTests.AssertParity(
            v =>
            {
                v.RuleFor(x => x.FirstName).Equal("Ada").NotEqual("Bob").Must(name => name != null);
                v.RuleFor(x => x.Password).Equal(x => x.PasswordConfirmation);
                v.RuleFor(x => x.NullableAge).Equal(36).NotEqual(0);
                v.RuleFor(x => x.Address).Null();
            },
            v =>
            {
                v.RuleFor(x => x.FirstName).Equal("Ada").NotEqual("Bob").Must(name => name != null);
                v.RuleFor(x => x.Password).Equal(x => x.PasswordConfirmation);
                v.RuleFor(x => x.NullableAge).Equal(36).NotEqual(0);
                v.RuleFor(x => x.Address).Null();
            });
    }

    [Theory]
    [InlineData("fr-FR")]
    [InlineData("de-DE")]
    [InlineData("en-US")]
    public void CultureSpecificFormatting(string cultureName)
    {
        // Only the formatting culture changes: the original library ships translated messages, this one only English so far.
        var previous = (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture);
        CultureInfo.CurrentCulture = new CultureInfo(cultureName);
        CultureInfo.CurrentUICulture = new CultureInfo("en-US");

        try
        {
            ParityTests.AssertParity(
                v =>
                {
                    v.RuleFor(x => x.Discount).GreaterThan(20000.5m).InclusiveBetween(0.5m, 10.25m);
                    v.RuleFor(x => x.DateOfBirth).LessThan(new DateTime(2020, 12, 31));
                    v.RuleFor(x => x.NullableDiscount).LessThan(1.25m).WithMessage("{PropertyValue:N2} / {ComparisonValue:N3}");
                },
                v =>
                {
                    v.RuleFor(x => x.Discount).GreaterThan(20000.5m).InclusiveBetween(0.5m, 10.25m);
                    v.RuleFor(x => x.DateOfBirth).LessThan(new DateTime(2020, 12, 31));
                    v.RuleFor(x => x.NullableDiscount).LessThan(1.25m).WithMessage("{PropertyValue:N2} / {ComparisonValue:N3}");
                });
        }
        finally
        {
            (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture) = previous;
        }
    }

    [Fact]
    public void CustomFailures()
    {
        ParityTests.AssertParity(
            v =>
            {
                v.RuleForEach(x => x.Orders).Custom((order, context) =>
                {
                    if (order.Amount <= 0)
                    {
                        context.AddFailure("Amount", "Amount must be positive");
                        context.AddFailure("Whole order is invalid");
                        context.AddFailure(new Ours.Results.ValidationFailure("Explicit", "Explicit failure") { ErrorCode = "X", Severity = Ours.Severity.Info });
                    }
                });
            },
            v =>
            {
                v.RuleForEach(x => x.Orders).Custom((order, context) =>
                {
                    if (order.Amount <= 0)
                    {
                        context.AddFailure("Amount", "Amount must be positive");
                        context.AddFailure("Whole order is invalid");
                        context.AddFailure(new Theirs.Results.ValidationFailure("Explicit", "Explicit failure") { ErrorCode = "X", Severity = Theirs.Severity.Info });
                    }
                });
            });
    }

    [Fact]
    public void ClassLevelCascadeWithChildValidators()
    {
        ParityTests.AssertParity(
            v =>
            {
                v.ClassLevelCascadeMode = Ours.CascadeMode.Stop;
                v.RuleForEach(x => x.Orders).ChildRules(o => o.RuleFor(x => x.Amount).GreaterThan(0));
                v.RuleFor(x => x.FirstName).NotEmpty();
            },
            v =>
            {
                v.ClassLevelCascadeMode = Theirs.CascadeMode.Stop;
                v.RuleForEach(x => x.Orders).ChildRules(o => o.RuleFor(x => x.Amount).GreaterThan(0));
                v.RuleFor(x => x.FirstName).NotEmpty();
            });
    }

    [Fact]
    public void RuleSetsExecutedWithPropertiesAndRuleSets()
    {
        var ours = new Ours.InlineValidator<Customer>();
        ours.RuleFor(x => x.FirstName).NotEmpty();
        ours.RuleSet("Extra", () => ours.RuleFor(x => x.Email).NotEmpty());

        var theirs = new Theirs.InlineValidator<Customer>();
        theirs.RuleFor(x => x.FirstName).NotEmpty();
        theirs.RuleSet("Extra", () => theirs.RuleFor(x => x.Email).NotEmpty());

        foreach (var customer in ParityTests.Samples())
        {
            Parity.AssertSameResult(
                ours.Validate(customer, o => o.IncludeProperties("FirstName").IncludeRuleSets("Extra")),
                theirs.Validate(customer, o => o.IncludeProperties("FirstName").IncludeRuleSets("Extra")));
            Parity.AssertSameResult(
                ours.Validate(customer, o => o.IncludeProperties("Email")),
                theirs.Validate(customer, o => o.IncludeProperties("Email")));
        }
    }

    [Fact]
    public void PreValidate()
    {
        foreach (var customer in ParityTests.Samples())
        {
            // Deliberate difference: when PreValidate stops validation, RuleSetsExecuted is empty here and null in the original library.
            Parity.AssertSameFailures(new OursPreValidator().Validate(customer), new TheirsPreValidator().Validate(customer));
        }
    }

    [Fact]
    public void NullModel()
    {
        var ourException = Record.Exception(() => new Ours.InlineValidator<Customer>().Validate((Customer)null!));
        var theirException = Record.Exception(() => new Theirs.InlineValidator<Customer>().Validate((Customer)null!));

        Assert.Equal(theirException?.GetType(), ourException?.GetType());
        Assert.Equal(theirException?.Message, ourException?.Message);
    }

    private sealed class OursPreValidator : Ours.AbstractValidator<Customer>
    {
        public OursPreValidator() => RuleFor(x => x.FirstName).NotEmpty();

        protected override bool PreValidate(Ours.ValidationContext<Customer> context, Ours.Results.ValidationResult result)
        {
            if (context.InstanceToValidate.Id != 0)
            {
                return true;
            }

            result.Errors.Add(new Ours.Results.ValidationFailure(string.Empty, "An id is required."));
            return false;
        }
    }

    private sealed class TheirsPreValidator : Theirs.AbstractValidator<Customer>
    {
        public TheirsPreValidator() => RuleFor(x => x.FirstName).NotEmpty();

        protected override bool PreValidate(Theirs.ValidationContext<Customer> context, Theirs.Results.ValidationResult result)
        {
            if (context.InstanceToValidate.Id != 0)
            {
                return true;
            }

            result.Errors.Add(new Theirs.Results.ValidationFailure(string.Empty, "An id is required."));
            return false;
        }
    }
}

public class DescriptorParityTests
{
    [Fact]
    public void ValidatorMetadataOfNullableProperties()
    {
        var ours = new Ours.InlineValidator<Customer>();
        ours.RuleFor(x => x.NullableAge).GreaterThan(0).LessThan(x => x.MinimumAge).InclusiveBetween(1, 10).ExclusiveBetween(1, 10);
        ours.RuleFor(x => x.Age).GreaterThan(0).InclusiveBetween(1, 10);
        ours.RuleFor(x => x.NullableDiscount).PrecisionScale(4, 2, false);
        ours.RuleFor(x => x.PasswordConfirmation).Equal(x => x.Password).NotEqual(x => x.FirstName).NotEqual("secret");

        var theirs = new Theirs.InlineValidator<Customer>();
        theirs.RuleFor(x => x.NullableAge).GreaterThan(0).LessThan(x => x.MinimumAge).InclusiveBetween(1, 10).ExclusiveBetween(1, 10);
        theirs.RuleFor(x => x.Age).GreaterThan(0).InclusiveBetween(1, 10);
        theirs.RuleFor(x => x.NullableDiscount).PrecisionScale(4, 2, false);
        theirs.RuleFor(x => x.PasswordConfirmation).Equal(x => x.Password).NotEqual(x => x.FirstName).NotEqual("secret");

        foreach (var member in new[] { "NullableAge", "Age", "NullableDiscount", "PasswordConfirmation" })
        {
            var expected = theirs.CreateDescriptor().GetValidatorsForMember(member).Select(v => Describe(
                v.Validator.Name,
                v.Validator is Theirs.Validators.IComparisonValidator c ? $"{c.Comparison}/{c.ValueToCompare}/{c.MemberToCompare?.Name}" : null,
                v.Validator is Theirs.Validators.IBetweenValidator b ? $"{b.From}-{b.To}" : null)).ToList();
            var actual = ours.CreateDescriptor().GetValidatorsForMember(member).Select(v => Describe(
                v.Validator.Name,
                v.Validator is Ours.Validators.IComparisonValidator c ? $"{c.Comparison}/{c.ValueToCompare}/{c.MemberToCompare?.Name}" : null,
                v.Validator is Ours.Validators.IBetweenValidator b ? $"{b.From}-{b.To}" : null)).ToList();

            Assert.Equal(expected, actual);
        }
    }

    private static string Describe(string name, string? comparison, string? range) => $"{name} | {comparison} | {range}";
}
