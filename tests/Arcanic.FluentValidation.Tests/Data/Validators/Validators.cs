using Arcanic.FluentValidation.Tests.Data.Models;

namespace Arcanic.FluentValidation.Tests.Data.Validators;

public class AddressValidator : AbstractValidator<Address>
{
    public AddressValidator()
    {
        RuleFor(x => x.Line1).NotEmpty();
        RuleFor(x => x.Postcode).NotEmpty().Length(5);
    }
}

public class OrderValidator : AbstractValidator<Order>
{
    public OrderValidator()
    {
        RuleFor(x => x.ProductName).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0);
    }
}

public class DogValidator : AbstractValidator<Dog>
{
    public DogValidator()
    {
        RuleFor(x => x.Breed).NotEmpty();
    }
}

public class CatValidator : AbstractValidator<Cat>
{
    public CatValidator()
    {
        RuleFor(x => x.Lives).InclusiveBetween(1, 9);
    }
}

public class PersonNameValidator : AbstractValidator<Person>
{
    public PersonNameValidator()
    {
        RuleFor(x => x.Surname).NotEmpty();
        RuleFor(x => x.Forename).NotEmpty();
    }
}

internal class InternalPersonValidator : AbstractValidator<Person>
{
    public InternalPersonValidator()
    {
        RuleFor(x => x.Email).EmailAddress();
    }
}
