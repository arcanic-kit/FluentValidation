using System.Globalization;
using Arcanic.FluentValidation.Internal;

namespace Arcanic.FluentValidation.Tests;

public class MessageFormatterTests
{
    [Fact]
    public void BuildMessage_WithKnownPlaceholders_ReplacesThem()
    {
        // Arrange
        var formatter = new MessageFormatter().AppendPropertyName("Name").AppendArgument("MaxLength", 10);

        // Act
        var message = formatter.BuildMessage("'{PropertyName}' must be at most {MaxLength} characters.");

        // Assert
        Assert.Equal("'Name' must be at most 10 characters.", message);
    }

    [Fact]
    public void BuildMessage_WithUnknownPlaceholder_KeepsIt()
    {
        // Arrange
        var formatter = new MessageFormatter().AppendPropertyName("Name");

        // Act
        var message = formatter.BuildMessage("{PropertyName} {Unknown}");

        // Assert
        Assert.Equal("Name {Unknown}", message);
    }

    [Fact]
    public void BuildMessage_WithFormat_FormatsValue()
    {
        // Arrange
        var previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        try
        {
            var formatter = new MessageFormatter().AppendArgument("Amount", 1234.5m);

            // Act
            var message = formatter.BuildMessage("Total: {Amount:N2}");

            // Assert
            Assert.Equal("Total: 1,234.50", message);
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    [Fact]
    public void BuildMessage_WithNullValue_UsesEmptyString()
    {
        // Arrange
        var formatter = new MessageFormatter().AppendPropertyValue(null);

        // Act
        var message = formatter.BuildMessage("[{PropertyValue}]");

        // Assert
        Assert.Equal("[]", message);
    }

    [Fact]
    public void BuildMessage_WithUnbalancedBraces_LeavesTextUnchanged()
    {
        // Arrange
        var formatter = new MessageFormatter().AppendPropertyName("Name");

        // Act
        var message = formatter.BuildMessage("{ {PropertyName} {");

        // Assert
        Assert.Equal("{ Name {", message);
    }

    [Theory]
    [InlineData("FirstName", "First Name")]
    [InlineData("CustomerID", "Customer ID")]
    [InlineData("HTMLParser", "HTML Parser")]
    [InlineData("Address.Line1", "Address Line1")]
    [InlineData("Name", "Name")]
    [InlineData("", "")]
    public void SplitPascalCase_ReturnsWords(string input, string expected)
    {
        // Act
        var result = input.SplitPascalCase();

        // Assert
        Assert.Equal(expected, result);
    }
}
