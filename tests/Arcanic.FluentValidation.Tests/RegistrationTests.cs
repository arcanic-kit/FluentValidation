using Arcanic.FluentValidation.Tests.Data.Models;
using Arcanic.FluentValidation.Tests.Data.Validators;
using Microsoft.Extensions.DependencyInjection;

namespace Arcanic.FluentValidation.Tests;

public class RegistrationTests
{
    [Fact]
    public void AddValidatorsFromAssembly_RegistersPublicValidatorsAsInterfaceAndClass()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddArcanicFluentValidation().AddValidatorsFromAssemblyContaining<AddressValidator>();
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        // Assert
        Assert.IsType<AddressValidator>(scope.ServiceProvider.GetRequiredService<IValidator<Address>>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<AddressValidator>());
        Assert.DoesNotContain(scope.ServiceProvider.GetServices<IValidator<Person>>(), v => v is InternalPersonValidator);
    }

    [Fact]
    public void AddValidatorsFromAssembly_WithIncludeInternalTypes_RegistersInternalValidators()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddArcanicFluentValidation(config => config.IncludeInternalTypes = true)
            .AddValidatorsFromAssembly(typeof(AddressValidator).Assembly);
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        // Assert
        Assert.Contains(scope.ServiceProvider.GetServices<IValidator<Person>>(), v => v is InternalPersonValidator);
    }

    [Fact]
    public void AddValidatorsFromAssembly_UsesConfiguredLifetime()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddArcanicFluentValidation(config => config.ValidatorLifetime = ServiceLifetime.Singleton)
            .AddValidatorsFromAssemblyContaining<AddressValidator>();

        // Assert
        Assert.All(
            services.Where(d => d.ServiceType == typeof(IValidator<Address>) || d.ServiceType == typeof(AddressValidator)),
            descriptor => Assert.Equal(ServiceLifetime.Singleton, descriptor.Lifetime));
    }

    [Fact]
    public void AddValidatorsFromAssembly_WithFilter_SkipsExcludedValidators()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddArcanicFluentValidation()
            .AddValidatorsFromAssemblyContaining<AddressValidator>(result => result.ValidatorType != typeof(AddressValidator));

        // Assert
        Assert.DoesNotContain(services, d => d.ServiceType == typeof(IValidator<Address>));
        Assert.Contains(services, d => d.ServiceType == typeof(IValidator<Order>));
    }

    [Fact]
    public void AddValidatorsFromAssembly_CalledTwice_RegistersOnce()
    {
        // Arrange
        var services = new ServiceCollection();
        var builder = services.AddArcanicFluentValidation();

        // Act
        builder.AddValidatorsFromAssemblyContaining<AddressValidator>();
        builder.AddValidatorsFromAssemblyContaining<AddressValidator>();
        builder.AddValidator<Address, AddressValidator>();

        // Assert
        Assert.Single(services, d => d.ServiceType == typeof(IValidator<Address>));
        Assert.Single(services, d => d.ServiceType == typeof(AddressValidator));
    }

    [Fact]
    public void AddValidator_RegistersSingleValidator()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddArcanicFluentValidation().AddValidator<Order, OrderValidator>();
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        // Assert
        var validator = scope.ServiceProvider.GetRequiredService<IValidator<Order>>();
        Assert.False(validator.Validate(new Order()).IsValid);
    }

    [Fact]
    public void AddArcanicFluentValidation_WithInvalidLifetime_Throws()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => services.AddArcanicFluentValidation(config => config.ValidatorLifetime = (ServiceLifetime)42));
    }

    [Fact]
    public void AddValidatorsFromAssembly_SkipsAbstractAndGenericValidators()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddArcanicFluentValidation().AddValidatorsFromAssembly(typeof(InlineValidator<>).Assembly);

        // Assert
        Assert.DoesNotContain(services, d => d.ImplementationType is { IsGenericTypeDefinition: true } || d.ImplementationType is { IsAbstract: true });
    }
}
