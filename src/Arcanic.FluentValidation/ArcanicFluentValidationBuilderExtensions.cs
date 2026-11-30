using System.Reflection;
using Arcanic.FluentValidation.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Arcanic.FluentValidation;

/// <summary>
/// Validator registration methods of <see cref="IArcanicFluentValidationBuilder"/>.
/// Each validator is registered as its <see cref="IValidator{T}"/> interface and as its own class. Registering the same validator twice has no effect.
/// </summary>
public static class ArcanicFluentValidationBuilderExtensions
{
    /// <summary>
    /// Registers every validator class of an assembly.
    /// </summary>
    /// <param name="builder">The builder.</param>
    /// <param name="assembly">The assembly to scan.</param>
    /// <param name="filter">Selects the validators to register, or <see langword="null"/> to register them all.</param>
    /// <returns>The builder.</returns>
    public static IArcanicFluentValidationBuilder AddValidatorsFromAssembly(this IArcanicFluentValidationBuilder builder, Assembly assembly, Func<AssemblyScanResult, bool>? filter = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(assembly);

        foreach (var result in ValidatorAssemblyScanner.Scan(assembly, builder.Configuration.IncludeInternalTypes))
        {
            if (filter is null || filter(result))
            {
                Register(builder, result.InterfaceType, result.ValidatorType);
            }
        }

        return builder;
    }

    /// <summary>
    /// Registers every validator class of several assemblies.
    /// </summary>
    /// <param name="builder">The builder.</param>
    /// <param name="assemblies">The assemblies to scan.</param>
    /// <param name="filter">Selects the validators to register, or <see langword="null"/> to register them all.</param>
    /// <returns>The builder.</returns>
    public static IArcanicFluentValidationBuilder AddValidatorsFromAssemblies(this IArcanicFluentValidationBuilder builder, IEnumerable<Assembly> assemblies, Func<AssemblyScanResult, bool>? filter = null)
    {
        ArgumentNullException.ThrowIfNull(assemblies);

        foreach (var assembly in assemblies)
        {
            builder.AddValidatorsFromAssembly(assembly, filter);
        }

        return builder;
    }

    /// <summary>
    /// Registers every validator class of the assembly that contains a type.
    /// </summary>
    /// <typeparam name="TMarker">A type of the assembly to scan.</typeparam>
    /// <param name="builder">The builder.</param>
    /// <param name="filter">Selects the validators to register, or <see langword="null"/> to register them all.</param>
    /// <returns>The builder.</returns>
    public static IArcanicFluentValidationBuilder AddValidatorsFromAssemblyContaining<TMarker>(this IArcanicFluentValidationBuilder builder, Func<AssemblyScanResult, bool>? filter = null) =>
        builder.AddValidatorsFromAssemblyContaining(typeof(TMarker), filter);

    /// <summary>
    /// Registers every validator class of the assembly that contains a type.
    /// </summary>
    /// <param name="builder">The builder.</param>
    /// <param name="type">A type of the assembly to scan.</param>
    /// <param name="filter">Selects the validators to register, or <see langword="null"/> to register them all.</param>
    /// <returns>The builder.</returns>
    public static IArcanicFluentValidationBuilder AddValidatorsFromAssemblyContaining(this IArcanicFluentValidationBuilder builder, Type type, Func<AssemblyScanResult, bool>? filter = null)
    {
        ArgumentNullException.ThrowIfNull(type);

        return builder.AddValidatorsFromAssembly(type.Assembly, filter);
    }

    /// <summary>
    /// Registers one validator.
    /// </summary>
    /// <typeparam name="T">The type the validator validates.</typeparam>
    /// <typeparam name="TValidator">The validator class.</typeparam>
    /// <param name="builder">The builder.</param>
    /// <returns>The builder.</returns>
    public static IArcanicFluentValidationBuilder AddValidator<T, TValidator>(this IArcanicFluentValidationBuilder builder)
        where TValidator : class, IValidator<T>
    {
        ArgumentNullException.ThrowIfNull(builder);

        Register(builder, typeof(IValidator<T>), typeof(TValidator));
        return builder;
    }

    private static void Register(IArcanicFluentValidationBuilder builder, Type interfaceType, Type validatorType)
    {
        var lifetime = builder.Configuration.ValidatorLifetime;

        builder.Services.TryAddEnumerable(ServiceDescriptor.Describe(interfaceType, validatorType, lifetime));
        builder.Services.TryAdd(ServiceDescriptor.Describe(validatorType, validatorType, lifetime));
    }
}
