using BenchmarkDotNet.Attributes;
using global::FluentValidation;
using Ours = Arcanic.FluentValidation;
using Theirs = global::FluentValidation;

namespace Arcanic.FluentValidation.Benchmarks;

/// <summary>
/// Compares Arcanic.FluentValidation with the original FluentValidation on the same validators.
/// Run with: dotnet run -c Release --project benchmarks/Arcanic.FluentValidation.Benchmarks -- --filter *
/// </summary>
[MemoryDiagnoser]
[CategoriesColumn]
[GroupBenchmarksBy(BenchmarkDotNet.Configs.BenchmarkLogicalGroupRule.ByCategory)]
public class ValidationBenchmarks
{
    private readonly OursCustomerValidator _ours = new();
    private readonly TheirsCustomerValidator _theirs = new();
    private Customer _valid = null!;
    private Customer _invalid = null!;

    [GlobalSetup]
    public void Setup()
    {
        _valid = new Customer
        {
            Name = "Ada Lovelace",
            Email = "ada@example.com",
            Age = 36,
            Address = new Address { Line1 = "1 Main St", Postcode = "12345" },
            Orders = Enumerable.Range(1, 10).Select(i => new Order { ProductName = $"Product {i}", Amount = i }).ToList(),
        };

        _invalid = new Customer
        {
            Name = "",
            Email = "not-an-email",
            Age = 200,
            Address = new Address(),
            Orders = Enumerable.Range(0, 10).Select(_ => new Order()).ToList(),
        };
    }

    [Benchmark(Baseline = true, Description = "FluentValidation")]
    [BenchmarkCategory("Valid")]
    public Theirs.Results.ValidationResult Theirs_Valid() => _theirs.Validate(_valid);

    [Benchmark(Description = "Arcanic")]
    [BenchmarkCategory("Valid")]
    public Ours.Results.ValidationResult Ours_Valid() => _ours.Validate(_valid);

    [Benchmark(Baseline = true, Description = "FluentValidation")]
    [BenchmarkCategory("Invalid")]
    public Theirs.Results.ValidationResult Theirs_Invalid() => _theirs.Validate(_invalid);

    [Benchmark(Description = "Arcanic")]
    [BenchmarkCategory("Invalid")]
    public Ours.Results.ValidationResult Ours_Invalid() => _ours.Validate(_invalid);

    [Benchmark(Baseline = true, Description = "FluentValidation")]
    [BenchmarkCategory("Construction")]
    public object Theirs_Construction() => new TheirsCustomerValidator();

    [Benchmark(Description = "Arcanic")]
    [BenchmarkCategory("Construction")]
    public object Ours_Construction() => new OursCustomerValidator();

    public sealed class Customer
    {
        public string? Name { get; set; }

        public string? Email { get; set; }

        public int Age { get; set; }

        public Address? Address { get; set; }

        public List<Order> Orders { get; set; } = [];
    }

    public sealed class Address
    {
        public string? Line1 { get; set; }

        public string? Postcode { get; set; }
    }

    public sealed class Order
    {
        public string? ProductName { get; set; }

        public decimal Amount { get; set; }
    }

    private sealed class OursCustomerValidator : Ours.AbstractValidator<Customer>
    {
        public OursCustomerValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Age).InclusiveBetween(0, 150);
            RuleFor(x => x.Address).NotNull().ChildRules(address =>
            {
                address.RuleFor(x => x.Line1).NotEmpty();
                address.RuleFor(x => x.Postcode).NotEmpty().Length(5);
            });
            RuleForEach(x => x.Orders).ChildRules(order =>
            {
                order.RuleFor(x => x.ProductName).NotEmpty();
                order.RuleFor(x => x.Amount).GreaterThan(0);
            });
        }
    }

    private sealed class TheirsCustomerValidator : Theirs.AbstractValidator<Customer>
    {
        public TheirsCustomerValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Age).InclusiveBetween(0, 150);
            RuleFor(x => x.Address).NotNull().ChildRules(address =>
            {
                address!.RuleFor(x => x!.Line1).NotEmpty();
                address.RuleFor(x => x!.Postcode).NotEmpty().Length(5);
            });
            RuleForEach(x => x.Orders).ChildRules(order =>
            {
                order.RuleFor(x => x.ProductName).NotEmpty();
                order.RuleFor(x => x.Amount).GreaterThan(0);
            });
        }
    }
}
