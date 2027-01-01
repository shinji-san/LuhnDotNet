namespace LuhnDotNetTest;

using LuhnDotNet;
using LuhnDotNet.Algorithm.Damm;
using LuhnDotNet.Algorithm.Luhn;
using System;
using Xunit;

/// <summary>
/// Tests which characters <c>IsValidLuhnCheckDigit</c> and <c>IsValidDammCheckDigit</c> accept as check digit.
/// </summary>
/// <remarks>
/// Both methods check the character with the same guard. A character other than '0' to '9' has to end in an
/// <see cref="InvalidCharacterException"/> that names the character and the parameter <c>checkDigit</c>.
/// </remarks>
public class CheckDigitCharacterTest
{
    /// <summary>
    /// A digit string that is a valid payload for both algorithms under test.
    /// </summary>
    private const string Payload = "7992739871";

    /// <summary>
    /// Tests that each of the digits '0' to '9' is accepted as check digit.
    /// </summary>
    /// <param name="digit">The character that is passed as check digit</param>
    [Theory(DisplayName = "Digit as check digit doesn't throw")]
    [InlineData('0')]
    [InlineData('1')]
    [InlineData('2')]
    [InlineData('3')]
    [InlineData('4')]
    [InlineData('5')]
    [InlineData('6')]
    [InlineData('7')]
    [InlineData('8')]
    [InlineData('9')]
    public void IsValidCheckDigit_Digit_DoesNotThrow(char digit)
    {
        Assert.Null(Record.Exception(() => digit.IsValidLuhnCheckDigit(Payload)));
        Assert.Null(Record.Exception(() => digit.IsValidDammCheckDigit(Payload)));
#if NET8_0_OR_GREATER
        Assert.Null(Record.Exception(() => digit.IsValidLuhnCheckDigit(Payload.AsSpan())));
        Assert.Null(Record.Exception(() => digit.IsValidDammCheckDigit(Payload.AsSpan())));
#endif
    }

    /// <summary>
    /// Tests that a character other than '0' to '9' is rejected as check digit.
    /// </summary>
    /// <param name="invalidCheckDigit">The character that is passed as check digit</param>
    [Theory(DisplayName = "Character other than a digit as check digit throws an InvalidCharacterException")]
    [InlineData('/')] // The character just before '0'
    [InlineData(':')] // The character just after '9'
    [InlineData('a')]
    [InlineData('z')]
    [InlineData('A')]
    [InlineData('Z')]
    [InlineData('!')]
    [InlineData('@')]
    [InlineData('#')]
    [InlineData('$')]
    [InlineData('%')]
    [InlineData('^')]
    [InlineData('&')]
    [InlineData('*')]
    [InlineData('(')]
    [InlineData(')')]
    [InlineData('-')]
    [InlineData('_')]
    [InlineData('=')]
    [InlineData('+')]
    [InlineData(' ')]
    [InlineData('\t')]
    [InlineData('\n')]
    [InlineData('\r')]
    public void IsValidCheckDigit_NonDigit_ThrowsInvalidCharacterException(char invalidCheckDigit)
    {
        AssertIsRejected(invalidCheckDigit, () => invalidCheckDigit.IsValidLuhnCheckDigit(Payload));
        AssertIsRejected(invalidCheckDigit, () => invalidCheckDigit.IsValidDammCheckDigit(Payload));
#if NET8_0_OR_GREATER
        AssertIsRejected(invalidCheckDigit, () => invalidCheckDigit.IsValidLuhnCheckDigit(Payload.AsSpan()));
        AssertIsRejected(invalidCheckDigit, () => invalidCheckDigit.IsValidDammCheckDigit(Payload.AsSpan()));
#endif
    }

    /// <summary>
    /// Asserts that <paramref name="validation"/> throws an <see cref="InvalidCharacterException"/> that names
    /// the rejected character and the parameter <c>checkDigit</c>.
    /// </summary>
    /// <param name="invalidCheckDigit">The character that was passed as check digit</param>
    /// <param name="validation">The call under test</param>
    private static void AssertIsRejected(char invalidCheckDigit, Func<bool> validation)
    {
        var exception = Assert.Throws<InvalidCharacterException>(() => validation());
        Assert.Contains($"The character '{invalidCheckDigit}' is not a valid digit", exception.Message);
        Assert.Contains("The character must be between '0' and '9'", exception.Message);
        Assert.Equal("checkDigit", exception.ParamName);
    }
}
