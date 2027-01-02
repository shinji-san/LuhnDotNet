using LuhnDotNet.Algorithm.Damm;
using System;

namespace LuhnDotNetTest.Algorithm.Damm;

using System.Linq;
using System.Reflection;
using Xunit;

public class AntisymmetricQuasiGroupTest
{
    private static readonly int[,] IntegerQuasiGroupTable = new int[10, 10]
    {
        {0, 3, 1, 7, 5, 9, 8, 6, 4, 2},
        {7, 0, 9, 2, 1, 5, 4, 8, 6, 3},
        {4, 2, 0, 6, 8, 7, 1, 3, 5, 9},
        {1, 7, 5, 0, 9, 8, 3, 4, 2, 6},
        {6, 1, 2, 3, 0, 4, 5, 9, 7, 8},
        {3, 6, 7, 4, 2, 0, 9, 5, 8, 1},
        {5, 8, 6, 9, 7, 2, 0, 1, 3, 4},
        {8, 9, 4, 5, 3, 6, 2, 0, 1, 7},
        {9, 4, 3, 8, 6, 1, 7, 2, 0, 5},
        {2, 5, 8, 1, 4, 3, 6, 7, 9, 0}
    };

    private static  readonly uint[,] UnsignedIntegerQuasiGroupTable = new uint[10, 10]
    {
        {0, 3, 1, 7, 5, 9, 8, 6, 4, 2},
        {7, 0, 9, 2, 1, 5, 4, 8, 6, 3},
        {4, 2, 0, 6, 8, 7, 1, 3, 5, 9},
        {1, 7, 5, 0, 9, 8, 3, 4, 2, 6},
        {6, 1, 2, 3, 0, 4, 5, 9, 7, 8},
        {3, 6, 7, 4, 2, 0, 9, 5, 8, 1},
        {5, 8, 6, 9, 7, 2, 0, 1, 3, 4},
        {8, 9, 4, 5, 3, 6, 2, 0, 1, 7},
        {9, 4, 3, 8, 6, 1, 7, 2, 0, 5},
        {2, 5, 8, 1, 4, 3, 6, 7, 9, 0}
    };
    
    [Fact(DisplayName = "Constructor with valid int array creates instance")]
    public void Constructor_WithValidIntArray_ShouldCreateInstance()
    {
        // Act
        var quasiGroup = new AntisymmetricQuasiGroup(IntegerQuasiGroupTable);

        // Assert
        Assert.NotNull(quasiGroup);
        Assert.Equal(0, quasiGroup[0, 0]);
        Assert.Equal(3, quasiGroup[0, 1]);
        Assert.Equal(9, quasiGroup[9, 8]);
    }

    [Fact(DisplayName = "Constructor with valid uint array creates instance")]
    public void Constructor_WithValidUintArray_ShouldCreateInstance()
    {
        // Act
        var quasiGroup = new AntisymmetricQuasiGroup(UnsignedIntegerQuasiGroupTable);

        // Assert
        Assert.NotNull(quasiGroup);
        Assert.Equal(0u, quasiGroup[0u, 0u]);
        Assert.Equal(3u, quasiGroup[0u, 1u]);
        Assert.Equal(9u, quasiGroup[9u, 8u]);
    }

    [Fact(DisplayName = "Constructor with valid jagged int array creates instance")]
    public void Constructor_WithValidJaggedIntArray_ShouldCreateInstance()
    {
        // Arrange
        var jaggedIntTable = Enumerable
            .Range(0, 10).Select(i => Enumerable.Range(0, 10).Select(j => IntegerQuasiGroupTable[i, j]).ToArray())
            .ToArray();

        // Act
        var quasiGroup = new AntisymmetricQuasiGroup(jaggedIntTable);

        // Assert
        Assert.NotNull(quasiGroup);
        Assert.Equal(0, quasiGroup[0, 0]);
        Assert.Equal(3, quasiGroup[0, 1]);
        Assert.Equal(9, quasiGroup[9, 8]);
    }

    [Fact(DisplayName = "Constructor with valid jagged uint array creates instance")]
    public void Constructor_WithValidJaggedUintArray_ShouldCreateInstance()
    {
        // Arrange
        var jaggedUintTable = Enumerable
            .Range(0, 10).Select(i => Enumerable.Range(0, 10).Select(j => UnsignedIntegerQuasiGroupTable[i, j]).ToArray())
            .ToArray();

        // Act
        var quasiGroup = new AntisymmetricQuasiGroup(jaggedUintTable);

        // Assert
        Assert.NotNull(quasiGroup);
        Assert.Equal(0u, quasiGroup[0u, 0u]);
        Assert.Equal(3u, quasiGroup[0u, 1u]);
        Assert.Equal(9u, quasiGroup[9u, 8u]);
    }

    [Fact(DisplayName = "Constructor with invalid int array dimensions throws ArgumentException")]
    public void Constructor_WithInvalidDimensions_ShouldThrowArgumentException()
    {
        // Arrange
        var invalidTable = new int[5, 5];

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
        {
            _ = new AntisymmetricQuasiGroup(invalidTable);
        });

        Assert.Contains("must be a 10x10 matrix", exception.Message);
        Assert.Equal("table", exception.ParamName);
    }

    [Theory(DisplayName = "Constructor with invalid uint array dimensions throws ArgumentException")]
    [InlineData(5, 5)]
    [InlineData(10, 5)]
    [InlineData(5, 10)]
    public void Constructor_WithInvalidUintArrayDimensions_ShouldThrowArgumentException(int rows, int columns)
    {
        // Arrange
        var invalidTable = new uint[rows, columns];

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
        {
            _ = new AntisymmetricQuasiGroup(invalidTable);
        });

        Assert.Contains("must be a 10x10 matrix", exception.Message);
        Assert.Equal("table", exception.ParamName);
    }

    [Fact(DisplayName = "Constructor with invalid jagged int array dimensions throws ArgumentException")]
    public void Constructor_WithInvalidJaggedArrayDimensions_ShouldThrowArgumentException()
    {
        // Arrange
        var invalidJaggedTable = new int[5][];
        for (int i = 0; i < 5; i++)
        {
            invalidJaggedTable[i] = new int[5];
        }

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
        {
            _ = new AntisymmetricQuasiGroup(invalidJaggedTable);
        });

        Assert.Contains("must be a 10x10 matrix", exception.Message);
        Assert.Equal("table", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithUnevenJaggedArray_ShouldThrowArgumentException()
    {
        // Arrange
        var unevenJaggedTable = new int[10][];
        for (int i = 0; i < 10; i++)
        {
            unevenJaggedTable[i] = new int[i + 1]; // Uneven row lengths
        }

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
        {
            _ = new AntisymmetricQuasiGroup(unevenJaggedTable);
        });

        Assert.Contains("must be a 10x10 matrix", exception.Message);
        Assert.Equal("table", exception.ParamName);
    }

    [Fact(DisplayName = "Int Indexer with valid indices returns correct value")]
    public void IntIndexer_WithValidIndices_ShouldReturnCorrectValue()
    {
        // Arrange
        var quasiGroup = new AntisymmetricQuasiGroup(IntegerQuasiGroupTable);

        // Act & Assert
        Assert.Equal(0, quasiGroup[0, 0]);
        Assert.Equal(3, quasiGroup[0, 1]);
        Assert.Equal(7, quasiGroup[1, 0]);
        Assert.Equal(0, quasiGroup[9, 9]);
    }

    [Fact(DisplayName = "Uint Indexer with valid indices returns correct value")]
    public void UintIndexer_WithValidIndices_ShouldReturnCorrectValue()
    {
        // Arrange
        var quasiGroup = new AntisymmetricQuasiGroup(UnsignedIntegerQuasiGroupTable);

        // Act & Assert
        Assert.Equal(0u, quasiGroup[0u, 0u]);
        Assert.Equal(3u, quasiGroup[0u, 1u]);
        Assert.Equal(7u, quasiGroup[1u, 0u]);
        Assert.Equal(0u, quasiGroup[9u, 9u]);
    }

    [Fact(DisplayName = "Int Indexer with invalid indices throws ArgumentOutOfRangeException")]
    public void IntIndexer_WithInvalidIndices_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        var quasiGroup = new AntisymmetricQuasiGroup(IntegerQuasiGroupTable);

        // Act & Assert
        Assert.Equal("i", Assert.Throws<ArgumentOutOfRangeException>(() => quasiGroup[10, 0]).ParamName);
        Assert.Equal("j", Assert.Throws<ArgumentOutOfRangeException>(() => quasiGroup[0, 10]).ParamName);
        Assert.Equal("i", Assert.Throws<ArgumentOutOfRangeException>(() => quasiGroup[-1, 0]).ParamName);
        Assert.Equal("j", Assert.Throws<ArgumentOutOfRangeException>(() => quasiGroup[0, -1]).ParamName);
        Assert.Equal("i", Assert.Throws<ArgumentOutOfRangeException>(() => quasiGroup[int.MinValue, 0]).ParamName);
        Assert.Equal("j", Assert.Throws<ArgumentOutOfRangeException>(() => quasiGroup[0, int.MaxValue]).ParamName);
    }
    
    [Fact(DisplayName = "Uint Indexer with invalid indices throws ArgumentOutOfRangeException")]
    public void UintIndexer_WithInvalidIndices_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        var quasiGroup = new AntisymmetricQuasiGroup(IntegerQuasiGroupTable);

        // Act & Assert
        Assert.Equal("i", Assert.Throws<ArgumentOutOfRangeException>(() => quasiGroup[10u, 0u]).ParamName);
        Assert.Equal("j", Assert.Throws<ArgumentOutOfRangeException>(() => quasiGroup[0u, 10u]).ParamName);
        Assert.Equal("i", Assert.Throws<ArgumentOutOfRangeException>(() => quasiGroup[uint.MaxValue, 0u]).ParamName);
        Assert.Equal("j", Assert.Throws<ArgumentOutOfRangeException>(() => quasiGroup[0u, uint.MaxValue]).ParamName);
    }

    [Fact(DisplayName = "All values in quasi-group should be within valid range")]
    public void AllValuesInQuasiGroup_ShouldBeWithinValidRange()
    {
        // Arrange
        var quasiGroup = new AntisymmetricQuasiGroup(IntegerQuasiGroupTable);

        // Act & Assert
        Assert.True(
            Enumerable.Range(0, 10).All(i => Enumerable.Range(0, 10).All(j => quasiGroup[i, j] is >= 0 and <= 9)),
            "All values in the quasi-group should be between 0 and 9");
    }

    [Fact(DisplayName = "Constructor with a null table throws ArgumentNullException")]
    public void Constructor_WithNullTable_ShouldThrowArgumentNullException()
    {
        // Arrange
        int[,] intTable = null;
        uint[,] uintTable = null;
        int[][] jaggedIntTable = null;
        uint[][] jaggedUintTable = null;

        // Act & Assert
        Assert.Equal(
            "table",
            Assert.Throws<ArgumentNullException>(() => new AntisymmetricQuasiGroup(intTable)).ParamName);
        Assert.Equal(
            "table",
            Assert.Throws<ArgumentNullException>(() => new AntisymmetricQuasiGroup(uintTable)).ParamName);
        Assert.Equal(
            "table",
            Assert.Throws<ArgumentNullException>(() => new AntisymmetricQuasiGroup(jaggedIntTable)).ParamName);
        Assert.Equal(
            "table",
            Assert.Throws<ArgumentNullException>(() => new AntisymmetricQuasiGroup(jaggedUintTable)).ParamName);
    }

    [Fact(DisplayName = "Constructor with a jagged array with a null row throws ArgumentException")]
    public void Constructor_WithNullRow_ShouldThrowArgumentException()
    {
        // Arrange
        var jaggedTable = Enumerable
            .Range(0, 10).Select(i => Enumerable.Range(0, 10).Select(j => IntegerQuasiGroupTable[i, j]).ToArray())
            .ToArray();
        jaggedTable[4] = null;

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
        {
            _ = new AntisymmetricQuasiGroup(jaggedTable);
        });

        Assert.Contains("must be a 10x10 matrix", exception.Message);
        Assert.Equal("table", exception.ParamName);
    }

    [Theory(DisplayName = "Constructor with a table with a value outside 0 to 9 throws ArgumentException")]
    [InlineData(10)]
    [InlineData(12)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Constructor_WithValueOutOfRange_ShouldThrowArgumentException(int invalidValue)
    {
        // Arrange
        var table = ValidTable();
        table[3, 4] = invalidValue;

        // Act & Assert
        AssertRejected(table, "the value at [3, 4] isn't one of them");
    }

    [Fact(DisplayName = "Constructor with a table of zeros throws ArgumentException")]
    public void Constructor_WithTableOfZeros_ShouldThrowArgumentException()
    {
        // A table of zeros made every number a valid Damm number.
        AssertRejected(new int[10, 10], "row 0 doesn't");
    }

    [Fact(DisplayName = "Constructor with a table with a value twice in a row throws ArgumentException")]
    public void Constructor_WithValueTwiceInRow_ShouldThrowArgumentException()
    {
        // Arrange: swapping two values of a column leaves the column intact and breaks both rows.
        var table = ValidTable();
        (table[2, 5], table[7, 5]) = (table[7, 5], table[2, 5]);

        // Act & Assert
        AssertRejected(table, "row 2 doesn't");
    }

    [Fact(DisplayName = "Constructor with a table with a value twice in a column throws ArgumentException")]
    public void Constructor_WithValueTwiceInColumn_ShouldThrowArgumentException()
    {
        // Arrange: swapping two values of a row leaves the row intact and breaks both columns.
        var table = ValidTable();
        (table[5, 2], table[5, 7]) = (table[5, 7], table[5, 2]);

        // Act & Assert
        AssertRejected(table, "column 2 doesn't");
    }

    [Fact(DisplayName = "Constructor with a table without the zero diagonal throws ArgumentException")]
    public void Constructor_WithoutZeroDiagonal_ShouldThrowArgumentException()
    {
        // Arrange: swapping two rows keeps every row and column a permutation and moves the zeros off the diagonal.
        var table = ValidTable();
        for (int column = 0; column < 10; column++)
        {
            (table[1, column], table[2, column]) = (table[2, column], table[1, column]);
        }

        // Act & Assert
        AssertRejected(table, "The diagonal of the antisymmetric quasigroup must be 0, but the value at [1, 1] is 2");
    }

    [Fact(DisplayName = "Constructor with a table that isn't antisymmetric throws ArgumentException")]
    public void Constructor_WithoutAntisymmetry_ShouldThrowArgumentException()
    {
        // Arrange: subtraction modulo 10 has permutations in every row and column and a zero diagonal,
        // but (c * x) * y equals (c * y) * x whenever x and y differ by 5.
        var table = new int[10, 10];
        for (int row = 0; row < 10; row++)
        {
            for (int column = 0; column < 10; column++)
            {
                table[row, column] = (column - row + 10) % 10;
            }
        }

        // Act & Assert
        AssertRejected(table, "(c * x) * y equals (c * y) * x for c = 0, x = 0 and y = 5");
    }

    [Fact(DisplayName = "Constructor accepts another antisymmetric quasigroup than the default one")]
    public void Constructor_WithRelabelledTable_ShouldCreateInstance()
    {
        // Arrange: renaming the values 1 and 2 everywhere yields an isomorphic quasigroup. 0 keeps its name,
        // so the diagonal stays 0.
        int Rename(int value) => value switch { 1 => 2, 2 => 1, _ => value };
        var table = new int[10, 10];
        for (int row = 0; row < 10; row++)
        {
            for (int column = 0; column < 10; column++)
            {
                table[Rename(row), Rename(column)] = Rename(IntegerQuasiGroupTable[row, column]);
            }
        }

        // Act
        var quasiGroup = new AntisymmetricQuasiGroup(table);

        // Assert
        Assert.NotEqual(IntegerQuasiGroupTable[0, 1], quasiGroup[0, 1]);
        Assert.True("572".ComputeDammNumber(quasiGroup).IsValidDammNumber(quasiGroup));
    }

    [Fact(DisplayName = "Quasigroup keeps its own copy of the table")]
    public void Constructor_ShouldCopyTable()
    {
        // Arrange
        var intTable = ValidTable();
        var uintTable = (uint[,])UnsignedIntegerQuasiGroupTable.Clone();
        var quasiGroupFromInt = new AntisymmetricQuasiGroup(intTable);
        var quasiGroupFromUint = new AntisymmetricQuasiGroup(uintTable);

        // Act
        intTable[0, 1] = 9;
        uintTable[0, 1] = 9;

        // Assert
        Assert.Equal(3, quasiGroupFromInt[0, 1]);
        Assert.Equal(3, quasiGroupFromUint[0, 1]);
    }

    [Fact(DisplayName = "Quasigroup class is sealed")]
    public void AntisymmetricQuasiGroup_ShouldBeSealed()
    {
        Assert.True(typeof(AntisymmetricQuasiGroup).IsSealed);
    }

    [Fact(DisplayName = "Quasigroup has no conversion operators")]
    public void AntisymmetricQuasiGroup_ShouldHaveNoConversionOperators()
    {
        // A conversion would check and copy the table and could throw. That must not happen behind an assignment.
        var operators = typeof(AntisymmetricQuasiGroup)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(method => method.Name is "op_Implicit" or "op_Explicit");

        Assert.Empty(operators);
    }

    private static int[,] ValidTable() => (int[,])IntegerQuasiGroupTable.Clone();

    private static void AssertRejected(int[,] table, string expectedMessagePart)
    {
        var exception = Assert.Throws<ArgumentException>(() =>
        {
            _ = new AntisymmetricQuasiGroup(table);
        });

        Assert.Contains(expectedMessagePart, exception.Message);
        Assert.Equal("table", exception.ParamName);
    }
}