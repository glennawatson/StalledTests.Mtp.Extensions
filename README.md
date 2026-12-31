# Mtp.Extensions.StalledTests

A Microsoft.Testing.Platform extension that reports each test that runs for too long, while the run is still going. A hung test run then tells you which test is stuck and where it is. It writes text only. It never takes a memory dump, and it does not stop or fail a test.

## Install

Add the package to your test project:

```sh
dotnet add package Mtp.Extensions.StalledTests
```

That is all. The package registers itself, so you do not write any code. The test project must run on Microsoft.Testing.Platform.

## What a report looks like

This is the output of a TUnit project with `--stalled-test-after 2`. Only the source paths are shortened.

```text
Stalled test: OrderTests.Refund_Completes has run for 2s.
  Source: /home/you/Shop.Tests/OrderTests.cs:11
  Also running: OrderTests.Checkout_WaitsForPayment
  Finished: 1 tests, the last one 2s ago: OrderTests.Total_AddsEveryLine
  Thread pool: 8 threads, 0 work items waiting
Stalled test: OrderTests.Checkout_WaitsForPayment has run for 2s.
  Source: /home/you/Shop.Tests/OrderTests.cs:8
  Also running: OrderTests.Refund_Completes
  Finished: 1 tests, the last one 2s ago: OrderTests.Total_AddsEveryLine
  Thread pool: 8 threads, 0 work items waiting
Stalled test: OrderTests.Checkout_WaitsForPayment has run for 5s.
  Source: /home/you/Shop.Tests/OrderTests.cs:8
  Also running: nothing
  Finished: 2 tests, the last one 1s ago: OrderTests.Refund_Completes
  Thread pool: 8 threads, 0 work items waiting
```

Each report gives:

- the stalled test and how long it has run;
- the source file and line, when the test framework provides them;
- up to five other running tests, and a count of the rest;
- how many tests have finished, and which one finished last;
- the size of the thread pool and the work waiting for it. A long queue can point to blocked threads.

A test that is still running is reported again each time its run time doubles.

## Change the time

A test counts as stalled after 60 seconds. Set another whole number of seconds on the command line. Runner options go after `--`:

```sh
dotnet test --project tests/Shop.Tests/Shop.Tests.csproj -- --stalled-test-after 120
```

Or set it in a `testconfig.json` file in the test project folder:

```json
{
  "commandLineOptions": {
    "stalled-test-after": 120
  }
}
```

The command line wins over the file.

## Turn it off

Set the time to `0`, on the command line or in `testconfig.json`:

```sh
dotnet test --project tests/Shop.Tests/Shop.Tests.csproj -- --stalled-test-after 0
```

## What it supports

- .NET 10 and .NET 11. The library builds clean with the trim and Native AOT analyzers.
- Microsoft.Testing.Platform 2.5.3 or later.
- Tried with TUnit 1.96.0 and with MSTest 4.5.3 (`EnableMSTestRunner`), using both `dotnet run` and `dotnet test`. Other frameworks on the platform have not been tried.

`dotnet test` needs the platform runner in `global.json`:

```json
{
  "test": {
    "runner": "Microsoft.Testing.Platform"
  }
}
```

## Build and test

Use the .NET 11 SDK, with the .NET 10 runtime for the `net10.0` tests.

```sh
cd src
dotnet build Mtp.Extensions.StalledTests.slnx -c Release
dotnet test --solution Mtp.Extensions.StalledTests.slnx -c Release
```

To report a bug, request a feature or submit a pull request, see the [contributor guide](CONTRIBUTING.md).

## Licence

Mtp.Extensions.StalledTests is [MIT licensed](https://github.com/glennawatson/Mtp.Extensions.StalledTests/blob/main/LICENSE).

See [GitHub releases](https://github.com/glennawatson/Mtp.Extensions.StalledTests/releases) for version notes, source commits and NuGet downloads.
