// ----------------------------------------------------------------------------
// <copyright file="StringExtension.cs" company="Private">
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

namespace LuhnDotNet.Extensions;

using System;
using System.Collections.Generic;
using System.Text;

#if NET8_0_OR_GREATER
using System.Buffers;
#endif

/// <summary>
/// Provides extension methods for string processing.
/// </summary>
public static class StringExtension
{
    /// <summary>
    /// Converts an alphanumeric string to a numeric string.
    /// </summary>
    /// <param name="alphaNumeric">The alphanumeric string to convert.</param>
    /// <returns>A numeric string where each letter in the input string is replaced by its decimal ASCII value
    /// minus 55.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="alphaNumeric"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidCharacterException"><paramref name="alphaNumeric"/> is empty or contains a character
    /// that is neither a letter nor a digit.</exception>
    /// <remarks>
    /// This method iterates over each character in the input string. If the character is a letter, it is replaced
    /// by its decimal ASCII value minus 55. If the character is a digit, it is left unchanged.
    /// Only the ASCII letters 'A' to 'Z' and 'a' to 'z' and the ASCII digits '0' to '9' are accepted. Lower case
    /// letters are treated like upper case letters. The conversion doesn't depend on the current culture.
    /// </remarks>
    public static string AlphaNumericToNumeric(this string alphaNumeric)
#if NET8_0_OR_GREATER
    {
        LuhnDotNetCore.ThrowIfNull(alphaNumeric, nameof(alphaNumeric));
        if (alphaNumeric.Length == 0)
        {
            throw InvalidCharacterException.ForMissingNumber(nameof(alphaNumeric));
        }

        char[]? rentedFromPool = null;
        var length = alphaNumeric.Length * 2;
        try
        {
            var buffer = length > LuhnDotNetCore.MaxStackLimit
                ? (rentedFromPool = ArrayPool<char>.Shared.Rent(length))
                : stackalloc char[length];
            var result = buffer[..length];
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

            return result[..index].ToString();
        }
        finally
        {
            if (rentedFromPool is not null)
            {
                ArrayPool<char>.Shared.Return(rentedFromPool, clearArray: false);
            }
        }
    }
#else
    {
        LuhnDotNetCore.ThrowIfNull(alphaNumeric, nameof(alphaNumeric));
        if (alphaNumeric.Length == 0)
        {
            throw InvalidCharacterException.ForMissingNumber(nameof(alphaNumeric));
        }

        var result = new StringBuilder();

        foreach (char c in alphaNumeric)
        {
            if (!c.TryGetAlphaNumericValue(out int value))
            {
                throw new InvalidCharacterException($"The character '{c}' is not a letter or a digit!",
                    nameof(alphaNumeric));
            }

            if (value >= 10)
            {
                result.Append((char)('0' + value / 10));
            }

            result.Append((char)('0' + value % 10));
        }

        return result.ToString();
    }
#endif

    /// <summary>
    /// Removes all separators from the input identifier string.
    /// </summary>
    /// <param name="identifier">The input identifier string with separators.</param>
    /// <returns>The identifier string without separators.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="identifier"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidCharacterException"><paramref name="identifier"/> is empty or consists only of
    /// separators and white-space characters.</exception>
    public static string RemoveSeparators(this string identifier)
    {
        LuhnDotNetCore.ThrowIfNull(identifier, nameof(identifier));

        // Define valid separators as a HashSet for O(1) lookup
        var separators = new HashSet<char> { '/', '\\', '-', '_', '|', ',', ' ', '.' };
        var result = new StringBuilder();

        foreach (char c in identifier)
        {
            if (!separators.Contains(c))
            {
                result.Append(c);
            }
        }

        var withoutSeparators = result.ToString();
        if (string.IsNullOrWhiteSpace(withoutSeparators))
        {
            throw InvalidCharacterException.ForMissingIdentifier(nameof(identifier));
        }

        return withoutSeparators;
    }

#if !NET8_0_OR_GREATER
    /// <summary>
    /// Checks whether the number is valid
    /// </summary>
    /// <param name="number">An identification number</param>
    /// <param name="paramName">The name of the public parameter that <paramref name="number"/> was passed as.
    /// It becomes the <see cref="ArgumentException.ParamName"/> of the exception.</param>
    /// <returns>The trimmed identification number if valid</returns>
    /// <exception cref="InvalidCharacterException"><paramref name="number"/> is empty, consists only of
    /// white-space characters or contains a character other than the digits '0' to '9'.</exception>
    internal static string ValidateAndTrimNumber(this string number, string paramName)
    {
        var trimmedNumber = number.Trim();
        if (trimmedNumber.Length == 0)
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
    /// Searches the <paramref name="number"/> for the first character that is not one of the digits '0' to '9'.
    /// </summary>
    /// <param name="number">An identification number</param>
    /// <param name="index">The zero-based index of the first character that is not a digit, if there is one.</param>
    /// <returns><see langword="true" /> if the <paramref name="number"/> contains a character that is not a
    /// digit; otherwise <see langword="false"/></returns>
    internal static bool TryFindNonDigit(this string number, out int index)
    {
        for (index = 0; index < number.Length; index++)
        {
            if (!number[index].IsAsciiDigit())
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Counts the white-space characters at the start of the <paramref name="number"/>.
    /// </summary>
    /// <param name="number">An identification number as it was passed in</param>
    /// <returns>The number of leading white-space characters. It is the offset between an index in the trimmed
    /// number and the index in the <paramref name="number"/>.</returns>
    internal static int CountLeadingWhiteSpace(this string number) =>
        number.Length - number.TrimStart().Length;
#endif
}
