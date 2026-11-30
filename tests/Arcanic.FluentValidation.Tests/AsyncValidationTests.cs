using Arcanic.FluentValidation.Tests.Data.Models;

namespace Arcanic.FluentValidation.Tests;

public class AsyncValidationTests
{
    [Fact]
    public async Task MustAsync_WithFalsePredicate_Fails()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Email).MustAsync(async (email, cancellation) =>
        {
            await Task.Delay(1, cancellation);
            return email != "taken@example.com";
        });

        // Act
        var result = await validator.ValidateAsync(new Person { Email = "taken@example.com" }, TestContext.Current.CancellationToken);

        // Assert
        var failure = Assert.Single(result.Errors);
        Assert.Equal("AsyncPredicateValidator", failure.ErrorCode);
        Assert.Equal("The specified condition was not met for 'Email'.", failure.ErrorMessage);
    }

    [Fact]
    public void Validate_WithAsyncRule_Throws()
    {
        // Arrange
        var validator = new AsyncPersonValidator();

        // Act & Assert
        var exception = Assert.Throws<AsyncValidatorInvokedSynchronouslyException>(() => validator.Validate(new Person()));
        Assert.Equal(typeof(AsyncPersonValidator), exception.ValidatorType);
        Assert.Contains("ValidateAsync", exception.Message);
    }

    [Fact]
    public void Validate_WithAsyncRuleSkippedByCondition_DoesNotThrow()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Email).MustAsync((_, _) => Task.FromResult(false)).When(x => x.Id > 0);

        // Act
        var result = validator.Validate(new Person { Id = 0 });

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task ValidateAsync_WithSyncRules_RunsThem()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotEmpty();

        // Act
        var result = await validator.ValidateAsync(new Person(), TestContext.Current.CancellationToken);

        // Assert
        Assert.Single(result.Errors);
    }

    [Fact]
    public async Task WhenAsync_ControlsRules()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotEmpty().WhenAsync((person, _) => Task.FromResult(person.Id > 0));
        validator.WhenAsync((person, _) => Task.FromResult(person.Age > 0), () => validator.RuleFor(x => x.Forename).NotEmpty())
            .Otherwise(() => validator.RuleFor(x => x.Email).NotEmpty());

        // Act
        var result = await validator.ValidateAsync(new Person { Id = 0, Age = 0 }, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal("Email", Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public void Validate_WithAsyncCondition_Throws()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Surname).NotEmpty().WhenAsync((_, _) => Task.FromResult(true));

        // Act & Assert
        Assert.Throws<AsyncValidatorInvokedSynchronouslyException>(() => validator.Validate(new Person()));
    }

    [Fact]
    public async Task ChildValidator_WithAsyncRules_RunsAsynchronously()
    {
        // Arrange
        var addressValidator = new InlineValidator<Address>();
        addressValidator.RuleFor(x => x.Line1).MustAsync((line, _) => Task.FromResult(!string.IsNullOrEmpty(line)));

        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Address).SetValidator(addressValidator);
        validator.RuleForEach(x => x.Orders).ChildRules(order => order.RuleFor(x => x.Amount).MustAsync((amount, _) => Task.FromResult(amount > 0)));

        // Act
        var result = await validator.ValidateAsync(new Person { Address = new Address(), Orders = [new Order()] }, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(["Address.Line1", "Orders[0].Amount"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task CustomAsync_AddsFailures()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Email).CustomAsync(async (email, context, cancellation) =>
        {
            await Task.Yield();
            context.AddFailure($"'{email}' is blocked.");
        });

        // Act
        var result = await validator.ValidateAsync(new Person { Email = "x" }, TestContext.Current.CancellationToken);

        // Assert
        var failure = Assert.Single(result.Errors);
        Assert.Equal("Email", failure.PropertyName);
        Assert.Equal("'x' is blocked.", failure.ErrorMessage);
    }

    [Fact]
    public async Task ValidateAsync_WithCanceledToken_Throws()
    {
        // Arrange
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.Email).MustAsync(async (_, cancellation) =>
        {
            await Task.Delay(Timeout.Infinite, cancellation);
            return true;
        });

        using var source = new CancellationTokenSource();
        await source.CancelAsync();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => validator.ValidateAsync(new Person(), source.Token));
    }

    [Fact]
    public async Task ValidateAndThrowAsync_WithInvalidInstance_Throws()
    {
        // Arrange
        var validator = new AsyncPersonValidator();

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ValidationException>(() => validator.ValidateAndThrowAsync(new Person(), TestContext.Current.CancellationToken));
        Assert.Single(exception.Errors);
    }

    private sealed class AsyncPersonValidator : AbstractValidator<Person>
    {
        public AsyncPersonValidator()
        {
            RuleFor(x => x.Surname).MustAsync((surname, _) => Task.FromResult(surname is not null));
        }
    }
}
