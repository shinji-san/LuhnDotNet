namespace LuhnDotNetTest.NetStandard;

using LuhnDotNet;
using System;
using System.Linq;
using System.Reflection;
using System.Runtime.Versioning;
using Xunit;

public class LoadedBuildTest
{
    private const string LibraryTargetFrameworkKey = "LibraryTargetFramework";
    private const string ShortNamePrefix = "netstandard";
    private const string FrameworkNamePrefix = ".NETStandard,Version=v";

    /// <summary>
    /// Every other test of this project also passes against the net10.0 or net11.0 build of the
    /// library. This test fails when the project no longer loads the netstandard build that its
    /// project file names.
    /// </summary>
    [Fact]
    public void Library_IsTheNetStandardBuildNamedInTheProjectFile()
    {
        // Arrange
        var shortName = typeof(LoadedBuildTest).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .Single(attribute => attribute.Key == LibraryTargetFrameworkKey)
            .Value;
        var expectedFrameworkName = shortName.Replace(ShortNamePrefix, FrameworkNamePrefix, StringComparison.Ordinal);

        // Act
        var frameworkName = typeof(InvalidCharacterException).Assembly
            .GetCustomAttribute<TargetFrameworkAttribute>()?
            .FrameworkName;

        // Assert
        Assert.Equal(expectedFrameworkName, frameworkName);
    }
}
