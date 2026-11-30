namespace Arcanic.FluentValidation.Sample;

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

public sealed class AddressValidator : AbstractValidator<Address>
{
    public AddressValidator()
    {
        RuleFor(x => x.Line1).NotEmpty();
        RuleFor(x => x.Postcode).NotEmpty().Matches("^[0-9]{5}$").WithMessage("'{PropertyName}' must be 5 digits.");
    }
}

public sealed class CustomerValidator : AbstractValidator<Customer>
{
    public CustomerValidator(IValidator<Address> addressValidator)
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Age).InclusiveBetween(18, 120).WithErrorCode("Customer.Age");
        RuleFor(x => x.Address).NotNull().SetValidator(addressValidator);

        RuleForEach(x => x.Orders).ChildRules(order =>
        {
            order.RuleFor(x => x.ProductName).NotEmpty();
            order.RuleFor(x => x.Amount).GreaterThan(0);
        });

        // Only runs when the "Checkout" rule set is requested.
        RuleSet("Checkout", () =>
        {
            RuleFor(x => x.Orders).NotEmpty().WithMessage("A customer needs at least one order to check out.");
        });
    }
}
