using Arcanic.FluentValidation.Results;
using Arcanic.FluentValidation.Tests.Data.Models;
using Arcanic.FluentValidation.Validators;

namespace Arcanic.FluentValidation.Tests;

public class ValidatorBehaviorTests
{
    [Fact]
    public void DependentRules_RunOnlyWhenParentRuleSucceeds()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotEmpty().DependentRules(() =>
        {
            validator.RuleFor(x => x.Forename).NotEmpty();
        });

        // Act
        var parentFails = validator.Validate(new Person());
        var parentSucceeds = validator.Validate(new Person { Surname = "Smith" });

        // Assert
        Assert.Equal("Surname", Assert.Single(parentFails.Errors).PropertyName);
        Assert.Equal("Forename", Assert.Single(parentSucceeds.Errors).PropertyName);
        Assert.Single(validator);
    }

    [Fact]
    public void DependentRules_InheritConditionOfParentRule()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotNull().DependentRules(() => validator.RuleFor(x => x.Forename).NotNull()).When(x => x.Id > 0);

        // Act
        var result = validator.Validate(new Person { Id = 0, Surname = "Smith" });

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void ValidateAndThrow_WithInvalidInstance_ThrowsWithErrors()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotEmpty();

        // Act & Assert
        var exception = Assert.Throws<ValidationException>(() => validator.ValidateAndThrow(new Person()));
        Assert.Equal("Surname", Assert.Single(exception.Errors).PropertyName);
    }

    [Fact]
    public void ValidateAndThrow_WithValidInstance_DoesNotThrow()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotEmpty();

        // Act
        var exception = Record.Exception(() => validator.ValidateAndThrow(new Person { Surname = "x" }));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void Validate_WithNullInstance_Throws()
    {
        // Arrange
        var validator = new InlineValidator<Person>();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => validator.Validate((Person)null!));
    }

    [Fact]
    public void PreValidate_CanHandleNullAndStop()
    {
        // Arrange
        var validator = new NullTolerantValidator();

        // Act
        var result = validator.Validate((Person)null!);

        // Assert
        Assert.Equal("Please provide a person.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public void Custom_AddsFailuresWithPaths()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).Custom((surname, context) =>
        {
            if (surname != "Smith")
            {
                context.MessageFormatter.AppendPropertyName(context.DisplayName);
                context.AddFailure("'{PropertyName}' must be Smith.");
                context.AddFailure("Forename", "Forename is checked too.");
                context.AddFailure(new ValidationFailure("Other", "Custom failure") { ErrorCode = "X" });
            }
        });

        // Act
        var result = validator.Validate(new Person { Surname = "Jones" });

        // Assert
        Assert.Equal(["Surname", "Forename", "Other"], result.Errors.Select(e => e.PropertyName));
        Assert.Equal("'Surname' must be Smith.", result.Errors[0].ErrorMessage);
    }

    [Fact]
    public void Custom_WithCondition_IsSkipped()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).Custom((_, context) => context.AddFailure("fail")).When(x => x.Id > 0);

        // Act
        var result = validator.Validate(new Person());

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CustomPropertyValidator_UsesItsNameAndMessage()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Age).SetValidator(new EvenValidator<Person>());

        // Act
        var failure = Assert.Single(validator.Validate(new Person { Age = 3 }).Errors);

        // Assert
        Assert.Equal("EvenValidator", failure.ErrorCode);
        Assert.Equal("'Age' must be even, but was 3.", failure.ErrorMessage);
    }

    [Fact]
    public void Validate_ThroughNonGenericInterface_Works()
    {
        // Arrange
        IValidator validator = new InlineValidator<Person> { v => v.RuleFor(x => x.Surname).NotNull() };

        // Act
        var result = validator.Validate(new ValidationContext<object>(new Person()));

        // Assert
        Assert.Single(result.Errors);
        Assert.True(validator.CanValidateInstancesOfType(typeof(Person)));
        Assert.False(validator.CanValidateInstancesOfType(typeof(string)));
    }

    [Fact]
    public void Validate_ThroughNonGenericInterfaceWithWrongType_Throws()
    {
        // Arrange
        IValidator validator = new InlineValidator<Person>();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => validator.Validate(new ValidationContext<object>("text")));
    }

    [Fact]
    public void Validator_CanBeReusedConcurrently()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotEmpty();
        validator.RuleForEach(x => x.Orders).ChildRules(order => order.RuleFor(x => x.Amount).GreaterThan(0));

        // Act
        var results = Enumerable.Range(0, 200).AsParallel().Select(i =>
            validator.Validate(new Person { Surname = i % 2 == 0 ? null : "x", Orders = [new Order { Amount = i % 3 }] })).ToList();

        // Assert
        for (var i = 0; i < results.Count; i++)
        {
            var expected = (i % 2 == 0 ? 1 : 0) + (i % 3 == 0 ? 1 : 0);
            Assert.Equal(expected, results[i].Errors.Count);
        }
    }

    [Fact]
    public void CreateDescriptor_ListsValidatorsByMember()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotNull().Length(1, 10).WithName("Last name");
        validator.RuleFor(x => x.Age).GreaterThan(0);

        // Act
        var descriptor = validator.CreateDescriptor();

        // Assert
        Assert.Equal(["NotNullValidator", "LengthValidator"], descriptor.GetValidatorsForMember("Surname").Select(v => v.Validator.Name));
        Assert.Equal("Last name", descriptor.GetName("Surname"));
        Assert.Equal(2, descriptor.GetMembersWithValidators().Count);
        var length = Assert.IsAssignableFrom<ILengthValidator>(descriptor.GetValidatorsForMember("Surname").Last().Validator);
        Assert.Equal(10, length.Max);
    }

    private sealed class NullTolerantValidator : AbstractValidator<Person>
    {
        public NullTolerantValidator()
        {
            RuleFor(x => x.Surname).NotEmpty();
        }

        protected override bool PreValidate(ValidationContext<Person> context, ValidationResult result)
        {
            if (context.InstanceToValidate is null)
            {
                result.Errors.Add(new ValidationFailure(string.Empty, "Please provide a person."));
                return false;
            }

            return true;
        }
    }

    private sealed class EvenValidator<T> : PropertyValidator<T, int>
    {
        public override string Name => "EvenValidator";

        public override bool IsValid(ValidationContext<T> context, int value) => value % 2 == 0;

        public override string GetDefaultMessageTemplate(string errorCode) => "'{PropertyName}' must be even, but was {PropertyValue}.";
    }
}
