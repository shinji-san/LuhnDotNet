// ----------------------------------------------------------------------------
// <copyright file="ReadOnlySpanExtensions.cs" company="Private">
// Copyright (c) 2022 All Rights Reserved
// </copyright>
// <author>Sebastian Walther</author>
// <date>11/13/2022 08:48:55 PM</date>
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

#if NET8_0_OR_GREATER
namespace LuhnDotNet.Extensions;

using System;
using System.Buffers;
using System.Collections.Generic;

/// <summary>
/// Provides extension methods for working with <see cref="ReadOnlySpan{T}"/> objects,
/// specifically for alphanumeric-to-numeric conversions and validation.
/// </summary>
public static class ReadOnlySpanExtensions
{
    private static readonly SearchValues<char> Digits = SearchValues.Create("0123456789");

    /// <summary>
    /// Represents a delegate used to calculate a check digit for a numeric span of characters.
    /// </summary>
    /// <param name="number">The numeric span for which the check digit is to be calculated.</param>
    /// <returns>A <see cref="char"/> value representing the computed check digit.</returns>
    internal delegate char CheckDigitCalculator(ReadOnlySpan<char> number);

    /// <summary>
    /// Represents a delegate that defines a method to validate a numeric sequence
    /// contained within a <see cref="ReadOnlySpan{T}"/> of characters.
    /// Returns a boolean indicating whether the sequence passes the validation criteria.
    /// </summary>
    /// <param name="span">The read-only span of characters representing the numeric sequence to be validated.</param>
    /// <returns><see langword="true"/> if the span represents a valid numeric sequence,
    /// otherwise <see langword="false"/>.</returns>
    internal delegate bool IsValidNumber(ReadOnlySpan<char> span);

    /// <summary>
    /// Converts an alphanumeric string into its numeric representation.
    /// </summary>
    /// <param name="alphaNumeric">The alphanumeric span to be converted.</param>
    /// <returns>A numeric representation of the input span.</returns>
    /// <exception cref="InvalidCharacterException"><paramref name="alphaNumeric"/> is empty or contains a character
    /// that is neither a letter nor a digit.</exception>
    public static ReadOnlySpan<char> AlphaNumericToNumeric(this ReadOnlySpan<char> alphaNumeric)
    {
        if (alphaNumeric.IsEmpty)
        {
            throw InvalidCharacterException.ForMissingNumber(nameof(alphaNumeric));
        }

        Span<char> result = new char[alphaNumeric.Length * 2];

        int index = 0;
        foreach (char c in alphaNumeric)
        {
            if (!c.TryGetAlphaNumericValue(out int value))
            {
                throw new InvalidCharacterException($"The character '{c}' is not a letter or a digit!",
                    nameof(alphaNumeric));
            }

            if (value >= 10)
            {
                result[index++] = (char)('0' + value / 10);
            }

            result[index++] = (char)('0' + value % 10);
        }

        return result[..index];
    }

    /// <summary>
    /// Removes separator characters from the given alphanumeric span.
    /// </summary>
    /// <param name="identifier">The alphanumeric span from which separators are to be removed.</param>
    /// <returns>A span containing the input without separator characters.</returns>
    /// <exception cref="InvalidCharacterException"><paramref name="identifier"/> is empty or consists only of
    /// separators and white-space characters.</exception>
    public static ReadOnlySpan<char> RemoveSeparators(this ReadOnlySpan<char> identifier)
    {
        Span<char> result = new char[identifier.Length];

        // Define valid separators as a HashSet for O(1) lookup
        var separators = new HashSet<char> { '/', '\\', '-', '_', '|', ',', ' ', '.' };
        int index = 0;
        foreach (char c in identifier)
        {
            if (!separators.Contains(c))
            {
                result[index++] = c;
            }
        }

        ReadOnlySpan<char> withoutSeparators = result[..index];
        if (withoutSeparators.IsWhiteSpace())
        {
            throw InvalidCharacterException.ForMissingIdentifier(nameof(identifier));
        }

        return withoutSeparators;
    }

    /// <summary>
    /// Checks whether or not the number is valid
    /// </summary>
    /// <param name="number">An identification number</param>
    /// <param name="paramName">The name of the public parameter that <paramref name="number"/> was passed as.
    /// It becomes the <see cref="ArgumentException.ParamName"/> of the exception.</param>
    /// <returns>The trimmed identification number if valid</returns>
    /// <exception cref="InvalidCharacterException"><paramref name="number"/> is not a valid number</exception>
    internal static ReadOnlySpan<char> ValidateAndTrimNumber(this ReadOnlySpan<char> number, string paramName)
    {
        var trimmedNumber = number.Trim();
        if (trimmedNumber.IsEmpty)
        {
            throw InvalidCharacterException.ForMissingNumber(paramName);
        }

        if (trimmedNumber.TryFindNonDigit(out int index))
        {
            throw InvalidCharacterException.ForNonDigit(
                trimmedNumber[index],
                number.CountLeadingWhiteSpace() + index,
                paramName);
        }

        return trimmedNumber;
    }

    /// <summary>
    /// Computes a numeric string with an appended check digit based on the provided number and check digit calculator function.
    /// </summary>
    /// <param name="number">The numeric span for which the check digit is to be computed and appended.</param>
    /// <param name="computeCheckDigit">A delegate representing the function used to calculate the check digit.</param>
    /// <returns>A string containing the input number with the computed check digit appended.</returns>
    /// <exception cref="ArgumentException"><paramref name="number"/> is empty or contains non-digit characters.</exception>
    internal static string ComputeNumberWithCheckDigit(
        this ReadOnlySpan<char> number,
        CheckDigitCalculator computeCheckDigit)
    {
        var trimmedNumber = number.ValidateAndTrimNumber(nameof(number));
        int bufferLength = trimmedNumber.Length + 1;
        char[]? rentedFromPool = null;
        try
        {
            var buffer = bufferLength > LuhnDotNetCore.MaxStackLimit
                ? (rentedFromPool = ArrayPool<char>.Shared.Rent(bufferLength))
                : stackalloc char[bufferLength];
            var numberWithCheckDigit = buffer[..bufferLength];
            trimmedNumber.CopyTo(numberWithCheckDigit[..^1]);
            numberWithCheckDigit[^1] = computeCheckDigit(trimmedNumber);
            return numberWithCheckDigit.ToString();
        }
        finally
        {
            if (rentedFromPool is not null)
            {
                ArrayPool<char>.Shared.Return(rentedFromPool, clearArray: false);
            }
        }
    }

    /// <summary>
    /// Searches the <paramref name="number"/> for the first character that is not one of the digits '0' to '9'.
    /// </summary>
    /// <param name="number">An identification number</param>
    /// <param name="index">The zero-based index of the first character that is not a digit, if there is one.</param>
    /// <returns><see langword="true" /> if the <paramref name="number"/> contains a character that is not a
    /// digit; otherwise <see langword="false"/></returns>
    internal static bool TryFindNonDigit(this ReadOnlySpan<char> number, out int index)
    {
        index = number.IndexOfAnyExcept(Digits);
        return index >= 0;
    }

    /// <summary>
    /// Counts the white-space characters at the start of the <paramref name="number"/>.
    /// </summary>
    /// <param name="number">An identification number as it was passed in</param>
    /// <returns>The number of leading white-space characters. It is the offset between an index in the trimmed
    /// number and the index in the <paramref name="number"/>.</returns>
    internal static int CountLeadingWhiteSpace(this ReadOnlySpan<char> number) =>
        number.Length - number.TrimStart().Length;

    /// <summary>
    /// Creates a number with the specified check digit appended and validates it using the provided validation delegate.
    /// </summary>
    /// <param name="number">The base number to which the check digit will be appended.</param>
    /// <param name="checkDigit">The check digit to append to the base number.</param>
    /// <param name="isValid">A delegate function to validate the constructed number with the
    /// appended check digit.</param>
    /// <returns><see langword="true"/> if the constructed number with the appended check digit is valid,
    /// otherwise <see langword="false"/>.</returns>
    internal static bool CreateNumberWithCheckDigitAndValidate(
        this ReadOnlySpan<char> number,
        char checkDigit,
        IsValidNumber isValid)
    {
        int bufferLength = number.Length + 1;
        char[]? rentedFromPool = null;
        try
        {
            var buffer = bufferLength > LuhnDotNetCore.MaxStackLimit
                ? (rentedFromPool = ArrayPool<char>.Shared.Rent(bufferLength))
                : stackalloc char[bufferLength];
            var numberWithCheckDigit = buffer[..bufferLength];
            number.CopyTo(numberWithCheckDigit[..^1]);
            numberWithCheckDigit[^1] = checkDigit;
            return isValid(numberWithCheckDigit);
        }
        finally
        {
            if (rentedFromPool is not null)
            {
                ArrayPool<char>.Shared.Return(rentedFromPool, clearArray: false);
            }
        }
    }
}

#endif