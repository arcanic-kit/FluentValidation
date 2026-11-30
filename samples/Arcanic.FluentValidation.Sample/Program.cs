using Arcanic.FluentValidation;
using Arcanic.FluentValidation.Results;
using Arcanic.FluentValidation.Sample;
using Microsoft.Extensions.DependencyInjection;

// 1. Register every validator of this assembly.
var services = new ServiceCollection();
services.AddArcanicFluentValidation(config => config.ValidatorLifetime = ServiceLifetime.Singleton)
    .AddValidatorsFromAssemblyContaining<CustomerValidator>();

using var provider = services.BuildServiceProvider();
var validator = provider.GetRequiredService<IValidator<Customer>>();

var customer = new Customer
{
    Name = "",
    Email = "ada.example.com",
    Age = 12,
    Address = new Address { Line1 = "1 Main St", Postcode = "ABC" },
    Orders = [new Order { ProductName = "Book", Amount = 12 }, new Order { Amount = 0 }],
};

// 2. Validate and read the failures.
Print("Default rules", validator.Validate(customer));

// 3. Run a rule set in addition to the default rules.
Print("Checkout rule set", validator.Validate(new Customer { Name = "Ada", Email = "ada@example.com", Age = 36, Address = new Address { Line1 = "1 Main St", Postcode = "12345" } },
    options => options.IncludeRuleSets("Checkout").IncludeRulesNotInRuleSet()));

// 4. Validate a single property.
Print("Email only", validator.Validate(customer, options => options.IncludeProperties(x => x.Email)));

// 5. Throw instead of returning a result.
try
{
    validator.ValidateAndThrow(customer);
}
catch (ValidationException exception)
{
    Console.WriteLine("ValidateAndThrow");
    Console.WriteLine(exception.Message);
}

static void Print(string title, ValidationResult result)
{
    Console.WriteLine($"{title}: {(result.IsValid ? "valid" : "invalid")}");

    foreach (var failure in result.Errors)
    {
        Console.WriteLine($"  {failure.PropertyName,-20} {failure.ErrorCode,-28} {failure.ErrorMessage}");
    }

    Console.WriteLine();
}
