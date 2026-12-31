# Contributing to StalledTests.Mtp.Extensions

## Where to find things

- [README](https://github.com/glennawatson/StalledTests.Mtp.Extensions#readme): what the extension does and how to set it.
- [NuGet package](https://www.nuget.org/packages/StalledTests.Mtp.Extensions).
- [Releases](https://github.com/glennawatson/StalledTests.Mtp.Extensions/releases): version notes for each release.

## Report a bug or request a feature

For a bug, include the package version, your operating system, your test framework and the smallest test that shows the problem. Describe what you expected and what happened. For a feature request, describe the task you want to complete and give an example of the result you need. [Open a bug report or feature request](https://github.com/glennawatson/StalledTests.Mtp.Extensions/issues/new/choose).

If you suspect a security vulnerability, report it privately. [Security policy](SECURITY.md).

## Build and test

Install the .NET 11 SDK and the .NET 10 runtime to build and test both target frameworks. Start in the root of your checkout.

```sh
cd src
dotnet build StalledTests.Mtp.Extensions.slnx -c Release
dotnet test --project tests/StalledTests.Mtp.Extensions.Tests/StalledTests.Mtp.Extensions.Tests.csproj -c Release
```

Add automated tests for new behaviour. For a bug fix, add or extend a test that reproduces the reported behaviour and passes with the fix. [Tests](src/tests/StalledTests.Mtp.Extensions.Tests).

## Submit a pull request

1. Fork the repository and create a branch from `main`.
2. Keep the change focused and follow the repository's [editor settings](.editorconfig). If the change affects how the extension is used, update the README.
3. Open a pull request against `main`. Describe what changes for users, link any related issue, and list the checks you ran.
