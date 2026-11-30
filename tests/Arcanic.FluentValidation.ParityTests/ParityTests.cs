using global::FluentValidation;
using Arcanic.FluentValidation.ParityTests.Data;
using Ours = Arcanic.FluentValidation;
using Theirs = global::FluentValidation;

namespace Arcanic.FluentValidation.ParityTests;

/// <summary>
/// Each test declares the same rules with both libraries and checks that they report the same failures for a set of inputs.
/// </summary>
public class ParityTests
{
    internal static IEnumerable<Customer> Samples()
    {
        yield return new Customer();
        yield return new Customer
        {
            Id = 1,
            FirstName = "  ",
            Surname = "abcdefghijklmnop",
            CustomerID = "x",
            Email = "a@b@c",
            CreditCard = "4012 8888 8888 1882",
            Password = "secret",
            PasswordConfirmation = "Secret",
            GenderName = "female",
            Age = 200,
            NullableAge = -1,
            MinimumAge = 300,
            Discount = 12345.678m,
            NullableDiscount = 1.500m,
            DateOfBirth = new DateTime(2030, 1, 1),
            Gender = (Gender)42,
            Permissions = (Permissions)8,
            Address = new Address { Country = new Country() },
            Orders = [new Order { ProductName = "Book", Amount = 1 }, new Order(), new Order { ProductName = "skip", Amount = -1 }],
            Nicknames = ["ok", "", null, "toolong"],
            Pet = new Dog(),
        };
        yield return new Customer
        {
            Id = 2,
            FirstName = "Ada",
            Surname = "Lovelace",
            CustomerID = "C-001",
            Email = "ada@example.com",
            CreditCard = "4012888888881881",
            Password = "a",
            PasswordConfirmation = "a",
            GenderName = "Female",
            Age = 36,
            NullableAge = 36,
            MinimumAge = 18,
            Discount = 1.5m,
            Gender = Gender.Female,
            Permissions = Permissions.Read | Permissions.Write,
            Address = new Address { Line1 = "1 Main St", Postcode = "12345", Country = new Country { Name = "UK" } },
            Orders = [new Order { ProductName = "Book", Amount = 10 }],
            Nicknames = ["Ada"],
            Pet = new Cat { Lives = 12 },
        };
    }

    internal static void AssertParity(
        Action<Ours.InlineValidator<Customer>> declareOurs,
        Action<Theirs.InlineValidator<Customer>> declareTheirs)
    {
        var ours = new Ours.InlineValidator<Customer>();
        var theirs = new Theirs.InlineValidator<Customer>();
        declareOurs(ours);
        declareTheirs(theirs);

        foreach (var customer in Samples())
        {
            Parity.AssertSameResult(ours.Validate(customer), theirs.Validate(customer));
        }
    }

    [Fact]
    public void NullAndEmptyValidators()
    {
        AssertParity(
            v =>
            {
                v.RuleFor(x => x.FirstName).NotNull().NotEmpty();
                v.RuleFor(x => x.Surname).Null().Empty();
                v.RuleFor(x => x.Orders).NotEmpty();
                v.RuleFor(x => x.Age).NotEmpty();
                v.RuleFor(x => x.DateOfBirth).NotEmpty();
                v.RuleFor(x => x.CustomerID).NotEmpty();
            },
            v =>
            {
                v.RuleFor(x => x.FirstName).NotNull().NotEmpty();
                v.RuleFor(x => x.Surname).Null().Empty();
                v.RuleFor(x => x.Orders).NotEmpty();
                v.RuleFor(x => x.Age).NotEmpty();
                v.RuleFor(x => x.DateOfBirth).NotEmpty();
                v.RuleFor(x => x.CustomerID).NotEmpty();
            });
    }

    [Fact]
    public void StringValidators()
    {
        AssertParity(
            v =>
            {
                v.RuleFor(x => x.Surname).Length(2, 10).MinimumLength(20).MaximumLength(3).Length(4);
                v.RuleFor(x => x.CustomerID).Matches("^C-[0-9]+$").Matches(@"^c", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                v.RuleFor(x => x.Email).EmailAddress();
                v.RuleFor(x => x.CreditCard).CreditCard();
                v.RuleFor(x => x.GenderName).IsEnumName(typeof(Gender)).IsEnumName(typeof(Gender), caseSensitive: false);
            },
            v =>
            {
                v.RuleFor(x => x.Surname).Length(2, 10).MinimumLength(20).MaximumLength(3).Length(4);
                v.RuleFor(x => x.CustomerID).Matches("^C-[0-9]+$").Matches(@"^c", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                v.RuleFor(x => x.Email).EmailAddress();
                v.RuleFor(x => x.CreditCard).CreditCard();
                v.RuleFor(x => x.GenderName).IsEnumName(typeof(Gender)).IsEnumName(typeof(Gender), caseSensitive: false);
            });
    }

    [Fact]
    public void ComparisonValidators()
    {
        AssertParity(
            v =>
            {
                v.RuleFor(x => x.Age).GreaterThan(0).LessThan(150).GreaterThanOrEqualTo(18).LessThanOrEqualTo(100);
                v.RuleFor(x => x.Age).GreaterThan(x => x.MinimumAge).LessThanOrEqualTo(x => x.MinimumAge);
                v.RuleFor(x => x.NullableAge).GreaterThan(0).LessThan(x => x.MinimumAge);
                v.RuleFor(x => x.Age).InclusiveBetween(18, 65).ExclusiveBetween(18, 65);
                v.RuleFor(x => x.NullableAge).InclusiveBetween(0, 10);
                v.RuleFor(x => x.DateOfBirth).LessThan(new DateTime(2025, 1, 1));
                v.RuleFor(x => x.PasswordConfirmation).Equal(x => x.Password).NotEqual("a");
                v.RuleFor(x => x.Surname).Equal("LOVELACE", StringComparer.OrdinalIgnoreCase);
            },
            v =>
            {
                v.RuleFor(x => x.Age).GreaterThan(0).LessThan(150).GreaterThanOrEqualTo(18).LessThanOrEqualTo(100);
                v.RuleFor(x => x.Age).GreaterThan(x => x.MinimumAge).LessThanOrEqualTo(x => x.MinimumAge);
                v.RuleFor(x => x.NullableAge).GreaterThan(0).LessThan(x => x.MinimumAge);
                v.RuleFor(x => x.Age).InclusiveBetween(18, 65).ExclusiveBetween(18, 65);
                v.RuleFor(x => x.NullableAge).InclusiveBetween(0, 10);
                v.RuleFor(x => x.DateOfBirth).LessThan(new DateTime(2025, 1, 1));
                v.RuleFor(x => x.PasswordConfirmation).Equal(x => x.Password).NotEqual("a");
                v.RuleFor(x => x.Surname).Equal("LOVELACE", StringComparer.OrdinalIgnoreCase);
            });
    }

    [Fact]
    public void EnumPrecisionAndPredicateValidators()
    {
        AssertParity(
            v =>
            {
                v.RuleFor(x => x.Gender).IsInEnum();
                v.RuleFor(x => x.Permissions).IsInEnum();
                v.RuleFor(x => x.Discount).PrecisionScale(4, 2, false);
                v.RuleFor(x => x.NullableDiscount).PrecisionScale(3, 2, false).PrecisionScale(3, 1, true);
                v.RuleFor(x => x.Surname).Must(name => name?.Length > 3).Must((c, name) => name != c.FirstName);
            },
            v =>
            {
                v.RuleFor(x => x.Gender).IsInEnum();
                v.RuleFor(x => x.Permissions).IsInEnum();
                v.RuleFor(x => x.Discount).PrecisionScale(4, 2, false);
                v.RuleFor(x => x.NullableDiscount).PrecisionScale(3, 2, false).PrecisionScale(3, 1, true);
                v.RuleFor(x => x.Surname).Must(name => name?.Length > 3).Must((c, name) => name != c.FirstName);
            });
    }

    [Fact]
    public void MessagesNamesAndOptions()
    {
        AssertParity(
            v =>
            {
                v.RuleFor(x => x.FirstName).NotEmpty().WithMessage("{PropertyName} ({PropertyPath}) was '{PropertyValue}'.");
                v.RuleFor(x => x.Surname).MaximumLength(5).WithMessage("{PropertyName}: {MaxLength}/{TotalLength}").WithName("Last name");
                v.RuleFor(x => x.CustomerID).NotEmpty().MinimumLength(3);
                v.RuleFor(x => x.Email).EmailAddress().OverridePropertyName("EmailAddress").WithErrorCode("Customer.Email").WithSeverity(Ours.Severity.Warning);
                v.RuleFor(x => x.Address!.Line1).NotEmpty().When(x => x.Address != null);
                v.RuleFor(x => x.Age).LessThan(100).WithMessage((c, age) => $"{c.Id}: {age} > {{ComparisonValue}}");
            },
            v =>
            {
                v.RuleFor(x => x.FirstName).NotEmpty().WithMessage("{PropertyName} ({PropertyPath}) was '{PropertyValue}'.");
                v.RuleFor(x => x.Surname).MaximumLength(5).WithMessage("{PropertyName}: {MaxLength}/{TotalLength}").WithName("Last name");
                v.RuleFor(x => x.CustomerID).NotEmpty().MinimumLength(3);
                v.RuleFor(x => x.Email).EmailAddress().OverridePropertyName("EmailAddress").WithErrorCode("Customer.Email").WithSeverity(Theirs.Severity.Warning);
                v.RuleFor(x => x.Address!.Line1).NotEmpty().When(x => x.Address != null);
                v.RuleFor(x => x.Age).LessThan(100).WithMessage((c, age) => $"{c.Id}: {age} > {{ComparisonValue}}");
            });
    }

    [Fact]
    public void Conditions()
    {
        AssertParity(
            v =>
            {
                v.RuleFor(x => x.FirstName).NotNull().MinimumLength(5).When(x => x.Id > 0, Ours.ApplyConditionTo.CurrentValidator);
                v.RuleFor(x => x.Surname).NotNull().Unless(x => x.Id == 2);
                v.When(x => x.Address != null, () =>
                {
                    v.RuleFor(x => x.Address!.Line1).NotEmpty().When(x => x.Address != null);
                    v.RuleFor(x => x.Address!.Postcode).NotEmpty();
                }).Otherwise(() => v.RuleFor(x => x.Email).NotEmpty());
                v.Unless(x => x.Age > 100, () => v.RuleFor(x => x.Age).GreaterThan(18));
            },
            v =>
            {
                v.RuleFor(x => x.FirstName).NotNull().MinimumLength(5).When(x => x.Id > 0, Theirs.ApplyConditionTo.CurrentValidator);
                v.RuleFor(x => x.Surname).NotNull().Unless(x => x.Id == 2);
                v.When(x => x.Address != null, () =>
                {
                    v.RuleFor(x => x.Address!.Line1).NotEmpty().When(x => x.Address != null);
                    v.RuleFor(x => x.Address!.Postcode).NotEmpty();
                }).Otherwise(() => v.RuleFor(x => x.Email).NotEmpty());
                v.Unless(x => x.Age > 100, () => v.RuleFor(x => x.Age).GreaterThan(18));
            });
    }

    [Fact]
    public void CascadeModes()
    {
        AssertParity(
            v =>
            {
                v.RuleLevelCascadeMode = Ours.CascadeMode.Stop;
                v.RuleFor(x => x.FirstName).NotNull().NotEmpty().MinimumLength(10);
                v.RuleFor(x => x.Surname).Cascade(Ours.CascadeMode.Continue).NotNull().MinimumLength(50).MaximumLength(2);
                v.RuleForEach(x => x.Nicknames).NotNull().NotEmpty().MaximumLength(3);
            },
            v =>
            {
                v.RuleLevelCascadeMode = Theirs.CascadeMode.Stop;
                v.RuleFor(x => x.FirstName).NotNull().NotEmpty().MinimumLength(10);
                v.RuleFor(x => x.Surname).Cascade(Theirs.CascadeMode.Continue).NotNull().MinimumLength(50).MaximumLength(2);
                v.RuleForEach(x => x.Nicknames).NotNull().NotEmpty().MaximumLength(3);
            });

        AssertParity(
            v =>
            {
                v.ClassLevelCascadeMode = Ours.CascadeMode.Stop;
                v.RuleFor(x => x.Age).GreaterThan(1000);
                v.RuleFor(x => x.FirstName).NotEmpty();
            },
            v =>
            {
                v.ClassLevelCascadeMode = Theirs.CascadeMode.Stop;
                v.RuleFor(x => x.Age).GreaterThan(1000);
                v.RuleFor(x => x.FirstName).NotEmpty();
            });
    }

    [Fact]
    public void ChildValidators()
    {
        var oursCountry = new Ours.InlineValidator<Country>();
        oursCountry.RuleFor(x => x.Name).NotEmpty();
        var oursAddress = new Ours.InlineValidator<Address>();
        oursAddress.RuleFor(x => x.Line1).NotEmpty();
        oursAddress.RuleFor(x => x.Postcode).NotEmpty().Length(5);
        oursAddress.RuleFor(x => x.Country).NotNull().SetValidator(oursCountry);

        var theirsCountry = new Theirs.InlineValidator<Country>();
        theirsCountry.RuleFor(x => x.Name).NotEmpty();
        var theirsAddress = new Theirs.InlineValidator<Address>();
        theirsAddress.RuleFor(x => x.Line1).NotEmpty();
        theirsAddress.RuleFor(x => x.Postcode).NotEmpty().Length(5);
        theirsAddress.RuleFor(x => x.Country).NotNull().SetValidator(theirsCountry!);

        AssertParity(
            v =>
            {
                v.RuleFor(x => x.Address).NotNull().SetValidator(oursAddress);
                v.RuleFor(x => x.Address).ChildRules(a => a.RuleFor(x => x.Line1).MinimumLength(50));
            },
            v =>
            {
                v.RuleFor(x => x.Address).NotNull().SetValidator(theirsAddress!);
                v.RuleFor(x => x.Address).ChildRules(a => a!.RuleFor(x => x!.Line1).MinimumLength(50));
            });
    }

    [Fact]
    public void InheritanceAndInclude()
    {
        var oursDog = new Ours.InlineValidator<Dog>();
        oursDog.RuleFor(x => x.Breed).NotEmpty();
        var oursCat = new Ours.InlineValidator<Cat>();
        oursCat.RuleFor(x => x.Lives).InclusiveBetween(1, 9);
        var oursNames = new Ours.InlineValidator<Customer>();
        oursNames.RuleFor(x => x.FirstName).NotEmpty();
        oursNames.RuleFor(x => x.Surname).MaximumLength(8);

        var theirsDog = new Theirs.InlineValidator<Dog>();
        theirsDog.RuleFor(x => x.Breed).NotEmpty();
        var theirsCat = new Theirs.InlineValidator<Cat>();
        theirsCat.RuleFor(x => x.Lives).InclusiveBetween(1, 9);
        var theirsNames = new Theirs.InlineValidator<Customer>();
        theirsNames.RuleFor(x => x.FirstName).NotEmpty();
        theirsNames.RuleFor(x => x.Surname).MaximumLength(8);

        AssertParity(
            v =>
            {
                v.RuleFor(x => x.Pet).SetInheritanceValidator(p =>
                {
                    p.Add(oursDog);
                    p.Add(oursCat);
                });
                v.Include(oursNames);
                v.RuleFor(x => x.Email).NotEmpty();
            },
            v =>
            {
                v.RuleFor(x => x.Pet).SetInheritanceValidator(p =>
                {
                    p.Add(theirsDog);
                    p.Add(theirsCat);
                });
                v.Include(theirsNames);
                v.RuleFor(x => x.Email).NotEmpty();
            });
    }

    [Fact]
    public void Collections()
    {
        var oursOrder = new Ours.InlineValidator<Order>();
        oursOrder.RuleFor(x => x.ProductName).NotEmpty();
        oursOrder.RuleFor(x => x.Amount).GreaterThan(0);

        var theirsOrder = new Theirs.InlineValidator<Order>();
        theirsOrder.RuleFor(x => x.ProductName).NotEmpty();
        theirsOrder.RuleFor(x => x.Amount).GreaterThan(0);

        AssertParity(
            v =>
            {
                v.RuleForEach(x => x.Nicknames).NotEmpty().WithMessage("#{CollectionIndex}: {PropertyName} is empty");
                v.RuleForEach(x => x.Nicknames).MaximumLength(3);
                v.RuleForEach(x => x.Orders).SetValidator(oursOrder);
                v.RuleForEach(x => x.Orders).Where(o => o.ProductName != "skip").ChildRules(o => o.RuleFor(x => x.Amount).LessThan(5));
                v.RuleForEach(x => x.Orders).OverrideIndexer((_, _, o, i) => $"[{o.ProductName ?? i.ToString(System.Globalization.CultureInfo.InvariantCulture)}]").Must(o => o.Amount != 0);
                v.RuleFor(x => x.Nicknames).NotEmpty().ForEach(n => n.NotNull().MinimumLength(2));
            },
            v =>
            {
                v.RuleForEach(x => x.Nicknames).NotEmpty().WithMessage("#{CollectionIndex}: {PropertyName} is empty");
                v.RuleForEach(x => x.Nicknames).MaximumLength(3);
                v.RuleForEach(x => x.Orders).SetValidator(theirsOrder);
                v.RuleForEach(x => x.Orders).Where(o => o.ProductName != "skip").ChildRules(o => o.RuleFor(x => x.Amount).LessThan(5));
                v.RuleForEach(x => x.Orders).OverrideIndexer((_, _, o, i) => $"[{o.ProductName ?? i.ToString(System.Globalization.CultureInfo.InvariantCulture)}]").Must(o => o.Amount != 0);
                v.RuleFor(x => x.Nicknames).NotEmpty().ForEach(n => n.NotNull().MinimumLength(2));
            });
    }

    [Fact]
    public void DependentRulesAndCustom()
    {
        AssertParity(
            v =>
            {
                v.RuleFor(x => x.FirstName).NotNull().DependentRules(() => v.RuleFor(x => x.Surname).MaximumLength(5));
                v.RuleFor(x => x.Email).Custom((email, context) =>
                {
                    if (email?.Contains('@') != true || email.Count(c => c == '@') > 1)
                    {
                        context.AddFailure("{PropertyName} looks wrong");
                        context.AddFailure("Other", "Second failure");
                    }
                });
            },
            v =>
            {
                v.RuleFor(x => x.FirstName).NotNull().DependentRules(() => v.RuleFor(x => x.Surname).MaximumLength(5));
                v.RuleFor(x => x.Email).Custom((email, context) =>
                {
                    if (email?.Contains('@') != true || email.Count(c => c == '@') > 1)
                    {
                        context.AddFailure("{PropertyName} looks wrong");
                        context.AddFailure("Other", "Second failure");
                    }
                });
            });
    }

    [Theory]
    [InlineData("")]
    [InlineData("Create")]
    [InlineData("create,default")]
    [InlineData("Update")]
    [InlineData("*")]
    public void RuleSets(string ruleSetList)
    {
        var ruleSets = ruleSetList.Split(',', StringSplitOptions.RemoveEmptyEntries);

        var oursAddress = new Ours.InlineValidator<Address>();
        oursAddress.RuleFor(x => x.Line1).NotEmpty();
        oursAddress.RuleSet("Create", () => oursAddress.RuleFor(x => x.Postcode).NotEmpty());

        var theirsAddress = new Theirs.InlineValidator<Address>();
        theirsAddress.RuleFor(x => x.Line1).NotEmpty();
        theirsAddress.RuleSet("Create", () => theirsAddress.RuleFor(x => x.Postcode).NotEmpty());

        var ours = new Ours.InlineValidator<Customer>();
        ours.RuleFor(x => x.Id).GreaterThan(0);
        ours.RuleSet("Create", () =>
        {
            ours.RuleFor(x => x.FirstName).NotEmpty();
            ours.RuleFor(x => x.Address).SetValidator(oursAddress);
            ours.RuleForEach(x => x.Orders).ChildRules(o => o.RuleFor(x => x.Amount).GreaterThan(0));
        });
        ours.RuleSet("Update, Create", () => ours.RuleFor(x => x.Email).NotEmpty());

        var theirs = new Theirs.InlineValidator<Customer>();
        theirs.RuleFor(x => x.Id).GreaterThan(0);
        theirs.RuleSet("Create", () =>
        {
            theirs.RuleFor(x => x.FirstName).NotEmpty();
            theirs.RuleFor(x => x.Address).SetValidator(theirsAddress!);
            theirs.RuleForEach(x => x.Orders).ChildRules(o => o.RuleFor(x => x.Amount).GreaterThan(0));
        });
        theirs.RuleSet("Update, Create", () => theirs.RuleFor(x => x.Email).NotEmpty());

        foreach (var customer in Samples())
        {
            var ourResult = ruleSets.Length == 0 ? ours.Validate(customer) : ours.Validate(customer, o => o.IncludeRuleSets(ruleSets));
            var theirResult = ruleSets.Length == 0 ? theirs.Validate(customer) : theirs.Validate(customer, o => o.IncludeRuleSets(ruleSets));

            Parity.AssertSameResult(ourResult, theirResult);
        }
    }

    [Theory]
    [InlineData("FirstName")]
    [InlineData("Address")]
    [InlineData("Address.Line1")]
    [InlineData("Orders[1].Amount")]
    [InlineData("Orders[].ProductName")]
    [InlineData("Nicknames[1]")]
    public void IncludeProperties(string property)
    {
        var ours = new Ours.InlineValidator<Customer>();
        ours.RuleFor(x => x.FirstName).NotEmpty();
        ours.RuleFor(x => x.Surname).NotEmpty();
        ours.RuleFor(x => x.Address).ChildRules(a =>
        {
            a.RuleFor(x => x.Line1).NotEmpty();
            a.RuleFor(x => x.Postcode).NotEmpty();
        });
        ours.RuleForEach(x => x.Orders).ChildRules(o =>
        {
            o.RuleFor(x => x.Amount).GreaterThan(0);
            o.RuleFor(x => x.ProductName).NotEmpty();
        });
        ours.RuleForEach(x => x.Nicknames).NotEmpty();

        var theirs = new Theirs.InlineValidator<Customer>();
        theirs.RuleFor(x => x.FirstName).NotEmpty();
        theirs.RuleFor(x => x.Surname).NotEmpty();
        theirs.RuleFor(x => x.Address).ChildRules(a =>
        {
            a!.RuleFor(x => x!.Line1).NotEmpty();
            a.RuleFor(x => x!.Postcode).NotEmpty();
        });
        theirs.RuleForEach(x => x.Orders).ChildRules(o =>
        {
            o.RuleFor(x => x.Amount).GreaterThan(0);
            o.RuleFor(x => x.ProductName).NotEmpty();
        });
        theirs.RuleForEach(x => x.Nicknames).NotEmpty();

        foreach (var customer in Samples())
        {
            Parity.AssertSameFailures(
                ours.Validate(customer, o => o.IncludeProperties(property)),
                theirs.Validate(customer, o => o.IncludeProperties(property)));
        }
    }

    [Fact]
    public void IncludePropertiesWithRuleSets()
    {
        var ours = new Ours.InlineValidator<Customer>();
        ours.RuleFor(x => x.FirstName).NotEmpty();
        ours.RuleFor(x => x.Surname).NotEmpty();
        ours.RuleSet("Extra", () => ours.RuleFor(x => x.Email).NotEmpty());

        var theirs = new Theirs.InlineValidator<Customer>();
        theirs.RuleFor(x => x.FirstName).NotEmpty();
        theirs.RuleFor(x => x.Surname).NotEmpty();
        theirs.RuleSet("Extra", () => theirs.RuleFor(x => x.Email).NotEmpty());

        foreach (var customer in Samples())
        {
            Parity.AssertSameFailures(
                ours.Validate(customer, o => o.IncludeProperties("FirstName").IncludeRuleSets("Extra")),
                theirs.Validate(customer, o => o.IncludeProperties("FirstName").IncludeRuleSets("Extra")));
        }
    }

    [Fact]
    public async Task AsyncRules()
    {
        var ours = new Ours.InlineValidator<Customer>();
        ours.RuleFor(x => x.Email).MustAsync((email, _) => Task.FromResult(email?.EndsWith(".com", StringComparison.Ordinal) == true));
        ours.RuleFor(x => x.FirstName).NotEmpty().WhenAsync((c, _) => Task.FromResult(c.Id > 0));
        ours.WhenAsync((c, _) => Task.FromResult(c.Age > 100), () => ours.RuleFor(x => x.Age).LessThan(150));

        var theirs = new Theirs.InlineValidator<Customer>();
        theirs.RuleFor(x => x.Email).MustAsync((email, _) => Task.FromResult(email?.EndsWith(".com", StringComparison.Ordinal) == true));
        theirs.RuleFor(x => x.FirstName).NotEmpty().WhenAsync((c, _) => Task.FromResult(c.Id > 0));
        theirs.WhenAsync((c, _) => Task.FromResult(c.Age > 100), () => theirs.RuleFor(x => x.Age).LessThan(150));

        foreach (var customer in Samples())
        {
            Parity.AssertSameResult(
                await ours.ValidateAsync(customer, TestContext.Current.CancellationToken),
                await theirs.ValidateAsync(customer, TestContext.Current.CancellationToken));
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("Names")]
    [InlineData("Other")]
    [InlineData("Names,default")]
    public void IncludeWithRuleSets(string ruleSetList)
    {
        var ruleSets = ruleSetList.Split(',', StringSplitOptions.RemoveEmptyEntries);

        var oursIncluded = new Ours.InlineValidator<Customer>();
        oursIncluded.RuleFor(x => x.FirstName).NotEmpty();
        oursIncluded.RuleSet("Names", () => oursIncluded.RuleFor(x => x.Surname).MaximumLength(3));
        var oursOther = new Ours.InlineValidator<Customer>();
        oursOther.RuleFor(x => x.Email).NotEmpty();
        oursOther.RuleSet("Other", () => oursOther.RuleFor(x => x.Age).LessThan(10));

        var theirsIncluded = new Theirs.InlineValidator<Customer>();
        theirsIncluded.RuleFor(x => x.FirstName).NotEmpty();
        theirsIncluded.RuleSet("Names", () => theirsIncluded.RuleFor(x => x.Surname).MaximumLength(3));
        var theirsOther = new Theirs.InlineValidator<Customer>();
        theirsOther.RuleFor(x => x.Email).NotEmpty();
        theirsOther.RuleSet("Other", () => theirsOther.RuleFor(x => x.Age).LessThan(10));

        var ours = new Ours.InlineValidator<Customer>();
        ours.Include(oursIncluded);
        ours.RuleSet("Other", () => ours.Include(oursOther));

        var theirs = new Theirs.InlineValidator<Customer>();
        theirs.Include(theirsIncluded);
        theirs.RuleSet("Other", () => theirs.Include(theirsOther));

        foreach (var customer in Samples())
        {
            var ourResult = ruleSets.Length == 0 ? ours.Validate(customer) : ours.Validate(customer, o => o.IncludeRuleSets(ruleSets));
            var theirResult = ruleSets.Length == 0 ? theirs.Validate(customer) : theirs.Validate(customer, o => o.IncludeRuleSets(ruleSets));

            Parity.AssertSameResult(ourResult, theirResult);
        }
    }

    [Fact]
    public void ValidationExceptionMessage()
    {
        var ours = new Ours.InlineValidator<Customer>();
        ours.RuleFor(x => x.FirstName).NotEmpty();
        ours.RuleFor(x => x.Age).GreaterThan(0).WithSeverity(Ours.Severity.Info);

        var theirs = new Theirs.InlineValidator<Customer>();
        theirs.RuleFor(x => x.FirstName).NotEmpty();
        theirs.RuleFor(x => x.Age).GreaterThan(0).WithSeverity(Theirs.Severity.Info);

        var ourException = Assert.Throws<Ours.ValidationException>(() => Ours.ValidatorExtensions.ValidateAndThrow(ours, new Customer()));
        var theirException = Assert.Throws<Theirs.ValidationException>(() => theirs.ValidateAndThrow(new Customer()));

        Assert.Equal(theirException.Message, ourException.Message);
    }
}
