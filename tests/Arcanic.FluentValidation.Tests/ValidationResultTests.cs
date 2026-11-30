using Arcanic.FluentValidation.Results;

namespace Arcanic.FluentValidation.Tests;

public class ValidationResultTests
{
    [Fact]
    public void IsValid_WithoutErrors_ReturnsTrue()
    {
        // Arrange
        var result = new ValidationResult();

        // Act & Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Constructor_WithNullFailures_IgnoresThem()
    {
        // Arrange
        var failures = new[] { new ValidationFailure("Name", "Required"), null! };

        // Act
        var result = new ValidationResult(failures);

        // Assert
        Assert.Single(result.Errors);
        Assert.False(result.IsValid);
    }

    [Fact]
    public void ToString_WithSeparator_JoinsMessages()
    {
        // Arrange
        var result = new ValidationResult([new ValidationFailure("A", "First"), new ValidationFailure("B", "Second")]);

        // Act
        var text = result.ToString(" | ");

        // Assert
        Assert.Equal("First | Second", text);
    }

    [Fact]
    public void ToDictionary_GroupsMessagesByProperty()
    {
        // Arrange
        var result = new ValidationResult(
        [
            new ValidationFailure("Name", "Required"),
            new ValidationFailure("Name", "Too short"),
            new ValidationFailure("Email", "Invalid"),
        ]);

        // Act
        var dictionary = result.ToDictionary();

        // Assert
        Assert.Equal(["Required", "Too short"], dictionary["Name"]);
        Assert.Equal(["Invalid"], dictionary["Email"]);
    }

    [Fact]
    public void Constructor_WithOtherResults_MergesErrorsAndRuleSets()
    {
        // Arrange
        var first = new ValidationResult([new ValidationFailure("A", "a")]) { RuleSetsExecuted = ["default"] };
        var second = new ValidationResult([new ValidationFailure("B", "b")]) { RuleSetsExecuted = ["Create", "default"] };

        // Act
        var combined = new ValidationResult([first, second]);

        // Assert
        Assert.Equal(2, combined.Errors.Count);
        Assert.Equal(["default", "Create"], combined.RuleSetsExecuted);
    }

    [Fact]
    public void ValidationException_WithErrors_DescribesEveryFailure()
    {
        // Arrange
        var errors = new[] { new ValidationFailure("Name", "'Name' must not be empty.") };

        // Act
        var exception = new ValidationException(errors);

        // Assert
        Assert.Equal($"Validation failed: {Environment.NewLine} -- Name: 'Name' must not be empty. Severity: Error", exception.Message);
        Assert.Same(errors[0], Assert.Single(exception.Errors));
    }

    [Fact]
    public void ValidationException_WithAppendDefaultMessage_PrefixesCustomMessage()
    {
        // Arrange
        var errors = new[] { new ValidationFailure("Name", "Required") };

        // Act
        var exception = new ValidationException("Customer is invalid.", errors, appendDefaultMessage: true);

        // Assert
        Assert.StartsWith("Customer is invalid. Validation failed:", exception.Message);
    }
}
