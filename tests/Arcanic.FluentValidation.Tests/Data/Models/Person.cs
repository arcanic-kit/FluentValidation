namespace Arcanic.FluentValidation.Tests.Data.Models;

public class Person
{
    public int Id { get; set; }

    public string? Surname { get; set; }

    public string? Forename { get; set; }

    public string? Email { get; set; }

    public string? CreditCard { get; set; }

    public string? Password { get; set; }

    public string? PasswordConfirmation { get; set; }

    public int Age { get; set; }

    public int? NullableAge { get; set; }

    public int MinimumAge { get; set; }

    public int? NullableMinimumAge { get; set; }

    public decimal Discount { get; set; }

    public decimal? NullableDiscount { get; set; }

    public DateTime DateOfBirth { get; set; }

    public Gender Gender { get; set; }

    public Gender? NullableGender { get; set; }

    public Permissions Permissions { get; set; }

    public string? GenderName { get; set; }

    public Address? Address { get; set; }

    public List<Order> Orders { get; set; } = [];

    public List<string?> Nicknames { get; set; } = [];

    public List<string>? Tags { get; set; }

    public Pet? Pet { get; set; }
}

public class Address
{
    public string? Line1 { get; set; }

    public string? Line2 { get; set; }

    public string? Postcode { get; set; }

    public Country? Country { get; set; }
}

public class Country
{
    public string? Name { get; set; }
}

public class Order
{
    public string? ProductName { get; set; }

    public decimal Amount { get; set; }
}

public enum Gender
{
    Unknown = 0,
    Female = 1,
    Male = 2,
}

[Flags]
public enum Permissions
{
    None = 0,
    Read = 1,
    Write = 2,
    Execute = 4,
}

public abstract class Pet
{
    public string? Name { get; set; }
}

public class Dog : Pet
{
    public string? Breed { get; set; }
}

public class Cat : Pet
{
    public int Lives { get; set; }
}
