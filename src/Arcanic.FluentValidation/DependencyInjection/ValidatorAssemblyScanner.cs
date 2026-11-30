using System.Reflection;

namespace Arcanic.FluentValidation.DependencyInjection;

/// <summary>
/// Finds the validator classes of an assembly.
/// </summary>
internal static class ValidatorAssemblyScanner
{
    /// <summary>
    /// Finds the concrete, non-generic classes that implement <see cref="IValidator{T}"/>, once per closed validator interface they implement.
    /// </summary>
    /// <param name="assembly">The assembly to scan.</param>
    /// <param name="includeInternalTypes">Whether internal classes are included in addition to public ones.</param>
    /// <returns>The validators found.</returns>
    public static IEnumerable<AssemblyScanResult> Scan(Assembly assembly, bool includeInternalTypes)
    {
        foreach (var type in GetLoadableTypes(assembly))
        {
            if (!type.IsClass || type.IsAbstract || type.IsGenericTypeDefinition || !IsVisible(type, includeInternalTypes))
            {
                continue;
            }

            foreach (var interfaceType in type.GetInterfaces())
            {
                if (interfaceType.IsGenericType && interfaceType.GetGenericTypeDefinition() == typeof(IValidator<>))
                {
                    yield return new AssemblyScanResult(interfaceType, type);
                }
            }
        }
    }

    private static bool IsVisible(Type type, bool includeInternalTypes)
    {
        if (type.IsVisible)
        {
            return true;
        }

        if (!includeInternalTypes)
        {
            return false;
        }

        // Internal top-level classes, and classes nested (as public or internal) in such classes.
        for (var current = type; current is not null; current = current.DeclaringType)
        {
            var accessible = current.IsNested
                ? current.IsNestedPublic || current.IsNestedAssembly || current.IsNestedFamORAssem
                : current.IsPublic || current.IsNotPublic;

            if (!accessible)
            {
                return false;
            }
        }

        return true;
    }

    private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException exception)
        {
            return exception.Types.Where(type => type is not null)!;
        }
    }
}
