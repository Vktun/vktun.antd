using FluentAssertions;

namespace Vktun.Antd.Core.Tests;

[TestClass]
public sealed class AntdValidationTests
{
    [TestMethod]
    public void Required_RejectsEmptyValuesButAcceptsZeroAndFalse()
    {
        AntdValidation.IsRequiredValuePresent(null).Should().BeFalse();
        AntdValidation.IsRequiredValuePresent("  ").Should().BeFalse();
        AntdValidation.IsRequiredValuePresent(Array.Empty<string>()).Should().BeFalse();
        AntdValidation.IsRequiredValuePresent(new[] { "A" }).Should().BeTrue();
        AntdValidation.IsRequiredValuePresent(0).Should().BeTrue();
        AntdValidation.IsRequiredValuePresent(false).Should().BeTrue();
    }

    [TestMethod]
    public void Length_UsesInclusiveBoundsAndDoesNotReplaceRequiredRule()
    {
        AntdValidation.IsLengthValid("abc", 3, 3).Should().BeTrue();
        AntdValidation.IsLengthValid("ab", 3, 5).Should().BeFalse();
        AntdValidation.IsLengthValid("abcdef", 3, 5).Should().BeFalse();
        AntdValidation.IsLengthValid(null, 3, 5).Should().BeTrue();
    }

    [TestMethod]
    public void Pattern_ReturnsFalseForInvalidRegexAndNonMatchingValues()
    {
        AntdValidation.IsPatternValid("ABC", "^[A-Z]+$").Should().BeTrue();
        AntdValidation.IsPatternValid("abc", "^[A-Z]+$").Should().BeFalse();
        AntdValidation.IsPatternValid("abc", "[").Should().BeFalse();
        AntdValidation.IsPatternValid(null, "^[A-Z]+$").Should().BeTrue();
        AntdValidation.IsPatternValid("abc", "").Should().BeTrue();
    }
}
