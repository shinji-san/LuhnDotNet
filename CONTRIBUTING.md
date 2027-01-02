# Contributing to LuhnDotNet

This project follows a [Code of Conduct](CODE_OF_CONDUCT.md).

## Questions, Bugs and Ideas

- Ask a question about using the library in
  [Discussions / Q&A](https://github.com/shinji-san/LuhnDotNet/discussions/categories/q-a).
- Report a bug or request a feature with a form of the
  [issue tracker](https://github.com/shinji-san/LuhnDotNet/issues/new/choose).
- Report a vulnerability as the [Security Policy](SECURITY.md) describes, not in the issue tracker.

## Build and Test

The build requires the .NET SDK that `global.json` names. The tests with `--framework net10.0` also require the
.NET 10 runtime.

```dotnetcli
dotnet build -c Release LuhnDotNet.slnx
dotnet test -c Release --no-build --framework net10.0 LuhnDotNet.slnx
dotnet test -c Release --no-build --framework net11.0 LuhnDotNet.slnx
```

Name the framework. Without `--framework`, `dotnet test` also starts the tests for .NET Framework, and the .NET SDK
runs those on Windows only. On Windows, run them too:

```dotnetcli
dotnet test -c Release --no-build --framework net472 tests/LuhnDotNetTest.csproj
dotnet test -c Release --no-build --framework net48 tests/LuhnDotNetTest.csproj
dotnet test -c Release --no-build --framework net481 tests/LuhnDotNetTest.csproj
```

The CI runs all of these tests for every pull request.

The build treats warnings as errors, and every public member needs XML documentation. The build also compiles the
C# examples of `README.md`.

## Pull Requests

1. Create your branch from `develop` and open the pull request against `develop`. The branch `main` holds the
   releases.
2. Add or change tests for every change of behavior.
3. Add an entry to the section "Unreleased" of `CHANGELOG.md` for every change that a user of the package can
   notice.
4. Write commit messages as [Conventional Commits](https://www.conventionalcommits.org/) in English, one concern
   per commit. Mark a breaking change with `!` and a `BREAKING CHANGE:` footer.
5. The checks `build`, `build-windows` and CodeQL must pass before the merge.
