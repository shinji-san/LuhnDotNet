// ----------------------------------------------------------------------------
// <copyright file="AntisymmetricQuasiGroup.cs" company="Private">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Sebastian Walther</author>
// <date>06/09/2025 17:22:02 PM</date>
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

namespace LuhnDotNet.Algorithm.Damm;

using System;
using System.Linq;

/// <summary>
/// Represents a mathematical structure known as an antisymmetric quasigroup.
/// The antisymmetric quasigroup is often used in error detection algorithms,
/// such as the Damm algorithm, for verifying and generating check digits.
/// </summary>
/// <remarks>
/// An instance always holds a table the Damm algorithm can work with. The table it is created from must contain
/// only the values 0 to 9, each row and each column must contain every value exactly once, the diagonal must be 0,
/// and the table must be weakly totally antisymmetric: (c * x) * y differs from (c * y) * x for every c and every
/// x other than y. The instance keeps its own copy of the table. Every conversion checks and copies the table, so
/// convert a table once and reuse the instance.
/// </remarks>
public sealed class AntisymmetricQuasiGroup
{
    private const int Dimension = 10;

    /// <summary>
    /// A bit mask with one bit set for each of the values 0 to 9.
    /// </summary>
    private const uint AllValues = (1u << Dimension) - 1;

    private readonly uint[,] table;

    /// <summary>
    /// Represents an antisymmetric quasigroup used in certain error detection algorithms, such as the Damm algorithm.
    /// </summary>
    /// <param name="table">A copy of the table that represents the antisymmetric quasigroup. The instance takes
    /// ownership of it.</param>
    /// <exception cref="ArgumentException">Thrown if the provided table is not a valid antisymmetric quasigroup.</exception>
    private AntisymmetricQuasiGroup(uint[,] table)
    {
        ThrowIfNotAntisymmetricQuasiGroup(table);
        this.table = table;
    }

    /// <summary>
    /// Reads the value of a cell of a table.
    /// </summary>
    /// <param name="row">The row index of the cell.</param>
    /// <param name="column">The column index of the cell.</param>
    /// <returns>The value of the cell.</returns>
    private delegate uint Cell(int row, int column);

    /// <summary>
    /// Indexer that provides access to elements in the antisymmetric quasigroup table
    /// using integer indices.
    /// </summary>
    /// <param name="i">The row index of the table.</param>
    /// <param name="j">The column index of the table.</param>
    /// <returns>The value at the specified row and column indices in the table.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="i"/> or <paramref name="j"/> is less than 0 or
    /// greater than 9.</exception>
    public int this[int i, int j]
    {
        get
        {
            ThrowIfOutOfRange(i, nameof(i));
            ThrowIfOutOfRange(j, nameof(j));
            return (int)this.table[i, j];
        }
    }

    /// <summary>
    /// Indexer that provides access to elements in the antisymmetric quasigroup table
    /// using unsigned integer indices.
    /// </summary>
    /// <param name="i">The row index of the table.</param>
    /// <param name="j">The column index of the table.</param>
    /// <returns>The value at the specified row and column indices in the table.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="i"/> or <paramref name="j"/> is greater than 9.
    /// </exception>
    [CLSCompliant(false)]
    public uint this[uint i, uint j]
    {
        get
        {
            ThrowIfOutOfRange(i, nameof(i));
            ThrowIfOutOfRange(j, nameof(j));
            return this.table[i, j];
        }
    }

    /// <summary>
    /// Gets the value of a cell for indices the caller knows to be in the range 0 to 9.
    /// </summary>
    /// <param name="row">The row index of the cell.</param>
    /// <param name="column">The column index of the cell.</param>
    /// <returns>The value of the cell.</returns>
    /// <remarks>
    /// The Damm algorithm reads one cell for every digit and passes only validated digits and values of the table.
    /// The argument checks of the indexers would slow it down for nothing.
    /// </remarks>
    internal uint ValueAt(uint row, uint column) => this.table[row, column];

    /// <summary>
    /// Defines an implicit conversion from a two-dimensional array of unsigned integers
    /// to an instance of <see cref="AntisymmetricQuasiGroup"/>.
    /// </summary>
    /// <param name="table">A two-dimensional array of unsigned integers representing the antisymmetric quasigroup.</param>
    /// <returns>An instance of <see cref="AntisymmetricQuasiGroup"/> initialized with a copy of the provided table.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="table"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown if the provided table is not a valid 10x10 antisymmetric quasigroup matrix.</exception>
    [CLSCompliant(false)]
    public static implicit operator AntisymmetricQuasiGroup(uint[,] table)
    {
        LuhnDotNetCore.ThrowIfNull(table, nameof(table));
        ThrowIfDimensionDiffers(table.GetLength(0) == Dimension && table.GetLength(1) == Dimension, nameof(table));
        return new AntisymmetricQuasiGroup(Copy((row, column) => table[row, column]));
    }

    /// <summary>
    /// Defines an implicit conversion from a jagged array of unsigned integers
    /// to an instance of <see cref="AntisymmetricQuasiGroup"/>.
    /// </summary>
    /// <param name="table">A jagged array of unsigned integers representing the antisymmetric quasigroup.</param>
    /// <returns>An instance of <see cref="AntisymmetricQuasiGroup"/> initialized with a copy of the provided table.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="table"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown if the provided table is not a valid 10x10 antisymmetric quasigroup matrix.</exception>
    [CLSCompliant(false)]
    public static implicit operator AntisymmetricQuasiGroup(uint[][] table)
    {
        LuhnDotNetCore.ThrowIfNull(table, nameof(table));
        ThrowIfDimensionDiffers(table.Length == Dimension && table.All(row => row is not null && row.Length == Dimension), nameof(table));
        return new AntisymmetricQuasiGroup(Copy((row, column) => table[row][column]));
    }

    /// <summary>
    /// Defines an implicit conversion from a two-dimensional array of signed integers
    /// to an instance of <see cref="AntisymmetricQuasiGroup"/>.
    /// </summary>
    /// <param name="table">A two-dimensional array of signed integers representing the antisymmetric quasigroup.</param>
    /// <returns>An instance of <see cref="AntisymmetricQuasiGroup"/> initialized with a copy of the provided table.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="table"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown if the provided table is not a valid 10x10 antisymmetric quasigroup matrix.</exception>
    public static implicit operator AntisymmetricQuasiGroup(int[,] table)
    {
        LuhnDotNetCore.ThrowIfNull(table, nameof(table));
        ThrowIfDimensionDiffers(table.GetLength(0) == Dimension && table.GetLength(1) == Dimension, nameof(table));
        return new AntisymmetricQuasiGroup(Copy((row, column) => unchecked((uint)table[row, column])));
    }

    /// <summary>
    /// Defines an implicit conversion from a jagged array of integers
    /// to an instance of <see cref="AntisymmetricQuasiGroup"/>.
    /// </summary>
    /// <param name="table">A jagged array of integers representing the antisymmetric quasigroup.</param>
    /// <returns>An instance of <see cref="AntisymmetricQuasiGroup"/> initialized with a copy of the provided table.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="table"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown if the provided table is not a valid 10x10 antisymmetric quasigroup matrix.</exception>
    [CLSCompliant(false)]
    public static implicit operator AntisymmetricQuasiGroup(int[][] table)
    {
        LuhnDotNetCore.ThrowIfNull(table, nameof(table));
        ThrowIfDimensionDiffers(table.Length == Dimension && table.All(row => row is not null && row.Length == Dimension), nameof(table));
        return new AntisymmetricQuasiGroup(Copy((row, column) => unchecked((uint)table[row][column])));
    }

    /// <summary>
    /// Throws an <see cref="ArgumentOutOfRangeException"/> if the index isn't one of the ten rows or columns.
    /// </summary>
    /// <param name="index">The row or column index to check.</param>
    /// <param name="paramName">The name of the indexer parameter that holds the index.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is less than 0 or greater than 9.
    /// </exception>
    private static void ThrowIfOutOfRange(long index, string paramName)
    {
        if (index is < 0 or >= Dimension)
        {
            throw new ArgumentOutOfRangeException(
                paramName,
                index,
                $"The index must be between 0 and {Dimension - 1}.");
        }
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException"/> if the table to convert doesn't have ten rows of ten values.
    /// </summary>
    /// <param name="hasDimension"><see langword="true"/> if the table has ten rows of ten values.</param>
    /// <param name="paramName">The name of the parameter that holds the table.</param>
    /// <exception cref="ArgumentException"><paramref name="hasDimension"/> is <see langword="false"/>.</exception>
    private static void ThrowIfDimensionDiffers(bool hasDimension, string paramName)
    {
        if (!hasDimension)
        {
            throw new ArgumentException($"The antisymmetric quasigroup must be a {Dimension}x{Dimension} matrix.", paramName);
        }
    }

    /// <summary>
    /// Copies a table of ten rows of ten values.
    /// </summary>
    /// <param name="cell">Reads a cell of the table to copy.</param>
    /// <returns>The copy. A negative value of the source becomes a value greater than 9.</returns>
    private static uint[,] Copy(Cell cell)
    {
        var copy = new uint[Dimension, Dimension];
        for (int row = 0; row < Dimension; row++)
        {
            for (int column = 0; column < Dimension; column++)
            {
                copy[row, column] = cell(row, column);
            }
        }

        return copy;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException"/> if the table isn't one the Damm algorithm can work with.
    /// </summary>
    /// <param name="table">A table of ten rows of ten values.</param>
    /// <exception cref="ArgumentException">The table contains a value greater than 9, a row or a column doesn't
    /// contain every value exactly once, the diagonal isn't 0, or the table isn't weakly totally antisymmetric.
    /// </exception>
    /// <remarks>
    /// Without these properties the algorithm fails silently or late. A table of zeros makes every number valid,
    /// a value greater than 9 ends in an <see cref="IndexOutOfRangeException"/> for some numbers only, a table
    /// without the zero diagonal computes check digits that don't validate, and a table that isn't antisymmetric
    /// misses transposed digits.
    /// </remarks>
    private static void ThrowIfNotAntisymmetricQuasiGroup(uint[,] table)
    {
        for (int row = 0; row < Dimension; row++)
        {
            for (int column = 0; column < Dimension; column++)
            {
                if (table[row, column] >= Dimension)
                {
                    throw new ArgumentException(
                        $"The antisymmetric quasigroup must contain only the values 0 to 9, but the value at [{row}, {column}] isn't one of them.",
                        nameof(table));
                }
            }
        }

        for (int index = 0; index < Dimension; index++)
        {
            uint valuesInRow = 0;
            uint valuesInColumn = 0;
            for (int other = 0; other < Dimension; other++)
            {
                valuesInRow |= 1u << (int)table[index, other];
                valuesInColumn |= 1u << (int)table[other, index];
            }

            if (valuesInRow != AllValues)
            {
                throw new ArgumentException(
                    $"Each row of the antisymmetric quasigroup must contain every value from 0 to 9 exactly once, but row {index} doesn't.",
                    nameof(table));
            }

            if (valuesInColumn != AllValues)
            {
                throw new ArgumentException(
                    $"Each column of the antisymmetric quasigroup must contain every value from 0 to 9 exactly once, but column {index} doesn't.",
                    nameof(table));
            }
        }

        for (int index = 0; index < Dimension; index++)
        {
            if (table[index, index] != 0)
            {
                throw new ArgumentException(
                    $"The diagonal of the antisymmetric quasigroup must be 0, but the value at [{index}, {index}] is {table[index, index]}.",
                    nameof(table));
            }
        }

        for (uint c = 0; c < Dimension; c++)
        {
            for (uint x = 0; x < Dimension; x++)
            {
                for (uint y = x + 1; y < Dimension; y++)
                {
                    if (table[table[c, x], y] == table[table[c, y], x])
                    {
                        throw new ArgumentException(
                            $"The quasigroup must be weakly totally antisymmetric, but (c * x) * y equals (c * y) * x for c = {c}, x = {x} and y = {y}.",
                            nameof(table));
                    }
                }
            }
        }
    }
}
