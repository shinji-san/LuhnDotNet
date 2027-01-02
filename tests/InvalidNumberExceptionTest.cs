namespace LuhnDotNetTest;

using LuhnDotNet;
using LuhnDotNet.Algorithm.Damm;
using LuhnDotNet.Algorithm.Luhn;
using LuhnDotNet.Algorithm.Mod11AscendingWeights;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Xunit;

/// <summary>
/// Tests what the exception for an invalid number tells the caller.
/// </summary>
public class InvalidNumberExceptionTest
{
    /// <summary>
    /// A check digit that every algorithm under test accepts.
    /// </summary>
    private const char CheckDigit = '0';

    /// <summary>
    /// The part of a name in <see cref="Operations"/> that marks an operation on a span.
    /// </summary>
    private const string SpanMarker = "(span";

    /// <summary>
    /// The quasigroup for the Damm operations that take one.
    /// </summary>
    private static readonly AntisymmetricQuasiGroup QuasiGroup = new AntisymmetricQuasiGroup(new[,]
    {
        { 0, 3, 1, 7, 5, 9, 8, 6, 4, 2 },
        { 7, 0, 9, 2, 1, 5, 4, 8, 6, 3 },
        { 4, 2, 0, 6, 8, 7, 1, 3, 5, 9 },
        { 1, 7, 5, 0, 9, 8, 3, 4, 2, 6 },
        { 6, 1, 2, 3, 0, 4, 5, 9, 7, 8 },
        { 3, 6, 7, 4, 2, 0, 9, 5, 8, 1 },
        { 5, 8, 6, 9, 7, 2, 0, 1, 3, 4 },
        { 8, 9, 4, 5, 3, 6, 2, 0, 1, 7 },
        { 9, 4, 3, 8, 6, 1, 7, 2, 0, 5 },
        { 2, 5, 8, 1, 4, 3, 6, 7, 9, 0 },
    });

    /// <summary>
    /// The operations that take a number, each with the name of the public parameter the number is passed as.
    /// </summary>
    private static readonly Dictionary<string, (Func<string, object> Run, string ParamName)> Operations = new()
    {
        ["Luhn.IsValidLuhnNumber"] = (number => number.IsValidLuhnNumber(), "luhnNumber"),
        ["Luhn.IsValidLuhnCheckDigit"] = (number => CheckDigit.IsValidLuhnCheckDigit(number), "number"),
        ["Luhn.ComputeLuhnCheckDigit"] = (number => number.ComputeLuhnCheckDigit(), "number"),
        ["Luhn.ComputeLuhnNumber"] = (number => number.ComputeLuhnNumber(), "number"),
        ["Damm.IsValidDammNumber"] = (number => number.IsValidDammNumber(), "dammNumber"),
        ["Damm.IsValidDammNumber(group)"] = (number => number.IsValidDammNumber(QuasiGroup), "dammNumber"),
        ["Damm.IsValidDammCheckDigit"] = (number => CheckDigit.IsValidDammCheckDigit(number), "number"),
        ["Damm.IsValidDammCheckDigit(group)"] =
            (number => CheckDigit.IsValidDammCheckDigit(number, QuasiGroup), "number"),
        ["Damm.ComputeDammCheckDigit"] = (number => number.ComputeDammCheckDigit(), "number"),
        ["Damm.ComputeDammCheckDigit(group)"] = (number => number.ComputeDammCheckDigit(QuasiGroup), "number"),
        ["Damm.ComputeDammNumber"] = (number => number.ComputeDammNumber(), "number"),
        ["Damm.ComputeDammNumber(group)"] = (number => number.ComputeDammNumber(QuasiGroup), "number"),
        ["Mod11.IsValidMod11Number"] = (number => number.IsValidMod11Number(), "numberWithCheckDigit"),
        ["Mod11.IsValidMod11CheckDigit"] = (number => CheckDigit.IsValidMod11CheckDigit(number), "number"),
        ["Mod11.ComputeMod11CheckDigit"] = (number => number.ComputeMod11CheckDigit(), "number"),
        ["Mod11.ComputeMod11Number"] = (number => number.ComputeMod11Number(), "number"),
#if NET8_0_OR_GREATER
        ["Luhn.IsValidLuhnNumber(span)"] = (number => number.AsSpan().IsValidLuhnNumber(), "luhnNumber"),
        ["Luhn.IsValidLuhnCheckDigit(span)"] =
            (number => CheckDigit.IsValidLuhnCheckDigit(number.AsSpan()), "number"),
        ["Luhn.ComputeLuhnCheckDigit(span)"] = (number => number.AsSpan().ComputeLuhnCheckDigit(), "number"),
        ["Luhn.ComputeLuhnNumber(span)"] = (number => number.AsSpan().ComputeLuhnNumber(), "number"),
        ["Damm.IsValidDammNumber(span)"] = (number => number.AsSpan().IsValidDammNumber(), "dammNumber"),
        ["Damm.IsValidDammNumber(span, group)"] =
            (number => number.AsSpan().IsValidDammNumber(QuasiGroup), "dammNumber"),
        ["Damm.IsValidDammCheckDigit(span)"] =
            (number => CheckDigit.IsValidDammCheckDigit(number.AsSpan()), "number"),
        ["Damm.IsValidDammCheckDigit(span, group)"] =
            (number => CheckDigit.IsValidDammCheckDigit(number.AsSpan(), QuasiGroup), "number"),
        ["Damm.ComputeDammCheckDigit(span)"] = (number => number.AsSpan().ComputeDammCheckDigit(), "number"),
        ["Damm.ComputeDammCheckDigit(span, group)"] =
            (number => number.AsSpan().ComputeDammCheckDigit(QuasiGroup), "number"),
        ["Damm.ComputeDammNumber(span)"] = (number => number.AsSpan().ComputeDammNumber(), "number"),
        ["Damm.ComputeDammNumber(span, group)"] =
            (number => number.AsSpan().ComputeDammNumber(QuasiGroup), "number"),
        ["Mod11.IsValidMod11Number(span)"] =
            (number => number.AsSpan().IsValidMod11Number(), "numberWithCheckDigit"),
        ["Mod11.IsValidMod11CheckDigit(span)"] =
            (number => CheckDigit.IsValidMod11CheckDigit(number.AsSpan()), "number"),
        ["Mod11.ComputeMod11CheckDigit(span)"] = (number => number.AsSpan().ComputeMod11CheckDigit(), "number"),
        ["Mod11.ComputeMod11Number(span)"] = (number => number.AsSpan().ComputeMod11Number(), "number"),
#endif
    };

    /// <summary>
    /// Numbers that every operation in <see cref="Operations"/> rejects. Together they reach every place that
    /// throws for an invalid number.
    /// </summary>
    private static readonly string[] InvalidNumbers =
    {
        "",
        "   ",
        "O",
        "4539 1488 0343 6467",
        "453914880343646O",
        " 453914880343646O ",
    };

    /// <summary>
    /// Names of the operations in <see cref="Operations"/>.
    /// </summary>
    public static IEnumerable<object[]> OperationNames =>
        Operations.Keys.Select(operationName => new object[] { operationName });

    /// <summary>
    /// Names of the operations in <see cref="Operations"/> that take the number as a string. Only a string can be
    /// <see langword="null"/>.
    /// </summary>
    public static IEnumerable<object[]> StringOperationNames =>
        from operationName in Operations.Keys
        where !operationName.Contains(SpanMarker)
        select new object[] { operationName };

#if NET8_0_OR_GREATER
    /// <summary>
    /// Names of the operations in <see cref="Operations"/> that take the number as a span.
    /// </summary>
    public static IEnumerable<object[]> SpanOperationNames =>
        from operationName in Operations.Keys
        where operationName.Contains(SpanMarker)
        select new object[] { operationName };
#endif

    /// <summary>
    /// Every operation in <see cref="Operations"/> combined with every number in <see cref="InvalidNumbers"/>.
    /// </summary>
    public static IEnumerable<object[]> OperationsAndInvalidNumbers =>
        from operationName in Operations.Keys
        from invalidNumber in InvalidNumbers
        select new object[] { operationName, invalidNumber };

    /// <summary>
    /// Tests that a number that is <see langword="null"/> throws an <see cref="ArgumentNullException"/> that names
    /// the parameter of the called method.
    /// </summary>
    /// <param name="operationName">Name of the operation in <see cref="Operations"/></param>
    [Theory(DisplayName = "Null number: ArgumentNullException names the parameter of the called method")]
    [MemberData(nameof(StringOperationNames))]
    public void NullNumber_ThrowsArgumentNullExceptionWithParamName(string operationName)
    {
        var (run, paramName) = Operations[operationName];

        var exception = Assert.Throws<ArgumentNullException>(() => run(null));

        Assert.Equal(paramName, exception.ParamName);
    }

#if NET8_0_OR_GREATER
    /// <summary>
    /// Tests that a span made from a string that is <see langword="null"/> is rejected like an empty span.
    /// </summary>
    /// <param name="operationName">Name of the operation in <see cref="Operations"/></param>
    /// <remarks>
    /// A span is a value and can't be <see langword="null"/>. The span of a <see langword="null"/> string is the
    /// empty span.
    /// </remarks>
    [Theory(DisplayName = "Null string as span: InvalidCharacterException like for an empty span")]
    [MemberData(nameof(SpanOperationNames))]
    public void NullStringAsSpan_ThrowsInvalidCharacterException(string operationName)
    {
        var (run, paramName) = Operations[operationName];

        var exception = Assert.Throws<InvalidCharacterException>(() => run(null));

        Assert.Equal(paramName, exception.ParamName);
    }
#endif

    /// <summary>
    /// Tests that a number that is <see langword="null"/> is reported before an invalid check digit.
    /// </summary>
    [Fact(DisplayName = "Null number: reported before an invalid check digit")]
    public void NullNumber_WithInvalidCheckDigit_ThrowsArgumentNullException()
    {
        const char invalidCheckDigit = 'A';
        const string nullNumber = null;
        const string paramName = "number";

        Assert.Equal(paramName, Assert.Throws<ArgumentNullException>(
            () => invalidCheckDigit.IsValidLuhnCheckDigit(nullNumber)).ParamName);
        Assert.Equal(paramName, Assert.Throws<ArgumentNullException>(
            () => invalidCheckDigit.IsValidDammCheckDigit(nullNumber)).ParamName);
        Assert.Equal(paramName, Assert.Throws<ArgumentNullException>(
            () => invalidCheckDigit.IsValidDammCheckDigit(nullNumber, QuasiGroup)).ParamName);
        Assert.Equal(paramName, Assert.Throws<ArgumentNullException>(
            () => invalidCheckDigit.IsValidMod11CheckDigit(nullNumber)).ParamName);
    }

    /// <summary>
    /// Tests that a number that is <see langword="null"/> is reported before a quasigroup that is
    /// <see langword="null"/>.
    /// </summary>
    [Fact(DisplayName = "Null number: reported before a null quasigroup")]
    public void NullNumber_WithNullQuasiGroup_ThrowsArgumentNullExceptionForNumber()
    {
        const string nullNumber = null;
        AntisymmetricQuasiGroup nullQuasiGroup = null;

        Assert.Equal("dammNumber", Assert.Throws<ArgumentNullException>(
            () => nullNumber.IsValidDammNumber(nullQuasiGroup)).ParamName);
        Assert.Equal("number", Assert.Throws<ArgumentNullException>(
            () => CheckDigit.IsValidDammCheckDigit(nullNumber, nullQuasiGroup)).ParamName);
        Assert.Equal("number", Assert.Throws<ArgumentNullException>(
            () => nullNumber.ComputeDammCheckDigit(nullQuasiGroup)).ParamName);
        Assert.Equal("number", Assert.Throws<ArgumentNullException>(
            () => nullNumber.ComputeDammNumber(nullQuasiGroup)).ParamName);
    }

    /// <summary>
    /// Tests that the exception names the parameter of the called method, not one of an internal helper.
    /// </summary>
    /// <param name="operationName">Name of the operation in <see cref="Operations"/></param>
    /// <param name="invalidNumber">A number the operation rejects</param>
    [Theory(DisplayName = "Invalid number: ParamName is the parameter of the called method")]
    [MemberData(nameof(OperationsAndInvalidNumbers))]
    public void InvalidNumber_ParamNameIsParameterOfCalledMethod(string operationName, string invalidNumber)
    {
        var (run, paramName) = Operations[operationName];

        var exception = Assert.Throws<InvalidCharacterException>(() => run(invalidNumber));

        Assert.Equal(paramName, exception.ParamName);
    }

    /// <summary>
    /// Tests that the message doesn't repeat the number, neither as a whole nor in parts.
    /// </summary>
    /// <param name="operationName">Name of the operation in <see cref="Operations"/></param>
    /// <param name="invalidNumber">A number the operation rejects</param>
    /// <remarks>
    /// A mistyped card number must not reach a log through the message of the exception.
    /// </remarks>
    [Theory(DisplayName = "Invalid number: message doesn't contain the number")]
    [MemberData(nameof(OperationsAndInvalidNumbers))]
    public void InvalidNumber_MessageDoesNotContainNumber(string operationName, string invalidNumber)
    {
        var (run, _) = Operations[operationName];

        var exception = Assert.Throws<InvalidCharacterException>(() => run(invalidNumber));

        foreach (Match digitGroup in Regex.Matches(invalidNumber, "[0-9]{4,}"))
        {
            Assert.DoesNotContain(digitGroup.Value, exception.Message);
        }
    }

    /// <summary>
    /// Tests that the message names the code point of the first invalid character and its index in the number as
    /// it was passed in, leading white space included.
    /// </summary>
    /// <param name="operationName">Name of the operation in <see cref="Operations"/></param>
    [Theory(DisplayName = "Invalid number: message names code point and index of the invalid character")]
    [MemberData(nameof(OperationNames))]
    public void InvalidNumber_MessageNamesCodePointAndIndex(string operationName)
    {
        var (run, _) = Operations[operationName];

        var exception = Assert.Throws<InvalidCharacterException>(() => run("  4539O48803436467 "));

        Assert.Contains("U+004F at index 6", exception.Message);
    }

    /// <summary>
    /// Tests that the message names code point and index of an invalid check digit at the end of a Mod-11 number.
    /// </summary>
    [Fact(DisplayName = "Invalid Mod11 check digit: message names code point and index")]
    public void InvalidMod11CheckDigit_MessageNamesCodePointAndIndex()
    {
        const string numberWithInvalidCheckDigit = "  030640615Y ";
        const string expected = "U+0059 at index 11";

        var exception = Assert.Throws<InvalidCharacterException>(
            () => numberWithInvalidCheckDigit.IsValidMod11Number());
        Assert.Contains(expected, exception.Message);
#if NET8_0_OR_GREATER
        exception = Assert.Throws<InvalidCharacterException>(
            () => numberWithInvalidCheckDigit.AsSpan().IsValidMod11Number());
        Assert.Contains(expected, exception.Message);
#endif
    }
}
