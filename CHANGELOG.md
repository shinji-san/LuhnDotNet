# Changelog
All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- Target frameworks `net10.0` and `net11.0`.
- Target framework `net481`.
- Public constructors of `AntisymmetricQuasiGroup` for a table of the type `int[,]`, `uint[,]`, `int[][]` or
  `uint[][]`.
- The `net10.0` and `net11.0` builds are marked as compatible with trimming and native AOT.

### Changed
- **Breaking:** An `AntisymmetricQuasiGroup` only accepts a table the Damm algorithm can work with: it contains only
  the values 0 to 9, every row and every column contains each value exactly once, the diagonal is 0, and the table
  is weakly totally antisymmetric. Otherwise the constructor throws an `ArgumentException`. Only the size was
  checked before: a table of zeros made every number valid, and a wrong value ended in an
  `IndexOutOfRangeException` or an `ArgumentOutOfRangeException` for some numbers only.
- `AntisymmetricQuasiGroup` keeps its own copy of the table. Changing a `uint[,]` array afterwards no longer changes
  the check digits. The class is sealed.
- **Breaking:** The indexers of `AntisymmetricQuasiGroup` throw an `ArgumentOutOfRangeException` for an index
  outside the range 0 to 9. They threw an `IndexOutOfRangeException` before, which the .NET design guidelines
  reserve for the runtime.
- **Breaking:** The `string` overloads of the Luhn, Damm and Mod 11 methods throw an `ArgumentNullException` for a
  number that is `null`, as the .NET design guidelines ask for. Most of them threw an `InvalidCharacterException`
  before. On `netstandard2.0`, `netstandard2.1` and .NET Framework, `IsValidLuhnCheckDigit` and `IsValidMod11Number`
  threw a `NullReferenceException`, and `'0'.IsValidMod11CheckDigit(null)` returned `true`. Code that catches
  `ArgumentException` keeps working, because both exceptions derive from it.
- **Breaking:** `AlphaNumericToNumeric` and `RemoveSeparators` throw an `InvalidCharacterException` for empty input
  and keep the `ArgumentNullException` for `null`. They threw an `ArgumentNullException` for empty input too, and
  the `string` overloads also for white space.
- **Breaking:** `RemoveSeparators` throws an `InvalidCharacterException` if the identifier consists only of
  separators and white space, so that nothing remains of it. `"---".RemoveSeparators()` returned an empty string
  before, and the `ReadOnlySpan<char>` overload also for white space.
- The assembly version names only the major version: it is `3.0.0.0` for every 3.x release. It used to change with
  every release, so an application on .NET Framework that got the strong-named assembly in two versions through its
  dependencies needed a binding redirect. The file version and the informational version still carry the full
  version.
- `IsValidMod11Number` and `IsValidMod11CheckDigit` accept a lower case `x` as the check digit and treat it like
  `X`. They threw an `InvalidCharacterException` before, so an ISBN-10 such as `0-8044-2957-x` had to be upper-cased
  first. `ComputeMod11CheckDigit` and `ComputeMod11Number` still return `X`.

### Removed
- **Breaking:** Target frameworks `net8.0` and `net9.0`, which reached end of support on 2026-11-10. Projects on
  .NET 8 or .NET 9 now resolve the `netstandard2.1` asset, which has no `ReadOnlySpan<char>` overloads. Move to
  .NET 10 or later, or use the `string` overloads.
- Target frameworks `net462`, `net47` and `net471`. Projects on .NET Framework 4.6.2 to 4.7.1 now resolve the
  `netstandard2.0` asset, which behaves as before.
- **Breaking:** The implicit conversions of an array to an `AntisymmetricQuasiGroup`. Create the instance with a
  constructor instead: `new AntisymmetricQuasiGroup(table)`. A conversion that checks and copies the table can
  throw, which the .NET design guidelines rule out for an implicit conversion. Code that passed the array to every
  call also paid for the check on every call; create the instance once and reuse it.
- **Breaking:** The class `UintExtension` is no longer public. It never had a public member.
- **Breaking:** The class `CharExtensions` and its method `ThrowIfNotDigit` are no longer public. The method is a
  guard of the validators, not a check digit function, and it showed up on every `char` for code that imports
  `LuhnDotNet.Extensions`. Check a character with `c is >= '0' and <= '9'` instead.

### Fixed
- `AlphaNumericToNumeric` (`string` and `ReadOnlySpan<char>`) no longer depends on the current culture. Under
  cultures such as `tr-TR` or `az-Latn-AZ` a lower case `i` was upper-cased to `İ` (U+0130), which made a valid
  identifier such as the ISIN `ie00b4bnmy34` fail validation, or threw an `IndexOutOfRangeException`.
- `AlphaNumericToNumeric` now throws an `InvalidCharacterException` for letters and digits outside the ASCII range
  (e.g. `Ä`, `ß`, Cyrillic letters, Arabic-Indic or fullwidth digits). Previously such characters were silently
  converted to meaningless numbers, passed through unchanged, or caused an `IndexOutOfRangeException`,
  depending on the target framework.
- Decimal digits outside the ASCII range (e.g. Arabic-Indic or fullwidth digits) are no longer accepted as digits.
  `IsValidLuhnCheckDigit`, `IsValidMod11Number` and `IsValidMod11CheckDigit` returned `true` for such a character
  whenever its code point was congruent to the correct check digit, e.g. `'\u0669'.IsValidLuhnCheckDigit("7992739871")`.
  On `netstandard2.0`, `netstandard2.1` and .NET Framework the whole Luhn and Mod 11 API silently computed with these
  characters, and the Damm API threw an `IndexOutOfRangeException`. All methods now throw an
  `InvalidCharacterException` on every target framework.
- `IsValidMod11Number` threw an `ArgumentOutOfRangeException` for empty or white-space input. It now throws an
  `InvalidCharacterException`, like the Luhn and Damm validators.
- `IsValidMod11Number` and `IsValidMod11CheckDigit` now require at least one digit in front of the check digit on
  every target framework and throw an `InvalidCharacterException` otherwise. On `netstandard2.0`, `netstandard2.1`
  and .NET Framework a single character was accepted: `"0".IsValidMod11Number()` and
  `'0'.IsValidMod11CheckDigit("")` returned `true`.
- `IsValidMod11CheckDigit` now ignores white space around the number, like `IsValidLuhnCheckDigit` and
  `IsValidDammCheckDigit`. Trailing white space used to cause an `InvalidCharacterException`.
- `IsValidLuhnCheckDigit` now throws an `InvalidCharacterException` on every target framework if the number is
  empty or white space. On `netstandard2.0`, `netstandard2.1` and .NET Framework it validated the check digit
  alone: `'0'.IsValidLuhnCheckDigit("")` returned `true`.
- The `ParamName` of the `InvalidCharacterException` for an invalid number is now the name of the parameter of the
  called method. It was always `number`, also where the parameter is named `luhnNumber`, `dammNumber` or
  `numberWithCheckDigit`.
- The message for an invalid Mod 11 check digit had its words in the wrong order: `The check A digit must be a
  digit (0-9) or 'X'.` It now reads `The check digit 'A' must be a digit (0-9), 'X' or 'x'.`
- The XML documentation of `IsValidLuhnCheckDigit` and `IsValidDammCheckDigit` named an
  `ArgumentOutOfRangeException` for an invalid check digit, and four Damm methods named an `ArgumentException` for
  the quasigroup that they cannot throw. The methods throw an `InvalidCharacterException` for the check digit. The
  documentation of the Luhn, Damm and Mod 11 methods now also lists `null`, empty and white-space input and says
  that white space around a number is ignored.
- Creating an `AntisymmetricQuasiGroup` from `null` throws an `ArgumentNullException` instead of a
  `NullReferenceException`.
- Passing `null` as `antisymmetricQuasiGroup` to a Damm method throws an `ArgumentNullException` instead of a
  `NullReferenceException`.
- Seven of the README examples did not compile: the ones that call `AlphaNumericToNumeric` or `RemoveSeparators`
  lacked `using LuhnDotNet.Extensions;`.
- `ComputeMod11CheckDigit`, `ComputeMod11Number`, `IsValidMod11Number` and `IsValidMod11CheckDigit` could return a
  wrong result for numbers of 30,894 or more digits, because the weighted sum overflowed 32 bits. For 30,894
  nines the check digit was `9` instead of `2`.

### Security
- Exception messages no longer contain the number that was passed in. A mistyped card number ended up in every log
  that records exceptions: `"4539 1488 0343 646O".IsValidLuhnNumber()` threw `The string '4539 1488 0343 646O' is
  not a number!`. The message now names the code point and the position of the first invalid character instead:
  `The character U+0020 at index 4 is not one of the digits '0' to '9'.`

## [2.0.1] - 2025-06-22

### Changed
- Moved `ToUnsignedIntegerDigit` method from `LuhnDotNetCore` to `CharExtensions` class.
- Optimized `IsDigits` method in `ReadOnlySpanExtensions` class.
- Optimized `ComputeNumberWithCheckDigit` method in `ReadOnlySpanExtensions` class.
- Renamed `CreateNumberWithCheckDigit` method to `CreateNumberWithCheckDigitAndValidate` in `ReadOnlySpanExtensions` class.

### Fixed
- Fixed StackOverflowException in validation methods when the input is too long.
- Fixed .NET Standard 2.0 issues with Damm algorithm and Mod11 Ascending Weights algorithm implementations.

## [2.0.0] - 2025-06-19
### Added
- Added internal `LuhnAlgorithm` class to encapsulate Luhn algorithm related methods.
- Added public `LuhnCalculator` class to encapsulate Luhn calculation methods.
- Added public `LuhnValidator` class to encapsulate Luhn validation methods.
- Added `StringExtensions` and `ReadOnlySpanExtensions` classes to encapsulate string and ReadOnlySpan related methods.
- Added `LuhnAlgorithm.ComputeLuhnCheckDigit` method to compute the Luhn check digit.
- Added `LuhnAlgorithm.ComputeLuhnNumber` method to compute the Luhn number.
- Added `LuhnValidator.IsValidLuhnCheckDigit` method to validate a check digit with Luhn algorithm.
- Added `LuhnValidator.IsValidLuhnNumber` method to validate a number with Luhn algorithm.
- Added overloads of `LuhnValidator.IsValidLuhnCheckDigit` and `LuhnValidator.IsValidLuhnNumber` methods to accept a `ReadOnlySpan<char>` as input.
- Added internal `Mod11AscendingWeightsAlgorithm` class to encapsulate Mod11 algorithm related methods.
- Added public `Mod11AscendingWeightsCalculator` class to encapsulate Mod11 calculation methods.
- Added public `Mod11AscendingWeightsValidator` class to encapsulate Mod11 validation methods.
- Added `Mod11AscendingWeightsCalculator.ComputeMod11CheckDigit` method to compute the Mod11 check digit.
- Added `Mod11AscendingWeightsCalculator.ComputeMod11Number` method to compute the Mod11 number.
- Added overloads of `Mod11AscendingWeightsCalculator.ComputeMod11CheckDigit` and `Mod11AscendingWeightsCalculator.ComputeMod11Number` methods to accept a `ReadOnlySpan<char>` as input.
- Added `Mod11AscendingWeightsValidator.IsValidMod11CheckDigit` method to validate a check digit with Mod11 algorithm.
- Added `Mod11AscendingWeightsValidator.IsValidMod11Number` method to validate a number with Mod11 algorithm.
- Added overloads of `Mod11AscendingWeightsValidator.IsValidMod11CheckDigit` and `Mod11AscendingWeightsValidator.IsValidMod11Number` methods to accept a `ReadOnlySpan<char>` as input.
- Added `StringExtensions.RemoveSeparators` method to remove all separators from a string.
- Added `ReadOnlySpanExtensions.RemoveSeparators` method to remove all separators from a ReadOnlySpan.
- Added `InvalidCharacterException` to throw an exception if the input string contains invalid characters.
- Added `RemoveSeparators` methods to remove all separators from a string or ReadOnlySpan. Use it, for example, with credit card numbers.
- Added internal `LuhnDotNetCore` class to encapsulate functionality related to the Luhn, Modulus 11, and other algorithms.
- Added Damm algorithm implementation with `DammAlgorithm`, `DammCalculator`, and `DammValidator` classes.
- Added `CharExtensions` class with `ThrowIfNotDigit` to throw an exception if a character is not a digit.

### Changed
- Changed return type of `LuhnAlgorithm.ComputeLuhnCheckDigit` to `char` instead of `byte`.
- Moved Luhn algorithm related methods from the `Luhn` class to the new `LuhnAlgorithm`, `LuhnCalculator`, and `LuhnValidator` classes.
- Changed namespace for Luhn algorithm-related classes from `LuhnDotNet` to `LuhnDotNet.Algorithm.Luhn`.
- Changed `Luhn.IsValid` methods to `LuhnValidator.IsValidLuhnCheckDigit` and `LuhnValidator.IsValidLuhnNumber`.
- Renamed `ConvertAlphaNumericToNumeric` to `AlphaNumericToNumeric`
- Moved `AlphaNumericToNumeric` method to the `StringExtensions` and its overloaded version to `ReadOnlySpanExtensions` class.
- Moved `ComputeCheckDigit` and `ComputeLuhnNumber` methods to the `LuhnCalculator` class.
- Moved `IsValidNumber` and `IsValidCheckDigit` methods to the `LuhnValidator` class.
- Renamed `Luhn` class to `LuhnAlgorithm`.

### Removed
- Removed `Luhn.IsValid` methods

## [1.3.0] - 2024-12-27
### Added
- Added project icon
- Added project social preview image
- Added `Luhn.IsValidNumber`
- Added `Luhn.IsValidCheckDigit`

### Deprecated
- `Luhn.IsValid` methods are deprecated. Use `Luhn.IsValidNumber` or `Luhn.IsValidCheckDigit` instead.

## [1.2.0] - 2024-12-26
### Added
- Added [API documentation](https://sebastian-walther.de/LuhnDotNet/api/LuhnDotNet.html)
- Added .NET 9 support

### Removed
- Removed .NET 7 support
- Removed .NET 6 support
- Removed `Luhn.Compute()` method

## [1.1.0] - 2024-03-30
### Added
- Added `ConvertAlphaNumericToNumeric` method to convert a string containing alphanumeric characters to a string containing only numeric characters (use case: converting an ISIN to a numeric string for Luhn validation).

## [1.0.1] - 2024-03-19
### Fixed
- Fixed a bug in `Luhn.ComputeLuhnNumber` and `Luhn.ComputeLuhnCheckDigit` methods that sometimes returned an incorrect result.

## [1.0.0] - 2024-02-19
### Added
- Added .NET 8 support
- Added support for SourceLink (GitHub)
- Enable deterministic builds

### Changed
- Changed parameter type of `Luhn.IsValid`, `Luhn.ComputeLuhnNumber` and `Luhn.ComputeCheckDigit` methods from `string` to `ReadOnlySpan<char>`.

### Deprecated
- `Luhn.Compute()` method is EOL and will be deleted in the next version. Use `Luhn.ComputeCheckDigit()` or `Luhn.ComputeLuhanNumber()` instead.

## [0.2.0] - 2022-12-18
### Added
- Added .NET 7 support
- Added feature to remove all leading and trailing white-space characters from the String object representing a number w/ and w/o Luhn check digit.
- Added an overload of the `Luhn.IsValid` method to accept a String object representing a number w/o Luhn check digit. The check digit is separated from the number as single byte parameter.
- Added `Luhn.ComputeCheckDigit` method to compute the Luhn check digit.
- Added `Luhn.ComputeLuhnNumber` method to compute the Luhn number.

### Changed
- Updated Microsoft.NETFramework.ReferenceAssemblies to v1.0.3

### Deprecated
- `Luhn.Compute()` method is deprecated. Use `Luhn.ComputeCheckDigit()` or `Luhn.ComputeLuhanNumber() instead`.

### Removed
- Removed LINQ dependency
- Removed .NET Core 3.1 support

## [0.1.0] - 2022-06-05
### Added
- Added initial version of LuhnDotNet

[2.0.1]: https://github.com/shinji-san/LuhnDotNet/compare/v2.0.0..v2.0.1
[2.0.0]: https://github.com/shinji-san/LuhnDotNet/compare/v1.3.0..v2.0.0
[1.3.0]: https://github.com/shinji-san/LuhnDotNet/compare/v1.2.0..v1.3.0
[1.2.0]: https://github.com/shinji-san/LuhnDotNet/compare/v1.1.0..v1.2.0
[1.1.0]: https://github.com/shinji-san/LuhnDotNet/compare/v1.0.1..v1.1.0
[1.0.1]: https://github.com/shinji-san/LuhnDotNet/compare/v1.0.0..v1.0.1
[1.0.0]: https://github.com/shinji-san/LuhnDotNet/compare/v0.2.0..v1.0.0
[0.2.0]: https://github.com/shinji-san/LuhnDotNet/compare/v0.1.0..v0.2.0
[0.1.0]: https://github.com/shinji-san/LuhnDotNet/releases/tag/v0.1.0
