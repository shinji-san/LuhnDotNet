namespace LuhnDotNetTest.Algorithm.Mod11AscendingWeights;

using LuhnDotNet;
using LuhnDotNet.Algorithm.Mod11AscendingWeights;
using LuhnDotNet.Extensions;
using System;
using Xunit;

public class Mod11AscendingWeightsValidatorTest
{
    [Theory(DisplayName = "Validates Mod11 numbers")]
    [InlineData("06319429")]
    [InlineData("04908802")]
    [InlineData("06789572")]
    [InlineData("03855587")]
    [InlineData("3125171547")]
    [InlineData("3680087837")]
    [InlineData("0306406152")]
    [InlineData("8090273416")]
    [InlineData("097522980X")]
    [InlineData("0714105449")]
    [InlineData("0441005608")]
    [InlineData("1568656521")]
    [InlineData("378282246310006370950000000003530111333300799273987100079927398713782822463100063709500000000035301113333007992739871000799273987137828224631000637095000000000353011133330079927398710007992739871378282246310006370950000000003530111333300799273987100079927398713782822463100063709500000000035301113333007992739871000799273987137828224631000637095000000000353011133330079927398710007992739871378282246310006370950000000003530111333300799273987100079927398713782822463100063709500000000035301113333007992739871000799273987137828224631000637095000000000353011133330079927398710007992739871378282246310006370950000000003530111333300799273987100079927398713782822463100063709500000000035301113333007992739871000799273987122")]
    public void IsValidMod11Number_ReturnsTrueForValidNumber(string number)
    {
        Assert.True( number.IsValidMod11Number());
#if NET8_0_OR_GREATER
        Assert.True( number.AsSpan().IsValidMod11Number());
#endif
    }

    [Theory(DisplayName = "Validates numbers with separate Mod11 check digits")]
    [InlineData("0631942", '9')]
    [InlineData("0490880", '2')]
    [InlineData("0678957", '2')]
    [InlineData("0385558", '7')]
    [InlineData("312517154", '7')]
    [InlineData("368008783", '7')]
    [InlineData("030640615", '2')]
    [InlineData("809027341", '6')]
    [InlineData("097522980", 'X')]
    [InlineData("071410544",'9')]
    [InlineData("044100560",'8')]
    [InlineData("156865652",'1')]
    [InlineData("37828224631000637095000000000353011133330079927398710007992739871378282246310006370950000000003530111333300799273987100079927398713782822463100063709500000000035301113333007992739871000799273987137828224631000637095000000000353011133330079927398710007992739871378282246310006370950000000003530111333300799273987100079927398713782822463100063709500000000035301113333007992739871000799273987137828224631000637095000000000353011133330079927398710007992739871378282246310006370950000000003530111333300799273987100079927398713782822463100063709500000000035301113333007992739871000799273987137828224631000637095000000000353011133330079927398710007992739871378282246310006370950000000003530111333300799273987100079927398712",'2')]
    public void IsValidMod11CheckDigit_ReturnsTrueForValidCheckDigit(string number, char checkDigit)
    {
        Assert.True(checkDigit.IsValidMod11CheckDigit(number));
#if NET8_0_OR_GREATER
        Assert.True(checkDigit.IsValidMod11CheckDigit(number.AsSpan()));
#endif
    }
    
    [Theory(DisplayName = "Validates ISBN-10 numbers")]
    [InlineData("99921-58-10-7", true)]
    [InlineData("9971-5-0210-0", true)]
    [InlineData("960-425-059-0", true)]
    [InlineData("80-902734-1-6", true)]
    [InlineData("85-359-0277-5", true)]
    [InlineData("1-84356-028-3", true)]
    [InlineData("0-684-84328-5", true)]
    [InlineData("0-8044-2957-X", true)]
    [InlineData("0-8044-2957-x", true)]
    [InlineData("0-85131-041-9", true)]
    [InlineData("93-86954-21-4", true)]
    [InlineData("0-943396-04-2", true)]
    [InlineData("0-9752298-0-X", true)]
    [InlineData("0-7475-5100-6", true)]
    [InlineData("3-446-19313-8", true)]
    [InlineData("3-608-93037-X", true)]
    [InlineData("99991-58-10-7", false)]
    [InlineData("9971-5-0210-1", false)]
    [InlineData("970-425-059-0", false)]
    [InlineData("70-902734-1-6", false)]
    [InlineData("85-359-7702-5", false)]
    [InlineData("1-48356-028-3", false)]
    [InlineData("0-684-84328-4", false)]
    [InlineData("0-8044-3957-X", false)]
    [InlineData("0-8044-3957-x", false)]
    [InlineData("0-85311-041-9", false)]
    [InlineData("94-86953-21-4", false)]
    [InlineData("0-943396-40-2", false)]
    [InlineData("0-9752298-0-0", false)]
    [InlineData("0317-8471", false)]
    [InlineData("1050-124X", false)]
    [InlineData("978-92-95055-12-4", true)]
    public void IsValidISBN_ReturnsExpectedResult(string number, bool isValid)
    {
        Assert.Equal(isValid, number.RemoveSeparators().IsValidMod11Number());
#if NET8_0_OR_GREATER
        Assert.Equal(isValid, number.AsSpan().RemoveSeparators().IsValidMod11Number());
#endif
    }

    [Theory(DisplayName = "Validates PZN numbers")]
    [InlineData("06789572", true)]
    [InlineData("08497862", true)]
    [InlineData("10835964", true)]
    [InlineData("0" + "3855587", true)]
    [InlineData("0" + "3911794", true)]
    [InlineData("0" + "0497874", true)]
    [InlineData("0" + "3500909", true)]
    [InlineData("0" + "4208217", true)]
    public void IsValidPZN_ReturnsExpectedResult(string number, bool isValid)
    {
            Assert.Equal(isValid, number.RemoveSeparators().IsValidMod11Number());
#if NET8_0_OR_GREATER
            Assert.Equal(isValid, number.AsSpan().RemoveSeparators().IsValidMod11Number());
#endif
    }

    [Theory(DisplayName = "Treats a lower case 'x' as the Mod11 check digit 'X'")]
    [InlineData("080442957", true)]
    [InlineData("097522980", true)]
    [InlineData("360893037", true)]
    [InlineData("0000003", true)]
    [InlineData("12345678901", true)]
    [InlineData("080443957", false)]
    [InlineData("030640615", false)]
    [InlineData("0000004", false)]
    [InlineData("1", false)]
    public void IsValidMod11_LowerCaseX_AnswersLikeUpperCaseX(string number, bool isValid)
    {
        Assert.Equal(isValid, (number + 'X').IsValidMod11Number());
        Assert.Equal(isValid, (number + 'x').IsValidMod11Number());
        Assert.Equal(isValid, 'x'.IsValidMod11CheckDigit(number));
#if NET8_0_OR_GREATER
        Assert.Equal(isValid, (number + 'x').AsSpan().IsValidMod11Number());
        Assert.Equal(isValid, 'x'.IsValidMod11CheckDigit(number.AsSpan()));
#endif
    }

    [Theory(DisplayName = "Throws for a Mod11 number that is null, empty or white space")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData("\t\r\n")]
    public void IsValidMod11Number_NullOrBlank_ThrowsInvalidCharacterException(string number)
    {
        Assert.Throws<InvalidCharacterException>(() => number.IsValidMod11Number());
#if NET8_0_OR_GREATER
        Assert.Throws<InvalidCharacterException>(() => number.AsSpan().IsValidMod11Number());
#endif
    }

    [Theory(DisplayName = "Throws for a Mod11 number without a digit in front of the check digit")]
    [InlineData("0")]
    [InlineData("5")]
    [InlineData("X")]
    [InlineData("x")]
    [InlineData("A")]
    [InlineData(" 0 ")]
    public void IsValidMod11Number_SingleCharacter_ThrowsInvalidCharacterException(string number)
    {
        Assert.Throws<InvalidCharacterException>(() => number.IsValidMod11Number());
#if NET8_0_OR_GREATER
        Assert.Throws<InvalidCharacterException>(() => number.AsSpan().IsValidMod11Number());
#endif
    }

    [Theory(DisplayName = "Validates Mod11 numbers of the minimum length")]
    [InlineData("00", true)]
    [InlineData("11", true)]
    [InlineData("99", true)]
    [InlineData("01", false)]
    [InlineData("10", false)]
    [InlineData("1X", false)]
    [InlineData(" 11 ", true)]
    public void IsValidMod11Number_MinimumLength_ReturnsExpectedResult(string number, bool isValid)
    {
        Assert.Equal(isValid, number.IsValidMod11Number());
#if NET8_0_OR_GREATER
        Assert.Equal(isValid, number.AsSpan().IsValidMod11Number());
#endif
    }

    [Theory(DisplayName = "Throws for a Mod11 number with invalid characters")]
    [InlineData("08044A957X")]
    [InlineData("0804 42957X")]
    [InlineData("08044295-7")]
    [InlineData("X804429570")]
    [InlineData("x804429570")]
    [InlineData("08044x957X")]
    [InlineData("080442957A")]
    [InlineData("080442957-")]
    public void IsValidMod11Number_InvalidCharacter_ThrowsInvalidCharacterException(string number)
    {
        Assert.Throws<InvalidCharacterException>(() => number.IsValidMod11Number());
#if NET8_0_OR_GREATER
        Assert.Throws<InvalidCharacterException>(() => number.AsSpan().IsValidMod11Number());
#endif
    }

    [Theory(DisplayName = "Returns false for a wrong separate Mod11 check digit")]
    [InlineData("030640615", '3')]
    [InlineData("030640615", 'X')]
    [InlineData("097522980", '0')]
    public void IsValidMod11CheckDigit_ReturnsFalseForWrongCheckDigit(string number, char checkDigit)
    {
        Assert.False(checkDigit.IsValidMod11CheckDigit(number));
#if NET8_0_OR_GREATER
        Assert.False(checkDigit.IsValidMod11CheckDigit(number.AsSpan()));
#endif
    }

    [Theory(DisplayName = "Ignores white space around the number of a separate Mod11 check digit")]
    [InlineData(" 097522980", 'X', true)]
    [InlineData("097522980 ", 'X', true)]
    [InlineData(" 097522980 ", 'X', true)]
    [InlineData("\t030640615\r\n", '2', true)]
    [InlineData(" 030640615 ", '3', false)]
    public void IsValidMod11CheckDigit_WhiteSpaceAroundNumber_ReturnsExpectedResult(string number, char checkDigit, bool isValid)
    {
        Assert.Equal(isValid, checkDigit.IsValidMod11CheckDigit(number));
#if NET8_0_OR_GREATER
        Assert.Equal(isValid, checkDigit.IsValidMod11CheckDigit(number.AsSpan()));
#endif
    }

    [Theory(DisplayName = "Throws for a separate Mod11 check digit without a number")]
    [InlineData(null, '0')]
    [InlineData(null, '2')]
    [InlineData("", '0')]
    [InlineData("", 'X')]
    [InlineData("   ", '2')]
    public void IsValidMod11CheckDigit_NullOrBlankNumber_ThrowsInvalidCharacterException(string number, char checkDigit)
    {
        Assert.Throws<InvalidCharacterException>(() => checkDigit.IsValidMod11CheckDigit(number));
#if NET8_0_OR_GREATER
        Assert.Throws<InvalidCharacterException>(() => checkDigit.IsValidMod11CheckDigit(number.AsSpan()));
#endif
    }

    [Theory(DisplayName = "Throws for a separate Mod11 check digit that is neither a digit nor 'X' or 'x'")]
    [InlineData('A')]
    [InlineData(' ')]
    [InlineData('-')]
    public void IsValidMod11CheckDigit_InvalidCheckDigit_ThrowsInvalidCharacterException(char checkDigit)
    {
        var expectedMessage = $"The check digit '{checkDigit}' must be a digit (0-9), 'X' or 'x'.";

        var exception = Assert.Throws<InvalidCharacterException>(() => checkDigit.IsValidMod11CheckDigit("097522980"));
        Assert.Equal(nameof(checkDigit), exception.ParamName);
        Assert.StartsWith(expectedMessage, exception.Message);
#if NET8_0_OR_GREATER
        exception = Assert.Throws<InvalidCharacterException>(() => checkDigit.IsValidMod11CheckDigit("097522980".AsSpan()));
        Assert.Equal(nameof(checkDigit), exception.ParamName);
        Assert.StartsWith(expectedMessage, exception.Message);
#endif
    }

    [Theory(DisplayName = "Throws for a separate Mod11 check digit and a number with invalid characters")]
    [InlineData("09752A980", 'X')]
    [InlineData("0975 2980", 'X')]
    [InlineData("09752298X", '0')]
    [InlineData("09752298x", '0')]
    public void IsValidMod11CheckDigit_InvalidCharacterInNumber_ThrowsInvalidCharacterException(string number, char checkDigit)
    {
        Assert.Throws<InvalidCharacterException>(() => checkDigit.IsValidMod11CheckDigit(number));
#if NET8_0_OR_GREATER
        Assert.Throws<InvalidCharacterException>(() => checkDigit.IsValidMod11CheckDigit(number.AsSpan()));
#endif
    }

    [Theory(DisplayName = "Validates Mod11 numbers whose weighted sum exceeds 32 bits")]
    [InlineData(30894, '2', true)]
    [InlineData(30894, '9', false)]
    [InlineData(100000, '0', true)]
    [InlineData(100000, '4', false)]
    public void IsValidMod11Number_LongNumber_ReturnsExpectedResult(int length, char checkDigit, bool isValid)
    {
        // The false cases use the check digit that the overflowing 32-bit sum produced.
        string number = new string('9', length);
        string numberWithCheckDigit = number + checkDigit;

        Assert.Equal(isValid, numberWithCheckDigit.IsValidMod11Number());
        Assert.Equal(isValid, checkDigit.IsValidMod11CheckDigit(number));
#if NET8_0_OR_GREATER
        Assert.Equal(isValid, numberWithCheckDigit.AsSpan().IsValidMod11Number());
        Assert.Equal(isValid, checkDigit.IsValidMod11CheckDigit(number.AsSpan()));
#endif
    }
}