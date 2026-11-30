using System.Text.RegularExpressions;
using Arcanic.FluentValidation.Results;
using Arcanic.FluentValidation.Tests.Data.Models;

namespace Arcanic.FluentValidation.Tests;

public class BuiltInValidatorTests
{
    [Fact]
    public void NotNull_WithNull_FailsWithDefaultMessageAndCode()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotNull();

        // Act
        var failure = Assert.Single(validator.Validate(new Person()).Errors);

        // Assert
        Assert.Equal("Surname", failure.PropertyName);
        Assert.Equal("'Surname' must not be empty.", failure.ErrorMessage);
        Assert.Equal("NotNullValidator", failure.ErrorCode);
        Assert.Equal(Severity.Error, failure.Severity);
        Assert.Null(failure.AttemptedValue);
    }

    [Fact]
    public void Null_WithValue_Fails()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).Null();

        // Act
        var result = validator.Validate(new Person { Surname = "Smith" });

        // Assert
        var failure = Assert.Single(result.Errors);
        Assert.Equal("'Surname' must be empty.", failure.ErrorMessage);
        Assert.Equal("Smith", failure.AttemptedValue);
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData("x", true)]
    public void NotEmpty_WithStrings_ChecksForContent(string? value, bool expectedValid)
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotEmpty();

        // Act
        var result = validator.Validate(new Person { Surname = value });

        // Assert
        Assert.Equal(expectedValid, result.IsValid);
    }

    [Fact]
    public void NotEmpty_WithEmptyCollectionAndDefaultValues_Fails()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Orders).NotEmpty();
        validator.RuleFor(x => x.Age).NotEmpty();
        validator.RuleFor(x => x.DateOfBirth).NotEmpty();

        // Act
        var result = validator.Validate(new Person());

        // Assert
        Assert.Equal(["Orders", "Age", "DateOfBirth"], result.Errors.Select(e => e.PropertyName));
        Assert.Equal("'Date Of Birth' must not be empty.", result.Errors[2].ErrorMessage);
    }

    [Fact]
    public void Empty_WithEmptyValues_Succeeds()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).Empty();
        validator.RuleFor(x => x.Orders).Empty();
        validator.RuleFor(x => x.Age).Empty();

        // Act
        var result = validator.Validate(new Person { Surname = " " });

        // Assert
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("ab", false)]
    [InlineData("abc", true)]
    [InlineData("abcde", true)]
    [InlineData("abcdef", false)]
    [InlineData(null, true)]
    public void Length_WithRange_ChecksBounds(string? value, bool expectedValid)
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).Length(3, 5);

        // Act
        var result = validator.Validate(new Person { Surname = value });

        // Assert
        Assert.Equal(expectedValid, result.IsValid);
    }

    [Fact]
    public void Length_WhenTooLong_ReportsLengths()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).Length(3, 5);

        // Act
        var failure = Assert.Single(validator.Validate(new Person { Surname = "abcdef" }).Errors);

        // Assert
        Assert.Equal("'Surname' must be between 3 and 5 characters. You entered 6 characters.", failure.ErrorMessage);
        Assert.Equal("LengthValidator", failure.ErrorCode);
        Assert.Equal(3, failure.FormattedMessagePlaceholderValues!["MinLength"]);
        Assert.Equal(5, failure.FormattedMessagePlaceholderValues["MaxLength"]);
        Assert.Equal(6, failure.FormattedMessagePlaceholderValues["TotalLength"]);
    }

    [Fact]
    public void LengthVariants_UseTheirOwnMessages()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).MinimumLength(5);
        validator.RuleFor(x => x.Forename).MaximumLength(2);
        validator.RuleFor(x => x.Email).Length(4);

        // Act
        var result = validator.Validate(new Person { Surname = "abc", Forename = "abc", Email = "abc" });

        // Assert
        Assert.Equal(
        [
            "The length of 'Surname' must be at least 5 characters. You entered 3 characters.",
            "The length of 'Forename' must be 2 characters or fewer. You entered 3 characters.",
            "'Email' must be 4 characters in length. You entered 3 characters.",
        ],
            result.Errors.Select(e => e.ErrorMessage));
        Assert.Equal(["MinimumLengthValidator", "MaximumLengthValidator", "ExactLengthValidator"], result.Errors.Select(e => e.ErrorCode));
    }

    [Fact]
    public void Length_WithFunctions_UsesValuesFromInstance()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).Length(x => x.MinimumAge, x => x.Age);

        // Act
        var result = validator.Validate(new Person { Surname = "abcd", MinimumAge = 1, Age = 3 });

        // Assert
        Assert.Contains("between 1 and 3", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public void Length_WithMaxLowerThanMin_Throws()
    {
        // Arrange
        var validator = new InlineValidator<Person>();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => validator.RuleFor(x => x.Surname).Length(5, 1));
    }

    [Fact]
    public void Matches_WithNonMatchingValue_FailsAndReportsPattern()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).Matches("^[a-z]+$");

        // Act
        var failure = Assert.Single(validator.Validate(new Person { Surname = "Abc" }).Errors);

        // Assert
        Assert.Equal("'Surname' is not in the correct format.", failure.ErrorMessage);
        Assert.Equal("^[a-z]+$", failure.FormattedMessagePlaceholderValues!["RegularExpression"]);
    }

    [Fact]
    public void Matches_WithOptionsAndRegexInstance_Match()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).Matches("^[a-z]+$", RegexOptions.IgnoreCase);
        validator.RuleFor(x => x.Forename).Matches(new Regex("^b"));

        // Act
        var result = validator.Validate(new Person { Surname = "Abc", Forename = "bob" });

        // Assert
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("john@example.com", true)]
    [InlineData("john@localhost", true)]
    [InlineData("john", false)]
    [InlineData("@example.com", false)]
    [InlineData("john@", false)]
    [InlineData("a@b@c", false)]
    [InlineData(null, true)]
    public void EmailAddress_ChecksForSingleInnerAt(string? value, bool expectedValid)
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Email).EmailAddress();

        // Act
        var result = validator.Validate(new Person { Email = value });

        // Assert
        Assert.Equal(expectedValid, result.IsValid);
        if (!expectedValid)
        {
            Assert.Equal("'Email' is not a valid email address.", result.Errors[0].ErrorMessage);
        }
    }

    [Theory]
    [InlineData("4012888888881881", true)]
    [InlineData("4012-8888-8888-1881", true)]
    [InlineData("4012 8888 8888 1882", false)]
    [InlineData("4012x888888881881", false)]
    public void CreditCard_ChecksLuhnChecksum(string value, bool expectedValid)
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.CreditCard).CreditCard();

        // Act
        var result = validator.Validate(new Person { CreditCard = value });

        // Assert
        Assert.Equal(expectedValid, result.IsValid);
    }

    [Fact]
    public void GreaterThan_WithSmallerValue_ReportsComparisonValue()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Age).GreaterThan(18);

        // Act
        var failure = Assert.Single(validator.Validate(new Person { Age = 18 }).Errors);

        // Assert
        Assert.Equal("'Age' must be greater than '18'.", failure.ErrorMessage);
        Assert.Equal("GreaterThanValidator", failure.ErrorCode);
    }

    [Theory]
    [InlineData(17, true, false, true, false)]
    [InlineData(18, false, true, true, true)]
    [InlineData(19, false, true, false, true)]
    public void Comparisons_WithValue_CompareCorrectly(int age, bool lessThan, bool greaterOrEqual, bool lessOrEqual, bool greaterThanOrEqual)
    {
        // Arrange
        var person = new Person { Age = age };

        // Act & Assert
        Assert.Equal(lessThan, Validate(v => v.RuleFor(x => x.Age).LessThan(18), person));
        Assert.Equal(greaterOrEqual, Validate(v => v.RuleFor(x => x.Age).GreaterThanOrEqualTo(18), person));
        Assert.Equal(lessOrEqual, Validate(v => v.RuleFor(x => x.Age).LessThanOrEqualTo(18), person));
        Assert.Equal(greaterThanOrEqual, Validate(v => v.RuleFor(x => x.Age).GreaterThanOrEqualTo(18), person));
    }

    [Fact]
    public void GreaterThan_WithOtherProperty_ReportsItsValueAndName()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Age).GreaterThan(x => x.MinimumAge);

        // Act
        var failure = Assert.Single(validator.Validate(new Person { Age = 10, MinimumAge = 18 }).Errors);

        // Assert
        Assert.Equal("'Age' must be greater than '18'.", failure.ErrorMessage);
        Assert.Equal("Minimum Age", failure.FormattedMessagePlaceholderValues!["ComparisonProperty"]);
    }

    [Fact]
    public void Comparisons_WithNullableValues_SkipNull()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.NullableAge).GreaterThan(18);
        validator.RuleFor(x => x.Age).LessThan(x => x.NullableMinimumAge);
        validator.RuleFor(x => x.NullableAge).LessThan(x => x.MinimumAge);
        validator.RuleFor(x => x.NullableAge).LessThan(x => x.NullableMinimumAge);

        // Act
        var result = validator.Validate(new Person { Age = 100, NullableAge = null, NullableMinimumAge = null, MinimumAge = 1 });

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void GreaterThan_WithNullableProperty_ValidatesValue()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.NullableAge).GreaterThan(18);

        // Act
        var failure = Assert.Single(validator.Validate(new Person { NullableAge = 10 }).Errors);

        // Assert
        Assert.Equal("'Nullable Age' must be greater than '18'.", failure.ErrorMessage);
        Assert.Equal("GreaterThanValidator", failure.ErrorCode);
    }

    [Theory]
    [InlineData(1, true, false)]
    [InlineData(5, true, true)]
    [InlineData(10, true, false)]
    [InlineData(11, false, false)]
    public void Between_ChecksBounds(int age, bool inclusive, bool exclusive)
    {
        // Arrange
        var person = new Person { Age = age };

        // Act & Assert
        Assert.Equal(inclusive, Validate(v => v.RuleFor(x => x.Age).InclusiveBetween(1, 10), person));
        Assert.Equal(exclusive, Validate(v => v.RuleFor(x => x.Age).ExclusiveBetween(1, 10), person));
    }

    [Fact]
    public void InclusiveBetween_WhenOutside_ReportsBoundsAndValue()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Age).InclusiveBetween(1, 10);
        validator.RuleFor(x => x.NullableAge).ExclusiveBetween(1, 10);

        // Act
        var result = validator.Validate(new Person { Age = 11, NullableAge = 10 });

        // Assert
        Assert.Equal("'Age' must be between 1 and 10. You entered 11.", result.Errors[0].ErrorMessage);
        Assert.Equal("'Nullable Age' must be between 1 and 10 (exclusive). You entered 10.", result.Errors[1].ErrorMessage);
    }

    [Fact]
    public void Between_WithInvertedBounds_Throws()
    {
        // Arrange
        var validator = new InlineValidator<Person>();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => validator.RuleFor(x => x.Age).InclusiveBetween(10, 1));
    }

    [Fact]
    public void Equal_WithOtherProperty_ComparesValues()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.PasswordConfirmation).Equal(x => x.Password);

        // Act
        var failure = Assert.Single(validator.Validate(new Person { Password = "a", PasswordConfirmation = "b" }).Errors);

        // Assert
        Assert.Equal("'Password Confirmation' must be equal to 'a'.", failure.ErrorMessage);
        Assert.Equal("Password", failure.FormattedMessagePlaceholderValues!["ComparisonProperty"]);
    }

    [Fact]
    public void EqualAndNotEqual_WithComparer_UseIt()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).Equal("SMITH", StringComparer.OrdinalIgnoreCase);
        validator.RuleFor(x => x.Forename).NotEqual("JOHN", StringComparer.OrdinalIgnoreCase);

        // Act
        var result = validator.Validate(new Person { Surname = "smith", Forename = "john" });

        // Assert
        var failure = Assert.Single(result.Errors);
        Assert.Equal("'Forename' must not be equal to 'JOHN'.", failure.ErrorMessage);
    }

    [Fact]
    public void IsInEnum_WithUndefinedValue_Fails()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Gender).IsInEnum();
        validator.RuleFor(x => x.NullableGender).IsInEnum();

        // Act
        var result = validator.Validate(new Person { Gender = (Gender)42, NullableGender = null });

        // Assert
        var failure = Assert.Single(result.Errors);
        Assert.Equal("'Gender' has a range of values which does not include '42'.", failure.ErrorMessage);
        Assert.Equal("EnumValidator", failure.ErrorCode);
    }

    [Theory]
    [InlineData(Permissions.Read | Permissions.Write, true)]
    [InlineData(Permissions.None, true)]
    [InlineData((Permissions)8, false)]
    public void IsInEnum_WithFlags_AcceptsCombinations(Permissions value, bool expectedValid)
    {
        // Act
        var valid = Validate(v => v.RuleFor(x => x.Permissions).IsInEnum(), new Person { Permissions = value });

        // Assert
        Assert.Equal(expectedValid, valid);
    }

    [Theory]
    [InlineData("Female", true, true)]
    [InlineData("female", true, false)]
    [InlineData("female", false, true)]
    [InlineData(null, true, true)]
    public void IsEnumName_ChecksNames(string? value, bool caseSensitive, bool expectedValid)
    {
        // Act
        var valid = Validate(v => v.RuleFor(x => x.GenderName).IsEnumName(typeof(Gender), caseSensitive), new Person { GenderName = value });

        // Assert
        Assert.Equal(expectedValid, valid);
    }

    [Theory]
    [InlineData("123.45", true)]
    [InlineData("1234.5", false)]
    [InlineData("12.345", false)]
    [InlineData("-123.45", true)]
    [InlineData("0.01", true)]
    public void PrecisionScale_ChecksDigits(string value, bool expectedValid)
    {
        // Act
        var valid = Validate(v => v.RuleFor(x => x.Discount).PrecisionScale(5, 2, false), new Person { Discount = decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture) });

        // Assert
        Assert.Equal(expectedValid, valid);
    }

    [Fact]
    public void PrecisionScale_WithTrailingZeros_DependsOnOption()
    {
        // Arrange
        var person = new Person { Discount = 1.500m, NullableDiscount = 1.500m };

        // Act & Assert
        Assert.False(Validate(v => v.RuleFor(x => x.Discount).PrecisionScale(4, 2, false), person));
        Assert.True(Validate(v => v.RuleFor(x => x.NullableDiscount).PrecisionScale(4, 2, true), person));
    }

    [Fact]
    public void PrecisionScale_WhenTooManyIntegerDigits_ReportsPaddedValues()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Discount).PrecisionScale(3, 2, false);

        // Act
        var failure = Assert.Single(validator.Validate(new Person { Discount = 123m }).Errors);

        // Assert
        Assert.Equal("'Discount' must not be more than 3 digits in total, with allowance for 2 decimals. 5 digits and 2 decimals were found.", failure.ErrorMessage);
    }

    [Fact]
    public void Must_WithFalsePredicate_FailsWithDefaultMessage()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).Must(name => name == "Smith");
        validator.RuleFor(x => x.Forename).Must((person, name) => name == person.Surname);
        validator.RuleFor(x => x.Email).Must((_, _, context) => context.RootContextData.ContainsKey("allow"));

        // Act
        var result = validator.Validate(new Person { Surname = "Jones", Forename = "Jones" });

        // Assert
        Assert.Equal(["Surname", "Email"], result.Errors.Select(e => e.PropertyName));
        Assert.Equal("The specified condition was not met for 'Surname'.", result.Errors[0].ErrorMessage);
        Assert.Equal("PredicateValidator", result.Errors[0].ErrorCode);
    }

    private static bool Validate(Action<InlineValidator<Person>> configure, Person person)
    {
        var validator = new InlineValidator<Person>();
        configure(validator);

        return validator.Validate(person).IsValid;
    }

    [Fact]
    public void ValidationFailure_HasPlaceholderValuesAndPropertyPath()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotEmpty();

        // Act
        ValidationFailure failure = Assert.Single(validator.Validate(new Person { Surname = "" }).Errors);

        // Assert
        Assert.Equal("Surname", failure.FormattedMessagePlaceholderValues!["PropertyName"]);
        Assert.Equal("", failure.FormattedMessagePlaceholderValues["PropertyValue"]);
        Assert.Equal("Surname", failure.FormattedMessagePlaceholderValues["PropertyPath"]);
    }
}
