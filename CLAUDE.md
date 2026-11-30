# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

```bash
# Restore dependencies
dotnet restore Arcanic.FluentValidation.slnx

# Build
dotnet build Arcanic.FluentValidation.slnx --configuration Release --no-restore

# Tests use xunit.v3 on Microsoft Testing Platform (opted in via global.json), so
# dotnet test takes --solution/--project and MTP options, not VSTest ones (--filter, --collect).

# Run all tests (unit, Testing package, parity with the original FluentValidation)
dotnet test --solution Arcanic.FluentValidation.slnx --configuration Release --no-build

# Run tests with coverage (coverlet.MTP, Cobertura output)
dotnet test --solution Arcanic.FluentValidation.slnx --configuration Release --no-build --results-directory ./coverage --coverlet --coverlet-output-format cobertura

# Run a single test class (xunit filters: --filter-class, --filter-method, --filter-trait)
dotnet test --project tests/Arcanic.FluentValidation.Tests --filter-class "Arcanic.FluentValidation.Tests.CollectionTests"

# Pack NuGet packages (only src/ projects are packable)
dotnet pack Arcanic.FluentValidation.slnx --configuration Release --no-build --output ./packages

# Benchmarks against the original FluentValidation (net10.0: BenchmarkDotNet doesn't know .NET 11 yet)
dotnet run -c Release --project benchmarks/Arcanic.FluentValidation.Benchmarks -- --filter '*'
```

## What this is

An independent re-implementation of the public API of FluentValidation (https://github.com/FluentValidation/FluentValidation, Apache-2.0), packaged like the other Arcanic kit libraries. **Do not copy upstream source code**: implement from the documented behavior, and use `tests/Arcanic.FluentValidation.ParityTests` to check that our failures (property path, error code, severity, message, attempted value, executed rule sets) match the original package exactly. When behavior differs, the parity test is the source of truth unless the difference is deliberate and listed in the README's migration section.

## Packages (`src/`)

- **`Arcanic.FluentValidation.Abstractions`**: `IValidator`, `IValidator<T>`, `IValidationContext`, `Severity`, `ValidationException` (namespace `Arcanic.FluentValidation`) and `ValidationResult`, `ValidationFailure` (namespace `Arcanic.FluentValidation.Results`). `RootNamespace` is set so these namespaces match the main package, not the assembly name. It grants `InternalsVisibleTo` to the core package for the non-copying `ValidationResult(List<ValidationFailure>)` constructor
- **`Arcanic.FluentValidation`**: the engine, built-in validators and DI registration
- **`Arcanic.FluentValidation.Testing`**: `TestValidate`, `ShouldHaveValidationErrorFor`, chained `With…` assertions. Public API of the core package only

## Engine architecture (`src/Arcanic.FluentValidation/`)

- **`AbstractValidator<T>`** holds the rules. `RuleFor`/`RuleForEach`/`Transform`/`Include` create rules; `When`/`Unless`/`RuleSet` capture the rules declared in their action (`CaptureRules`) and apply a condition or rule set names to them; `DependentRules` redirects new rules to a separate list (`CaptureDependentRules`)
- **Single execution path**: every rule implements `ValueTask ValidateAsync(context, useAsync, cancellation)`. `Validate` calls it with `useAsync: false` and the task completes synchronously; async validators/conditions throw `AsyncValidatorInvokedSynchronouslyException` in that mode
- **Rules** (`Internal/`): `RuleBase<T, TValue>` (components, names, conditions, failure creation) → `PropertyRule` (reads the property lazily, only when a component's conditions pass), `CollectionPropertyRule` (per element, pushes `Name[index]` on the property chain), `IncludeRule`
- **`RuleComponent<T, TProperty>`**: one validator plus its message, error code, severity, state and conditions. A validator implementing both `IPropertyValidator` and `IAsyncPropertyValidator` (e.g. `ChildValidatorAdaptor`) runs sync or async depending on the call
- **Child validators** share the parent's failure list and `RootContextData`; `ChildValidatorAdaptor` adds the rule's property name to the child's `PropertyChain` (unless a collection rule already added `Name[i]`). Adaptors always return `true`: failures are added by the child directly
- **Builders are covariant** (`IRuleBuilder<T, out TProperty>`), so the static `TProperty` may differ from the rule's. Never cast a builder to `RuleBuilder<T, TProperty>`: use `IRuleBuilderInternal<T>` / `DefaultValidatorOptions.Configurable`. Component providers take the value as `object?` for the same reason
- **Nullable-aware child APIs**: `SetValidator(IValidator…)`, `ChildRules` extend `IRuleBuilder<T, TProperty?>` so that `TProperty` is inferred without `?` for nullable properties. The string validators (`Length`, `Matches`, …) are declared in a `#nullable disable annotations` region so that `string` and `string?` properties both work without warnings
- **Selectors** (`Internal/`): `DefaultValidatorSelector`, `RulesetValidatorSelector` (records executed rule sets in `RootContextData`, reported by `ValidationResult.RuleSetsExecuted`), `MemberNameValidatorSelector` (paths, `[]` wildcard), `CompositeValidatorSelector` (any)
- **Messages**: `MessageFormatter` replaces `{Name}` / `{Name:format}` placeholders; default templates come from `ValidatorOptions.Global.LanguageManager` (`Resources/Languages/EnglishLanguage.cs`), keyed by error code then validator name. Validator names, error codes and English messages must stay identical to upstream
- **Global configuration**: `ValidatorOptions.Global` (cascade defaults, severity, separator, resolvers, `OnFailureCreated`)

## Conventions

- File-scoped namespaces matching folders; generic files named like `AbstractValidator[T].cs`
- XML docs on every public member (`GenerateDocumentationFile` + `TreatWarningsAsErrors`)
- `ArgumentNullException.ThrowIfNull` for arguments; `ConfigureAwait(false)` on library awaits
- Tests: `Method_Condition_Expected` names with Arrange/Act/Assert comments, plain xUnit `Assert`, fixtures under `Data/`. Tests that change `ValidatorOptions.Global` go in the `GlobalOptionsCollection` (parallelization disabled) and restore the defaults in `Dispose`

## Breaking changes and versioning

The major version follows the .NET major version (11.x for .NET 10/11), not SemVer, so a minor release may contain breaking changes; list them in `.github/release-notes/v<version>.md` with migration guidance. `VersionPrefix` and package validation live in `src/Directory.Build.props`: after the first release, add `PackageValidationBaselineVersion` with the version just shipped.

## Build configuration

- **`Directory.Build.props`** (root): nullable, implicit usings, `TreatWarningsAsErrors`, `EnforceCodeStyleInBuild`, `IsPackable=false` by default, `ContinuousIntegrationBuild` on GitHub Actions
- **`src/Directory.Build.props`**: target frameworks `net10.0;net11.0`, `IsPackable=true`, NuGet metadata, version, package validation
- **`tests/Directory.Build.props`**: target frameworks, `OutputType Exe` (xunit.v3), xunit and coverlet packages
- **`Directory.Packages.props`**: central package management. `Microsoft.Extensions.DependencyInjection.Abstractions` is only referenced for `net10.0` (it is part of the .NET 11 shared framework). The original `FluentValidation` package is used only by the parity tests and benchmarks
