using LedgerLens.IdentityAccessDemo.Migrations;

namespace LedgerLens.IdentityAccessDemo.IntegrationTests;

public sealed class ErrorMessageTemplateValidatorTests
{
    [Fact]
    public void Allows_ordered_values_and_literal_braces()
    {
        var slots = ErrorMessageTemplateValidator.Validate("User {0}", "{{{0}}} has {1} requests.");
        Assert.Equal([0, 1], slots);
    }

    [Theory]
    [InlineData("User {1}", "No zero slot")]
    [InlineData("User {0", "Broken brace")]
    public void Rejects_invalid_templates(string title, string detail)
    {
        Assert.ThrowsAny<Exception>(() => ErrorMessageTemplateValidator.Validate(title, detail));
    }
}
