using LedgerLens.ErrorCatalog.Migrations;

namespace LedgerLens.ErrorCatalog.Tests;

public sealed class ErrorMessageTemplateValidatorTests
{
    [Fact]
    public void Accepts_contiguous_numbered_values_and_escaped_braces()
    {
        Assert.Equal([0, 1], ErrorMessageTemplateValidator.Validate("Account {0}", "{{{0}}} has {1} entries."));
    }

    [Theory]
    [InlineData("Account {1}", "Missing zero")]
    [InlineData("Account {0", "Broken brace")]
    [InlineData("Account {0}", "Value {9}")]
    public void Rejects_invalid_placeholder_sets(string title, string detail)
    {
        Assert.ThrowsAny<Exception>(() => ErrorMessageTemplateValidator.Validate(title, detail));
    }
}
