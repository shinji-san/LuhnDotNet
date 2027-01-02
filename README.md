# LuhnDotNet
![LuhnDotNet Logo](https://raw.githubusercontent.com/shinji-san/LuhnDotNet/main/images/social-media-preview.png)

A C# implementation of the Luhn algorithm and other check digit algorithms, which can be used to validate identification numbers like credit card numbers, International Securities Identification Numbers (ISINs), ISBN, PZN and more.

The Luhn algorithm is a checksum formula used to validate identification numbers like credit card numbers. It works by doubling every second digit from the right, summing all the digits, and checking if the total is a multiple of 10. It's widely used and is specified in ISO/IEC 7812-1.

The Damm algorithm is a checksum formula that computes the check digit with a table instead of weights. It detects every single wrong digit and every swap of two adjacent digits. The check digit is always one of the digits 0 to 9.

The Modulo 11 algorithm with ascending weights is another checksum formula used to validate identification numbers like PZN (Pharmazentralnummer) and ISBN-10. It works by multiplying each digit by a weight, summing the results, and calculating the check digit based on the modulo 11 of the sum.

# Build & Test Status Of Default Branch
| Status | Solution | Project Format | .NET Version |
|---|---|---|---|
| [![Build status](https://github.com/shinji-san/LuhnDotNet/actions/workflows/dotnetall.yml/badge.svg?branch=main)](https://github.com/shinji-san/LuhnDotNet/actions/workflows/dotnetall.yml) | `LuhnDotNet.slnx` | SDK | Standard 2.0, Standard 2.1, FX 4.7.2, FX 4.8, FX 4.8.1, .NET 10, .NET 11 |

# NuGet
## Supported Target Frameworks
| Build And Test Status | NuGet Version | Git Tag | Target Frameworks |
|---|---|---|---|
| [![LuhnDotNet - NuGet Publishing](https://github.com/shinji-san/LuhnDotNet/actions/workflows/publishing.yml/badge.svg)](https://github.com/shinji-san/LuhnDotNet/actions/workflows/publishing.yml) | [![NuGet Version](https://img.shields.io/nuget/v/LuhnDotNet)](https://www.nuget.org/packages/LuhnDotNet) | [![Tag](https://img.shields.io/badge/LuhnDotNet-2.0.1-green.svg?logo=github&logoColor=959da5&color=2ebb4e&labelColor=2b3137)](https://github.com/shinji-san/LuhnDotNet/tree/v2.0.1) | .NET 10, .NET 11, Standard 2.0, Standard 2.1, FX 4.7.2, FX 4.8, FX 4.8.1 |

## Install LuhnDotNet package

1. Open a console and switch to the directory, containing your project file.

2. Use the following command to install version 2.0.1 of the LuhnDotNet package:

    ```dotnetcli
    dotnet add package LuhnDotNet -v 2.0.1 -f <FRAMEWORK>
    ```

3. After the completion of the command, look at the project file to make sure that the package is successfully installed.

   You can open the `.csproj` file to see the added package reference:

    ```xml
    <ItemGroup>
      <PackageReference Include="LuhnDotNet" Version="2.0.1" />
    </ItemGroup>
    ```
## Remove LuhnDotNet package

1. Open a console and switch to the directory, containing your project file.

2. Use the following command to remove the LuhnDotNet package:

    ```dotnetcli
    dotnet remove package LuhnDotNet
    ```

3. After the completion of the command, look at the project file to make sure that the package is successfuly removed.

   You can open the `.csproj` file to check the deleted package reference.

# API Documentation
You can find the API documentation [here](https://sebastian-walther.de/LuhnDotNet/api/LuhnDotNet.html).

# Usage
| Identification Number                                   | Check Digit Algorithm            |
|---------------------------------------------------------|----------------------------------|
| Credit Card Number                                      | Luhn                             |
| International Securities Identification Number (ISIN)   | Luhn                             |
| Deutsche Bahn AG (DB) locomotive number                 | Luhn                             |
| UIC identification marking for tractive stock           | Luhn                             |
| New Format for Singapore IP Application Numbers at IPOS | Damm                             |
| German Pharmazentralnummer (PZN)                        | Modulo 11 with ascending weights |
| Austrian Pharmazentralnummer (PZN)                      | Modulo 11 with ascending weights |
| ISBN-10                                                 | Modulo 11 with ascending weights |

## Luhn Algorithm

### Compute the Luhn check digit
```csharp
using System;
using System.Collections.Generic;
using LuhnDotNet;
using LuhnDotNet.Algorithm.Luhn;

namespace Example1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var checkDigit = "37828224631000".ComputeLuhnCheckDigit();
            //// Must be 5
            Console.WriteLine(checkDigit);
        }
    }
}
```

### Compute the Luhn number
```csharp
using System;
using System.Collections.Generic;
using LuhnDotNet;
using LuhnDotNet.Algorithm.Luhn;

namespace Example2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var luhnNumber = "37828224631000".ComputeLuhnNumber();
            //// Must be 378282246310005
            Console.WriteLine(luhnNumber);
        }
    }
}
```

### Validate Luhn number
```csharp
using System;
using System.Collections.Generic;
using LuhnDotNet;
using LuhnDotNet.Algorithm.Luhn;

namespace Example3
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var isValid = "378282246310005".IsValidLuhnNumber();
            //// Must be 'true'
            Console.WriteLine(isValid);
        }
    }
}
```

### Validate number and corresponding Luhn check digit
```csharp
using System;
using System.Collections.Generic;
using LuhnDotNet;
using LuhnDotNet.Algorithm.Luhn;

namespace Example4
{
    public class Program
    {
        public static void Main(string[] args)
        {
            char checkDigit = '5';
            var isValid = checkDigit.IsValidLuhnCheckDigit("37828224631000");
            //// Must be 'true'
            Console.WriteLine(isValid);
        }
    }
}
```

## Damm Algorithm
The Damm algorithm looks up every digit of a number in a table. The table is a weakly totally antisymmetric quasigroup of order 10. A number with its check digit is valid if the lookup ends with 0.

Every Damm method has an overload with an `AntisymmetricQuasiGroup` parameter for a table of your own. The other overloads use a default table.

### Compute the Damm check digit
```csharp
using System;
using LuhnDotNet.Algorithm.Damm;

namespace Example5
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var checkDigit = "572".ComputeDammCheckDigit();
            //// Must be 4
            Console.WriteLine(checkDigit);
        }
    }
}
```

### Compute the Damm number
```csharp
using System;
using LuhnDotNet.Algorithm.Damm;

namespace Example6
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var dammNumber = "572".ComputeDammNumber();
            //// Must be 5724
            Console.WriteLine(dammNumber);
        }
    }
}
```

### Validate Damm number
```csharp
using System;
using LuhnDotNet.Algorithm.Damm;

namespace Example7
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var isValid = "5724".IsValidDammNumber();
            //// Must be 'true'
            Console.WriteLine(isValid);
        }
    }
}
```

### Validate number and corresponding Damm check digit
```csharp
using System;
using LuhnDotNet.Algorithm.Damm;

namespace Example8
{
    public class Program
    {
        public static void Main(string[] args)
        {
            char checkDigit = '4';
            var isValid = checkDigit.IsValidDammCheckDigit("572");
            //// Must be 'true'
            Console.WriteLine(isValid);
        }
    }
}
```

### Compute the Damm check digit with a table of your own
The following example creates an `AntisymmetricQuasiGroup` from a table and computes a check digit with it. The constructor checks and copies the table. Create the instance once and use it for every call.

```csharp
using System;
using LuhnDotNet.Algorithm.Damm;

namespace Example9
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var quasiGroup = new AntisymmetricQuasiGroup(new[,]
            {
                { 0, 2, 3, 7, 5, 9, 8, 6, 4, 1 },
                { 4, 0, 1, 6, 8, 7, 2, 3, 5, 9 },
                { 7, 9, 0, 1, 2, 5, 4, 8, 6, 3 },
                { 2, 5, 7, 0, 9, 8, 3, 4, 1, 6 },
                { 6, 1, 2, 3, 0, 4, 5, 9, 7, 8 },
                { 3, 7, 6, 4, 1, 0, 9, 5, 8, 2 },
                { 5, 6, 8, 9, 7, 1, 0, 2, 3, 4 },
                { 8, 4, 9, 5, 3, 6, 1, 0, 2, 7 },
                { 9, 3, 4, 8, 6, 2, 7, 1, 0, 5 },
                { 1, 8, 5, 2, 4, 3, 6, 7, 9, 0 },
            });
            var checkDigit = "572".ComputeDammCheckDigit(quasiGroup);
            //// Must be 9
            Console.WriteLine(checkDigit);
        }
    }
}
```

## Modulo 11 Algorithm with ascending weights
This implementation uses sum modulo 11 as a direct remainder and can't be used for ISSN.

The weight of a digit is its position in the number. A digit at a position that is a multiple of 11 does not change the check digit, so the check digit protects every digit only for numbers of up to 10 digits plus the check digit, such as PZN and ISBN-10.

A remainder of 10 gives the check digit `X`. The validation methods also accept a lower case `x`; the computation methods always return `X`.

### Compute the Modulo 11 check digit
```csharp
using System;
using LuhnDotNet;
using LuhnDotNet.Algorithm.Mod11AscendingWeights;

namespace Example10
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var checkDigit = "809027341".ComputeMod11CheckDigit();
            //// Must be 6
            Console.WriteLine(checkDigit);
        }
    }
}
```

### Compute the Modulo 11 number
```csharp
using System;
using System.Collections.Generic;
using LuhnDotNet;
using LuhnDotNet.Algorithm.Mod11AscendingWeights;

namespace Example11
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var mod11Number = "809027341".ComputeMod11Number();
            //// Must be 8090273416
            Console.WriteLine(mod11Number);
        }
    }
}
```

### Validate Modulo 11 number
```csharp
using System;
using System.Collections.Generic;
using LuhnDotNet;
using LuhnDotNet.Algorithm.Mod11AscendingWeights;

namespace Example12
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var isValid = "8090273416".IsValidMod11Number();
            //// Must be 'true'
            Console.WriteLine(isValid);
        }
    }
}
```

### Validate number and corresponding Modulo 11 check digit
```csharp
using System;
using System.Collections.Generic;
using LuhnDotNet;
using LuhnDotNet.Algorithm.Mod11AscendingWeights;

namespace Example13
{
    public class Program
    {
        public static void Main(string[] args)
        {
            char checkDigit = '6';
            var isValid = checkDigit.IsValidMod11CheckDigit("809027341");
            //// Must be 'true'
            Console.WriteLine(isValid);
        }
    }
}
```

## Identification Numbers
The following examples apply the Luhn algorithm and the Modulo 11 algorithm to identification numbers.

### Validate ISIN with LuhnDotNet and AlphaNumericToNumeric

The `LuhnDotNet` library can be used in combination with the `AlphaNumericToNumeric` method to validate an International Securities Identification Number (ISIN). An ISIN uniquely identifies a security, such as stocks, bonds or derivatives. It is a 12-character alphanumeric code.

The `AlphaNumericToNumeric` method is used to convert the alphanumeric ISIN to a numeric string, where each letter in the input string is replaced by its decimal ASCII value minus 55. This numeric string can then be validated using the `IsValidLuhnNumber` method.

Here is an example of how to use these methods to validate an ISIN:

```csharp
using System;
using LuhnDotNet;
using LuhnDotNet.Algorithm.Luhn;
using LuhnDotNet.Extensions;

namespace Example14
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string isin = "US0378331005";
            bool isValid = isin.AlphaNumericToNumeric().IsValidLuhnNumber();
            Console.WriteLine($"The ISIN {isin} is valid: {isValid}");
        }
    }
}
```

### Compute ISIN Check Digit with LuhnDotNet and AlphaNumericToNumeric

The `LuhnDotNet` library provides the `ComputeLuhnCheckDigit` method which can be used to compute the check digit of a numeric string according to the Luhn algorithm. When dealing with an International Securities Identification Number (ISIN), which is a 12-character alphanumeric code, we first need to convert the alphanumeric ISIN to a numeric string. This can be achieved using the `AlphaNumericToNumeric` method.

Here is an example of how to compute the check digit of an ISIN:

```csharp
using System;
using LuhnDotNet;
using LuhnDotNet.Algorithm.Luhn;
using LuhnDotNet.Extensions;

namespace Example15
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string isinWithoutCheckDigit = "US037833100";
            char checkDigit = isinWithoutCheckDigit.AlphaNumericToNumeric().ComputeLuhnCheckDigit();
            Console.WriteLine($"The check digit for ISIN {isinWithoutCheckDigit} is: {checkDigit}");
        }
    }
}
```

### Compute credit card number with LuhnDotNet
The `LuhnDotNet` library can be used to compute the check digit of a credit card number. The check digit is the last digit of the credit card number, which is used to validate the number according to the Luhn algorithm.

```csharp
using System;
using LuhnDotNet;
using LuhnDotNet.Algorithm.Luhn;
using LuhnDotNet.Extensions;

namespace Example16
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string creditCardNumberWithoutCheckDigit = "4417 1234 5678 911".RemoveSeparators();
            char checkDigit = creditCardNumberWithoutCheckDigit.ComputeLuhnCheckDigit();
            Console.WriteLine($"The check digit for credit card number {creditCardNumberWithoutCheckDigit} is: {checkDigit}");
        }
    }
}
```

### Validate credit card number with LuhnDotNet
The `LuhnDotNet` library can be used to validate a credit card number according to the Luhn algorithm. The `IsValidLuhnNumber` method returns `true` if the credit card number is valid, and `false` otherwise.

```csharp
using System;
using LuhnDotNet;
using LuhnDotNet.Algorithm.Luhn;
using LuhnDotNet.Extensions;

namespace Example17
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string creditCardNumber = "4417 1234 5678 9113".RemoveSeparators();
            bool isValid = creditCardNumber.IsValidLuhnNumber();
            Console.WriteLine($"The credit card number {creditCardNumber} is valid: {isValid}");
        }
    }
}
```

### Validate PZN with Modulo 11
The `LuhnDotNet` library can also be used to validate a Pharmazentralnummer (PZN), which is a unique identifier for pharmaceuticals in Germany. The PZN is a 8-digit number, and the last digit is a check digit calculated using the Modulo 11 algorithm.

The check digit of a PZN is always a digit. If the remainder is 10, the IFA does not use the digit sequence as a PZN (see [Check Digit Calculations of PZN, PPN and Basic UDI-DI](https://www.ifaffm.de/mandanten/1/documents/04_ifa_coding_system/IFA-Info_Check_Digit_Calculations_PZN_PPN_UDI_EN.pdf)). The algorithm writes that remainder as `X`, so `IsValidMod11Number` also returns `true` for a number such as `0000003X`. To validate a PZN, also check that it has eight characters and that the last one is a digit.

Here is an example of how to validate a PZN using the `LuhnDotNet` library:

```csharp
using System;
using LuhnDotNet;
using LuhnDotNet.Algorithm.Mod11AscendingWeights;

namespace Example18
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string pzn = "06789572";
            bool isValid = pzn.IsValidMod11Number();
            Console.WriteLine($"The German PZN {pzn} is valid: {isValid}");
        }
    }
}
```
The `LuhnDotNet` library can also be used to validate an Austrian Pharmazentralnummer (PZN), which is a unique identifier for pharmaceuticals in Austria. The PZN is a 7-digit number, with the last digit being a check digit calculated using the Modulo 11 algorithm.
Add a leading zero to the PZN to make it an 8-digit number, as the Mod11 algorithm expects an 8-digit input. The last digit is the check digit, which is calculated using the Modulo 11 algorithm.
Here is an example of how to validate an Austrian PZN using the `LuhnDotNet` library:

```csharp
using System;
using LuhnDotNet;
using LuhnDotNet.Algorithm.Mod11AscendingWeights;
    
namespace Example19
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string pzn = "0" + "3855587";
            bool isValid = pzn.IsValidMod11Number();
            Console.WriteLine($"The Austrian PZN {pzn} is valid: {isValid}");
        }
    }
}
```

### Compute PZN Check Digit with Modulo 11
The `LuhnDotNet` library can be used to compute the check digit of a Pharmazentralnummer (PZN) using the Modulo 11 algorithm. The PZN is a unique identifier for pharmaceuticals in Germany and Austria, and the last digit is a check digit calculated using the Modulo 11 algorithm.

If the result is `X`, the remainder is 10. The IFA does not use such a digit sequence as a PZN.

Here is an example of how to compute the check digit of a PZN using the `LuhnDotNet` library:

```csharp
using System;
using LuhnDotNet;
using LuhnDotNet.Algorithm.Mod11AscendingWeights;

namespace Example20
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string pznWithoutCheckDigit = "0678957";
            char checkDigit = pznWithoutCheckDigit.ComputeMod11CheckDigit();
            //// Must be 2
            Console.WriteLine($"The check digit for PZN {pznWithoutCheckDigit} is: {checkDigit}");
        }
    }
}
```

### Compute PZN Number with Modulo 11
The `LuhnDotNet` library can be used to compute the complete Pharmazentralnummer (PZN) using the Modulo 11 algorithm. The PZN is a unique identifier for pharmaceuticals in Germany and Austria, and the last digit is a check digit calculated using the Modulo 11 algorithm.

If the computed number ends in `X`, the remainder is 10. The IFA does not use such a digit sequence as a PZN.

Here is an example of how to compute the complete PZN using the `LuhnDotNet` library:

```csharp
using System;
using LuhnDotNet;
using LuhnDotNet.Algorithm.Mod11AscendingWeights;

namespace Example21
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string pznWithoutCheckDigit = "0678957";
            string pznWithCheckDigit = pznWithoutCheckDigit.ComputeMod11Number();
            //// Must be 06789572
            Console.WriteLine($"The complete PZN for {pznWithoutCheckDigit} is: {pznWithCheckDigit}");
        }
    }
}
```

### ISBN-10 Check Digit Calculation with Modulo 11
The `LuhnDotNet` library can be used to compute the check digit of an ISBN-10 number using the Modulo 11 algorithm. The ISBN-10 is a 10-digit number, and the last digit is a check digit calculated using the Modulo 11 algorithm.
Here is an example of how to compute the check digit of an ISBN-10 number using the `LuhnDotNet` library:

```csharp
using System;
using LuhnDotNet;
using LuhnDotNet.Algorithm.Mod11AscendingWeights;
using LuhnDotNet.Extensions;

namespace Example22
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string isbnWithoutCheckDigit = "3-598-21508";
            char checkDigit = isbnWithoutCheckDigit.RemoveSeparators().ComputeMod11CheckDigit();
            //// Must be 8
            Console.WriteLine($"The check digit for ISBN-10 {isbnWithoutCheckDigit} is: {checkDigit}");
        }
    }
}
```

### ISBN-10 Number Calculation with Modulo 11
The `LuhnDotNet` library can be used to compute the complete ISBN-10 number using the Modulo 11 algorithm. The ISBN-10 is a 10-digit number, and the last digit is a check digit calculated using the Modulo 11 algorithm.
Here is an example of how to compute the complete ISBN-10 number using the `LuhnDotNet` library:

```csharp
using System;
using LuhnDotNet;
using LuhnDotNet.Algorithm.Mod11AscendingWeights;
using LuhnDotNet.Extensions;

namespace Example23
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string isbnWithoutCheckDigit = "3-598-21508";
            string isbnWithCheckDigit = isbnWithoutCheckDigit.RemoveSeparators().ComputeMod11Number();
            //// Must be 3598215088
            Console.WriteLine($"The complete ISBN-10 for {isbnWithoutCheckDigit} is: {isbnWithCheckDigit}");
        }
    }
}
```

### ISBN-10 Validation with Modulo 11
The `LuhnDotNet` library can be used to validate an ISBN-10 number using the Modulo 11 algorithm. The ISBN-10 is a 10-digit number, and the last digit is a check digit calculated using the Modulo 11 algorithm.
Here is an example of how to validate an ISBN-10 number using the `LuhnDotNet` library:

```csharp
using System;
using LuhnDotNet;
using LuhnDotNet.Algorithm.Mod11AscendingWeights;
using LuhnDotNet.Extensions;

namespace Example24
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string isbn = "3-598-21508-8";
            bool isValid = isbn.RemoveSeparators().IsValidMod11Number();
            Console.WriteLine($"The ISBN-10 {isbn} is valid: {isValid}");
        }
    }
}
```

## Exceptions
The methods throw an exception if an argument is not valid. A validation method returns `false` only if the check digit is wrong.

| Argument | Exception |
|---|---|
| `null` | `ArgumentNullException` |
| A number that is empty or consists only of white-space characters | `InvalidCharacterException` |
| A number or a check digit with a character other than the digits `0` to `9`. The Modulo 11 validation methods also accept the check digit `X` or `x`. | `InvalidCharacterException` |
| `AlphaNumericToNumeric`: text that is empty or contains a character that is not an ASCII letter or digit | `InvalidCharacterException` |
| `RemoveSeparators`: text that is empty or consists only of separators and white-space characters | `InvalidCharacterException` |
| A table that is not valid for the Damm algorithm | `ArgumentException` |
| An index of an `AntisymmetricQuasiGroup` that is less than 0 or greater than 9 | `ArgumentOutOfRangeException` |

`InvalidCharacterException` derives from `ArgumentException`, like the other exceptions of the table. Its message names the code point and the index of the invalid character, never the number.

The methods ignore white-space characters before and after a number. A white-space character or a separator inside a number is an invalid character. Remove separators with `RemoveSeparators` before you call a method.

The following example catches the exception for a credit card number with spaces:

```csharp
using System;
using LuhnDotNet;
using LuhnDotNet.Algorithm.Luhn;

namespace Example25
{
    public class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                var isValid = "4417 1234 5678 9113".IsValidLuhnNumber();
                Console.WriteLine(isValid);
            }
            catch (InvalidCharacterException exception)
            {
                //// The message names the space: U+0020 at index 4
                Console.WriteLine(exception.Message);
            }
        }
    }
}
```

The package has `ReadOnlySpan<char>` overloads for .NET 10 and .NET 11. A `ReadOnlySpan<char>` cannot be `null`: a `null` string converts to an empty span. The `ReadOnlySpan<char>` overloads throw an `InvalidCharacterException` for it.

# CLI building instructions
For the following instructions, please make sure that you are connected to the internet. If necessary, NuGet will try to restore the [xUnit](https://xunit.net/) packages.
The build requires the .NET SDK that `global.json` names. The tests with `--framework net10.0` also require the .NET 10 runtime.
## Using dotnet to build for .NET 10, .NET 11 and .NET FX 4.x
Use one of the following solutions with `dotnet` to build [LuhnDotNet](#luhndotnet):
* `LuhnDotNet.slnx` (all, [see table](#build--test-status-of-default-branch))


The syntax is:
```dotnetcli
dotnet restore LuhnDotNet.slnx
dotnet build -c {Debug|Release} LuhnDotNet.slnx
dotnet test -c {Debug|Release} --framework {net10.0|net11.0} LuhnDotNet.slnx
```

### Restore NuGet packages

```dotnetcli
dotnet restore LuhnDotNet.slnx
```

The instructions below are examples, which operate on the `LuhnDotNet.slnx`.
### Build Debug configuration

```dotnetcli
dotnet build -c Debug --no-restore LuhnDotNet.slnx
```

### Build Release configuration

```dotnetcli
dotnet build -c Release --no-restore LuhnDotNet.slnx
```

### Test Debug configuration

Name the framework. Without `--framework`, `dotnet test` also starts the tests for .NET Framework. The .NET SDK runs those tests on Windows only.

```dotnetcli
dotnet test -c Debug --no-restore --no-build --framework net10.0 LuhnDotNet.slnx
dotnet test -c Debug --no-restore --no-build --framework net11.0 LuhnDotNet.slnx
```

### Test Release configuration

```dotnetcli
dotnet test -c Release --no-restore --no-build --framework net10.0 LuhnDotNet.slnx
dotnet test -c Release --no-restore --no-build --framework net11.0 LuhnDotNet.slnx
```

### Test .NET Framework on Windows

Of the test projects, only `tests/LuhnDotNetTest.csproj` targets .NET Framework.

```dotnetcli
dotnet test -c Release --no-restore --no-build --framework net472 tests/LuhnDotNetTest.csproj
dotnet test -c Release --no-restore --no-build --framework net48 tests/LuhnDotNetTest.csproj
dotnet test -c Release --no-restore --no-build --framework net481 tests/LuhnDotNetTest.csproj
```
