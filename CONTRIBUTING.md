# Contributing to LuhnDotNet

This project follows a [Code of Conduct](CODE_OF_CONDUCT.md).

## Questions, Bugs and Ideas

- Ask a question about using the library in
  [Discussions / Q&A](https://github.com/shinji-san/LuhnDotNet/discussions/categories/q-a).
- Report a bug or request a feature with a form of the
  [issue tracker](https://github.com/shinji-san/LuhnDotNet/issues/new/choose).
- Report a vulnerability as the [Security Policy](SECURITY.md) describes, not in the issue tracker.

## Build and Test

The build requires the .NET SDK that `global.json` names.

```dotnetcli
dotnet build -c Release LuhnDotNet.slnx
dotnet test -c Release --no-build LuhnDotNet.slnx
```

The build treats warnings as errors, and every public member needs XML documentation. The build also compiles the
C# examples of `README.md`. The tests for .NET Framework run on Windows only; the CI runs them for every pull
request.

## Pull Requests

1. Create your branch from `develop` and open the pull request against `develop`. The branch `main` holds the
   releases.
2. Add or change tests for every change of behavior.
3. Add an entry to the section "Unreleased" of `CHANGELOG.md` for every change that a user of the package can
   notice.
4. Write commit messages as [Conventional Commits](https://www.conventionalcommits.org/) in English, one concern
   per commit. Mark a breaking change with `!` and a `BREAKING CHANGE:` footer.
5. The checks `build`, `build-windows` and CodeQL must pass before the merge.
