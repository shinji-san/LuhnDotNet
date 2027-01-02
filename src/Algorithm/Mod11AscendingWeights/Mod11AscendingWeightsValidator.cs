// ----------------------------------------------------------------------------
// <copyright file="Mod11AscendingWeightsValidator.cs" company="Private">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Sebastian Walther</author>
// <date>05/26/2025 21:44:24 PM</date>
// ----------------------------------------------------------------------------

#region License

// ----------------------------------------------------------------------------
// Copyright 2025 Sebastian Walther
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in
// all copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
// THE SOFTWARE.

#endregion

namespace LuhnDotNet.Algorithm.Mod11AscendingWeights;

using Extensions;
using System;

/// <summary>
/// Provides static methods for validating numbers with Mod-11 check digits,
/// using ascending weights in the calculation process.
/// </summary>
/// <remarks>
/// The weight of a digit is its position in the number, counted from 1; the check digit has no weight.
/// A digit at a position that is a multiple of 11 has a weight that is divisible by 11 and does not change
/// the check digit. A number of 12 or more characters has such a digit and stays valid when it is wrong.
/// The check digit for a remainder of 10 is 'X'. A lower case 'x' is validated like 'X'.
/// </remarks>
public static class Mod11AscendingWeightsValidator
{
    /// <summary>
    /// The minimum length of a Mod-11 number: one digit followed by the check digit.
    /// </summary>
    private const int MinimumLength = 2;

    /// <summary>
    /// The message of the exception that is thrown for a number shorter than <see cref="MinimumLength"/>.
    /// </summary>
    private const string TooShortMessage =
        "A Mod-11 number consists of at least one digit followed by the check digit.";

    /// <summary>
    /// What the last character of a Mod-11 number has to be. It completes the message of the exception that is
    /// thrown for another character.
    /// </summary>
    private const string CheckDigitDescription = "a Mod-11 check digit ('0' to '9', 'X' or 'x')";

#if NET8_0_OR_GREATER
    /// <summary>
    /// Validates whether a given number with a Mod-11 check digit is valid.
    /// </summary>
    /// <param name="numberWithCheckDigit">
    /// The sequence of numeric characters including the Mod-11 check digit to validate.
    /// Leading and trailing white-space characters are ignored.
    /// </param>
    /// <returns>
    /// <see langword="true" /> if the number with the check digit is valid, according to the Mod-11 algorithm;
    /// otherwise, <see langword="false" />.
    /// </returns>
    /// <exception cref="InvalidCharacterException">
    /// <paramref name="numberWithCheckDigit"/> is empty or consists only of white-space characters, has no digit
    /// in front of the check digit, contains a character other than the digits '0' to '9' in front of the check
    /// digit, or doesn't end with a valid Mod-11 check digit ('0' to '9', 'X' or 'x').
    /// </exception>
    public static bool IsValidMod11Number(this ReadOnlySpan<char> numberWithCheckDigit)
    {
        var validateAndTrimNumber = numberWithCheckDigit.ValidateAndTrimMod11Number(nameof(numberWithCheckDigit));
        if (validateAndTrimNumber.Length == 10)
        {
            return validateAndTrimNumber.IsValidMod11NumberFast();
        }

        var computeCheckDigit = validateAndTrimNumber[..^1].ComputeCheckDigit();
        return computeCheckDigit == validateAndTrimNumber[^1].ToUnsignedDigitOrSpecialValue();
    }
#endif

    /// <summary>
    /// Validates whether a given number with a Mod-11 check digit is valid.
    /// </summary>
    /// <param name="numberWithCheckDigit">
    /// The sequence of numeric characters including the Mod-11 check digit to validate.
    /// Leading and trailing white-space characters are ignored.
    /// </param>
    /// <returns>
    /// <see langword="true" /> if the number with the check digit is valid, according to the Mod-11 algorithm;
    /// otherwise, <see langword="false" />.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="numberWithCheckDigit"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="InvalidCharacterException">
    /// <paramref name="numberWithCheckDigit"/> is empty or consists only of white-space characters, has no digit
    /// in front of the check digit, contains a character other than the digits '0' to '9' in front of the check
    /// digit, or doesn't end with a valid Mod-11 check digit ('0' to '9', 'X' or 'x').
    /// </exception>
    public static bool IsValidMod11Number(this string numberWithCheckDigit)
    {
        LuhnDotNetCore.ThrowIfNull(numberWithCheckDigit, nameof(numberWithCheckDigit));
#if NET8_0_OR_GREATER
        return IsValidMod11Number(numberWithCheckDigit.AsSpan());
#else
        var validateAndTrimNumber = numberWithCheckDigit.ValidateAndTrimMod11Number(nameof(numberWithCheckDigit));
        if (validateAndTrimNumber.Length == 10)
        {
            return validateAndTrimNumber.IsValidMod11NumberFast();
        }

        var computeCheckDigit = validateAndTrimNumber.Substring(0, validateAndTrimNumber.Length - 1).ComputeCheckDigit();
        return computeCheckDigit == validateAndTrimNumber[validateAndTrimNumber.Length - 1].ToUnsignedDigitOrSpecialValue();
#endif
    }

#if NET8_0_OR_GREATER
    /// <summary>
    /// Validates whether the provided check digit is valid for a given sequence of numeric characters based on the Mod-11 algorithm.
    /// </summary>
    /// <param name="checkDigit">The character representing the check digit to validate.</param>
    /// <param name="number">
    /// The sequence of numeric characters (excluding the check digit) that the check digit will be validated against.
    /// Leading and trailing white-space characters are ignored.
    /// </param>
    /// <returns>
    /// <see langword="true" /> if the provided check digit is valid for the given sequence of numeric characters according to the Mod-11 algorithm;
    /// otherwise, <see langword="false" />.
    /// </returns>
    /// <exception cref="InvalidCharacterException">
    /// <paramref name="checkDigit"/> is neither one of the digits '0' to '9' nor 'X' or 'x', or
    /// <paramref name="number"/> is empty, consists only of white-space characters or contains a character other
    /// than the digits '0' to '9'.
    /// </exception>
    public static bool IsValidMod11CheckDigit(this char checkDigit, ReadOnlySpan<char> number)
    {
        if (!checkDigit.IsAsciiDigit() && !checkDigit.IsSpecialCheckDigit())
        {
            throw new InvalidCharacterException($"The check digit '{checkDigit}' must be a digit (0-9), 'X' or 'x'.", nameof(checkDigit));
        }

        var trimmedNumber = number.ValidateAndTrimNumber(nameof(number));
        return trimmedNumber.CreateNumberWithCheckDigitAndValidate(
            checkDigit,
            n => n.IsValidMod11Number());
    }
#endif

    /// <summary>
    /// Validates whether the provided check digit is valid for a given sequence of numeric characters based on the Mod-11 algorithm.
    /// </summary>
    /// <param name="checkDigit">The check digit to validate.</param>
    /// <param name="number">
    /// The sequence of numeric characters (excluding the check digit) that the check digit will be validated against.
    /// Leading and trailing white-space characters are ignored.
    /// </param>
    /// <returns>
    /// <see langword="true" /> if the provided check digit is valid for the given sequence of numeric characters according to the Mod-11 algorithm;
    /// otherwise, <see langword="false" />.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="number"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidCharacterException">
    /// <paramref name="checkDigit"/> is neither one of the digits '0' to '9' nor 'X' or 'x', or
    /// <paramref name="number"/> is empty, consists only of white-space characters or contains a character other
    /// than the digits '0' to '9'.
    /// </exception>
    public static bool IsValidMod11CheckDigit(this char checkDigit, string number)
    {
        LuhnDotNetCore.ThrowIfNull(number, nameof(number));
#if NET8_0_OR_GREATER
        return checkDigit.IsValidMod11CheckDigit(number.AsSpan());
#else
        if (!checkDigit.IsAsciiDigit() && !checkDigit.IsSpecialCheckDigit())
        {
            throw new InvalidCharacterException($"The check digit '{checkDigit}' must be a digit (0-9), 'X' or 'x'.", nameof(checkDigit));
        }

        var mod11Number = $"{number.ValidateAndTrimNumber(nameof(number))}{checkDigit}";
        return mod11Number.IsValidMod11Number();
#endif
    }

    /// <summary>
    /// Converts the specified character to its unsigned digit or a special numeric value,
    /// depending on whether it matches the special check digit character defined in the Modulus 11 algorithm.
    /// </summary>
    /// <param name="character">
    /// The character to be evaluated and converted either to its integer value or the corresponding special value.
    /// </param>
    /// <returns>
    /// The unsigned numeric value of the character if it is a digit (0-9), or the numeric value 10 if the character matches
    /// the special check digit character ('X' or 'x') in the Modulus 11 algorithm.
    /// </returns>
    private static uint ToUnsignedDigitOrSpecialValue(this char character)
    {
        return character.IsSpecialCheckDigit() ? Mod11AscendingWeightsAlgorithm.SpecialCheckDigitValue : character.ToUnsignedIntegerDigit();
    }

    /// <summary>
    /// Determines whether a character is the special check digit character, in upper case or in lower case.
    /// </summary>
    /// <param name="character">The character to check.</param>
    /// <returns>
    /// <see langword="true" /> if <paramref name="character"/> is 'X' or 'x'; otherwise, <see langword="false" />.
    /// </returns>
    private static bool IsSpecialCheckDigit(this char character)
    {
        return character is Mod11AscendingWeightsAlgorithm.SpecialCheckDigitCharacter
            or Mod11AscendingWeightsAlgorithm.LowerCaseSpecialCheckDigitCharacter;
    }

    /// <summary>
    /// Trims whitespace from the provided number and validates whether it is a valid Mod-11 number, including the check digit.
    /// </summary>
    /// <param name="number">
    /// The sequence of numeric characters (including the check digit) to validate.
    /// </param>
    /// <param name="paramName">The name of the public parameter that <paramref name="number"/> was passed as.
    /// It becomes the <see cref="ArgumentException.ParamName"/> of the exception.</param>
    /// <returns>
    /// The trimmed sequence of numeric characters including the Mod-11 check digit, if the input is valid.
    /// </returns>
    /// <exception cref="InvalidCharacterException">
    /// Thrown if the input is empty or consists only of white-space characters, if it is shorter than
    /// <see cref="MinimumLength"/>, if it contains invalid characters, or if it doesn't end with a valid Mod-11
    /// check digit.
    /// </exception>
#if NET8_0_OR_GREATER
    private static ReadOnlySpan<char> ValidateAndTrimMod11Number(this ReadOnlySpan<char> number, string paramName)
    {
        var trimmedNumber = number.Trim();
        if (trimmedNumber.IsEmpty)
        {
            throw InvalidCharacterException.ForMissingNumber(paramName);
        }

        if (trimmedNumber.Length < MinimumLength)
        {
            throw new InvalidCharacterException(TooShortMessage, paramName);
        }

        var numberWithoutCheckDigit = trimmedNumber[..^1];
        if (numberWithoutCheckDigit.TryFindNonDigit(out int index))
        {
            throw InvalidCharacterException.ForNonDigit(
                trimmedNumber[index],
                number.CountLeadingWhiteSpace() + index,
                paramName);
        }

        if (!trimmedNumber[^1].IsSpecialCheckDigit() && !trimmedNumber[^1].IsAsciiDigit())
        {
            throw InvalidCharacterException.ForCharacter(
                trimmedNumber[^1],
                number.CountLeadingWhiteSpace() + numberWithoutCheckDigit.Length,
                CheckDigitDescription,
                paramName);
        }

        return trimmedNumber;
    }
#else
    private static string ValidateAndTrimMod11Number(this string number, string paramName)
    {
        var trimmedNumber = number.Trim();
        if (trimmedNumber.Length == 0)
        {
            throw InvalidCharacterException.ForMissingNumber(paramName);
        }

        if (trimmedNumber.Length < MinimumLength)
        {
            throw new InvalidCharacterException(TooShortMessage, paramName);
        }

        var numberWithoutCheckDigit = trimmedNumber.Substring(0, trimmedNumber.Length - 1);
        if (numberWithoutCheckDigit.TryFindNonDigit(out int index))
        {
            throw InvalidCharacterException.ForNonDigit(
                trimmedNumber[index],
                number.CountLeadingWhiteSpace() + index,
                paramName);
        }

        char checkDigit = trimmedNumber[trimmedNumber.Length - 1];
        if (!checkDigit.IsSpecialCheckDigit() && !checkDigit.IsAsciiDigit())
        {
            throw InvalidCharacterException.ForCharacter(
                checkDigit,
                number.CountLeadingWhiteSpace() + numberWithoutCheckDigit.Length,
                CheckDigitDescription,
                paramName);
        }

        return trimmedNumber;
    }
#endif

    /// <summary>
    /// Validates whether a given number with a Mod-11 check digit is valid using a faster computation method.
    /// </summary>
    /// <param name="numberWithCheckDigit">
    /// The sequence of numeric characters including the Mod-11 check digit to validate.
    /// </param>
    /// <returns>
    /// <see langword="true" /> if the number with the check digit is valid, according to the Mod-11 algorithm;
    /// otherwise, <see langword="false" />.
    /// </returns>
    /// <remarks>Source: https://en.wikipedia.org/wiki/ISBN#ISBN-10_check_digit_calculation</remarks>
#if NET8_0_OR_GREATER
    private static bool IsValidMod11NumberFast(this ReadOnlySpan<char> numberWithCheckDigit)
#else
    private static bool IsValidMod11NumberFast(this string numberWithCheckDigit)
#endif
    {
        var s = 0u;
        var t = 0u;

        for (int i = 0; i < 10; i++) {
            t += numberWithCheckDigit[i].ToUnsignedDigitOrSpecialValue();
            s += t;
        }
        return s % Mod11AscendingWeightsAlgorithm.Modulus == 0;
    }
}
