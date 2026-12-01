<p align="center">
  <img src="https://raw.githubusercontent.com/arcanic-kit/FluentValidation/main/assets/images/logo.png" alt="Arcanic FluentValidation logo" width="140" />
</p>

<h1 align="center">Arcanic FluentValidation</h1>

<p align="center">
  ✨ Strongly-typed validation rules for .NET, written as fluent C# —<br />
  with nullable-aware APIs and <code>Microsoft.Extensions.DependencyInjection</code> registration.
</p>

<p align="center">
  <a href="https://www.nuget.org/packages/Arcanic.FluentValidation"><img src="https://img.shields.io/nuget/v/Arcanic.FluentValidation?style=for-the-badge&logo=nuget&logoColor=white&label=NuGet&color=8258E0" alt="NuGet version" /></a>
  <a href="https://www.nuget.org/packages/Arcanic.FluentValidation"><img src="https://img.shields.io/nuget/dt/Arcanic.FluentValidation?style=for-the-badge&logo=nuget&logoColor=white&label=Downloads&color=9B45D6" alt="NuGet downloads" /></a>
  <a href="https://github.com/arcanic-kit/FluentValidation/actions/workflows/build-and-test.yml"><img src="https://img.shields.io/github/actions/workflow/status/arcanic-kit/FluentValidation/build-and-test.yml?style=for-the-badge&logo=githubactions&logoColor=white&label=Build" alt="Build" /></a>
  <a href="https://dotnet.microsoft.com"><img src="https://img.shields.io/badge/.NET-10%20%7C%2011-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 10 | 11" /></a>
  <a href="https://github.com/arcanic-kit/FluentValidation/blob/main/LICENSE"><img src="https://img.shields.io/github/license/arcanic-kit/FluentValidation?style=for-the-badge&color=B026B5" alt="MIT license" /></a>
</p>

## 🌟 Features

- ✍️ **Fluent rules**: `RuleFor(x => x.Email).NotEmpty().EmailAddress()`
- 🧰 **Built-in validators** for nulls, emptiness, lengths, formats, comparisons, ranges, enums and decimals
- 🔀 **Conditions**: `When`, `Unless` and `Otherwise`, on one rule or on a whole block of rules
- 🧩 **Composition**: nested validators, inline child rules, collections, polymorphic properties and `Include`
- 🎯 **Rule sets and property selection**: run only the rules you need
- ⏳ **Async rules** for checks that need I/O
- 💉 **Dependency injection**: register every validator of an assembly in one call
- 🧪 **Test helpers** that work with any test framework
- 🔁 **Same API as FluentValidation**: every result is checked against the original library by a parity test suite

## 📦 Installation

```bash
dotnet add package Arcanic.FluentValidation
dotnet add package Arcanic.FluentValidation.Testing   # in test projects
```

> 🎯 Targets **.NET 10** and **.NET 11**. On .NET 11 the package depends on nothing outside Arcanic.FluentValidation, because `Microsoft.Extensions.DependencyInjection.Abstractions` ships with the framework.
>
> 🔢 The major version follows .NET: **11.x** supports .NET 10 and 11.

## 🚀 Quick start

### 1️⃣ Write a validator

```csharp
using Arcanic.FluentValidation;

public class CustomerValidator : AbstractValidator<Customer>
{
    public CustomerValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Age).InclusiveBetween(18, 120);
        RuleFor(x => x.Address).NotNull().SetValidator(new AddressValidator());
    }
}
```

### 2️⃣ Register it

```csharp
builder.Services.AddArcanicFluentValidation()
    .AddValidatorsFromAssemblyContaining<CustomerValidator>();
```

Every validator class in the assembly is registered as `IValidator<T>` and as itself. Validators are scoped by default:

```csharp
builder.Services.AddArcanicFluentValidation(config =>
{
    config.ValidatorLifetime = ServiceLifetime.Singleton; // validators are thread-safe once built
    config.IncludeInternalTypes = true;                   // also register internal validator classes
});
```

### 3️⃣ Validate

```csharp
public class CustomerService(IValidator<Customer> validator)
{
    public async Task CreateAsync(Customer customer, CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(customer, cancellationToken);

        if (!result.IsValid)
        {
            // result.Errors: PropertyName, ErrorMessage, ErrorCode, Severity, AttemptedValue...
            // result.ToDictionary(): property path -> messages, ready for a problem details response
        }
    }
}
```

`ValidateAndThrow` / `ValidateAndThrowAsync` throw a `ValidationException` instead.

## 🧰 Built-in validators

| Validator | Checks that the value… | Error code |
|-----------|------------------------|------------|
| `NotNull()` / `Null()` | is not / is `null` | `NotNullValidator` / `NullValidator` |
| `NotEmpty()` / `Empty()` | is not / is `null`, blank, an empty collection or `default` | `NotEmptyValidator` / `EmptyValidator` |
| `Length(min, max)`, `Length(exact)` | has a length within the range, or exactly that length | `LengthValidator`, `ExactLengthValidator` |
| `MinimumLength(n)` / `MaximumLength(n)` | is at least / at most `n` characters long | `MinimumLengthValidator` / `MaximumLengthValidator` |
| `Matches(regex)` | matches a regular expression | `RegularExpressionValidator` |
| `EmailAddress()` | contains exactly one inner `@` | `EmailValidator` |
| `CreditCard()` | passes the Luhn checksum | `CreditCardValidator` |
| `Equal(x)` / `NotEqual(x)` | is / isn't equal to a value or another property | `EqualValidator` / `NotEqualValidator` |
| `LessThan`, `LessThanOrEqualTo`, `GreaterThan`, `GreaterThanOrEqualTo` | compares with a value or another property | `LessThanValidator`… |
| `InclusiveBetween(a, b)` / `ExclusiveBetween(a, b)` | is within a range | `InclusiveBetweenValidator` / `ExclusiveBetweenValidator` |
| `IsInEnum()` / `IsEnumName(type)` | is a defined enum value / the name of one | `EnumValidator` / `StringEnumValidator` |
| `PrecisionScale(p, s, ignoreTrailingZeros)` | fits a SQL `decimal(p, s)` | `ScalePrecisionValidator` |
| `Must(predicate)` / `MustAsync(predicate)` | satisfies your predicate | `PredicateValidator` / `AsyncPredicateValidator` |
| `Custom(...)` / `CustomAsync(...)` | passes your logic, which adds failures itself | — |

Most validators (lengths, formats, comparisons, ranges, enums) treat `null` as valid: add `NotNull()` or `NotEmpty()` to require a value.

## 💬 Messages and options

```csharp
RuleFor(x => x.Surname)
    .NotEmpty().WithMessage("Please tell us your {PropertyName}.")
    .MaximumLength(50).WithMessage("{PropertyName} is {TotalLength} characters, the limit is {MaxLength}.")
    .WithName("Last name")                   // display name used in messages
    .WithErrorCode("Customer.SurnameTooLong")
    .WithSeverity(Severity.Warning)
    .WithState(customer => customer.Id);     // carried by ValidationFailure.CustomState
```

Each option applies to the validator just before it. Messages can use `{PropertyName}`, `{PropertyValue}`, `{PropertyPath}` and the placeholders of each validator (`{ComparisonValue}`, `{MinLength}`, `{From}`…), with optional formats (`{ComparisonValue:N2}`). Use `OverridePropertyName` to change the failure's property path.

## 🔀 Conditions

```csharp
// One rule
RuleFor(x => x.CompanyName).NotEmpty().When(x => x.IsBusiness);

// A block of rules, with an alternative
When(x => x.IsBusiness, () =>
{
    RuleFor(x => x.CompanyName).NotEmpty();
    RuleFor(x => x.VatNumber).NotEmpty();
}).Otherwise(() =>
{
    RuleFor(x => x.DateOfBirth).NotEmpty();
});
```

The property is only read when a validator actually runs, so `When(x => x.Address != null, () => RuleFor(x => x.Address!.Line1)…)` is safe.

## 🧩 Nested objects and collections

```csharp
RuleFor(x => x.Address).SetValidator(new AddressValidator());       // Address.Line1
RuleFor(x => x.Address).ChildRules(address =>                       // inline, no extra class
    address.RuleFor(x => x.Postcode).NotEmpty());

RuleForEach(x => x.Orders).SetValidator(new OrderValidator());      // Orders[0].Amount
RuleForEach(x => x.Tags).NotEmpty().Where(tag => tag != null);
RuleFor(x => x.Lines).NotEmpty().ForEach(line => line.MaximumLength(80));

RuleFor(x => x.Pet).SetInheritanceValidator(v => v
    .Add(new DogValidator())
    .Add(new CatValidator()));

Include(new PersonNameValidator());                                 // reuse rules of another validator
```

On a nullable property (`Address?`), `SetValidator` and `ChildRules` work with the non-nullable type (`IValidator<Address>`), and `null` values are skipped. `RuleForEach`, `ForEach` and `TransformForEach` take nullable collections (`List<Order>?`) the same way: a `null` collection has no elements to validate.

## 🔗 Cascade, dependent rules and rule sets

```csharp
RuleLevelCascadeMode = CascadeMode.Stop;                 // stop a rule at its first failure
ClassLevelCascadeMode = CascadeMode.Stop;                // stop the validator at the first failing rule

RuleFor(x => x.Surname).NotEmpty().DependentRules(() =>  // only when Surname is valid
{
    RuleFor(x => x.Forename).NotEmpty();
});

RuleSet("Checkout", () =>
{
    RuleFor(x => x.Orders).NotEmpty();
});
```

```csharp
validator.Validate(customer, options => options.IncludeRuleSets("Checkout").IncludeRulesNotInRuleSet());
validator.Validate(customer, options => options.IncludeProperties(x => x.Email));
validator.Validate(customer, options => options.IncludeProperties("Orders[].Amount"));
```

## ⏳ Async rules

```csharp
RuleFor(x => x.Email).MustAsync(async (email, cancellationToken) => !await users.ExistsAsync(email, cancellationToken))
    .WithMessage("This email is already registered.");

WhenAsync(async (customer, cancellationToken) => await flags.IsEnabledAsync("strict", cancellationToken), () =>
{
    RuleFor(x => x.Phone).NotEmpty();
});
```

Validators with async rules must run with `ValidateAsync`; `Validate` throws an `AsyncValidatorInvokedSynchronouslyException`.

## 🧪 Testing

`Arcanic.FluentValidation.Testing` adds assertions that work with xUnit, NUnit, MSTest or anything else:

```csharp
using Arcanic.FluentValidation.Testing;

var result = new CustomerValidator().TestValidate(new Customer { Email = "nope" });

result.ShouldHaveValidationErrorFor(x => x.Email)
    .WithErrorCode("EmailValidator")
    .Only();

result.ShouldNotHaveValidationErrorFor(x => x.Orders[0].Amount);
```

## 🌍 Localization and global options

```csharp
var languageManager = new LanguageManager();
languageManager.AddTranslation("fr", "NotEmptyValidator", "'{PropertyName}' ne doit pas être vide.");
ValidatorOptions.Global.LanguageManager = languageManager;

ValidatorOptions.Global.DisplayNameResolver = (type, member, expression) => member?.GetCustomAttribute<DisplayAttribute>()?.Name;
```

Default messages are in English. Messages are looked up for the current UI culture, then its parent cultures, then English. Set global options once at startup.

## 🔁 Migrating from FluentValidation

The API mirrors FluentValidation 12. In most code you only need to change the `using` directives and the registration call:

| FluentValidation | Arcanic.FluentValidation |
|------------------|--------------------------|
| `using FluentValidation;` | `using Arcanic.FluentValidation;` |
| `using FluentValidation.Results;` | `using Arcanic.FluentValidation.Results;` |
| `using FluentValidation.TestHelper;` | `using Arcanic.FluentValidation.Testing;` |
| `services.AddValidatorsFromAssemblyContaining<T>()` | `services.AddArcanicFluentValidation().AddValidatorsFromAssemblyContaining<T>()` |

Default messages, error codes, severities, property paths and rule behavior are the same. The `ParityTests` project runs the same validators through both libraries and compares the failures. Differences:

- APIs are annotated for nullable reference types.
- `DefaultValidatorOptions.Configurable` returns `IValidationRule<T>`, and rule components expose property values as `object?`.
- `CreateDescriptor()` is on `AbstractValidator<T>`, not on `IValidator`.
- `ValidationResult.RuleSetsExecuted` is never `null` (it is empty when `PreValidate` stops validation, or for a result you create yourself).
- Default messages are in English only for now; translations can be added with `LanguageManager.AddTranslation`.
- `Transform` and `TransformForEach`, removed in FluentValidation 12, are still available.

## 🧩 Packages

| Package | What it's for |
|---------|---------------|
| `Arcanic.FluentValidation` | ✍️ Validators, built-in rules and DI registration |
| `Arcanic.FluentValidation.Abstractions` | 🪶 `IValidator<T>`, `ValidationResult`, `ValidationFailure`, `ValidationException`. Reference it from layers that consume validators without defining rules |
| `Arcanic.FluentValidation.Testing` | 🧪 Test assertions for validators |

## 📂 Sample

[samples/Arcanic.FluentValidation.Sample](https://github.com/arcanic-kit/FluentValidation/tree/main/samples/Arcanic.FluentValidation.Sample) is a console app with DI, nested validators, collections and rule sets:

```bash
dotnet run --project samples/Arcanic.FluentValidation.Sample
```

## 💬 Support

- 🐛 [Report an issue](https://github.com/arcanic-kit/FluentValidation/issues)
- 📝 [Release notes](https://github.com/arcanic-kit/FluentValidation/releases)

## 🙏 Acknowledgments

Arcanic.FluentValidation is an independent implementation of the API of [FluentValidation](https://github.com/FluentValidation/FluentValidation) by Jeremy Skinner and contributors (Apache-2.0). It isn't affiliated with or endorsed by the FluentValidation project.

## 📄 License

MIT — see [LICENSE](https://github.com/arcanic-kit/FluentValidation/blob/main/LICENSE).
