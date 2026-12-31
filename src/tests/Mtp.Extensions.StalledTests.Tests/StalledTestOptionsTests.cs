// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Testing.Platform.Extensions.CommandLine;

namespace Mtp.Extensions.StalledTests.Tests;

/// <summary>Tests the command line option that sets when a test counts as stalled.</summary>
public class StalledTestOptionsTests
{
    /// <summary>The provider offers one option that takes one argument.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task OffersTheOption()
    {
        StalledTestOptions options = new();

        CommandLineOption[] offered = [.. options.GetCommandLineOptions()];

        await Assert.That(offered.Length).IsEqualTo(1);
        await Assert.That(offered[0].Name).IsEqualTo("stalled-test-after");
        await Assert.That(await options.IsEnabledAsync()).IsTrue();
        await Assert.That(options.Uid).IsEqualTo(nameof(StalledTestOptions));
        await Assert.That(options.Version).IsEqualTo("1.0.0");
        await Assert.That(options.DisplayName).IsNotEmpty();
        await Assert.That(options.Description).IsNotEmpty();
        await Assert.That((await options.ValidateCommandLineOptionsAsync(new FakeHost(null))).IsValid).IsTrue();
    }

    /// <summary>The argument must be a whole number of seconds.</summary>
    /// <param name="argument">The argument.</param>
    /// <param name="valid">Whether the option accepts it.</param>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    [Arguments("30", true)]
    [Arguments("soon", false)]
    public async Task ValidatesTheArgument(string argument, bool valid)
    {
        StalledTestOptions options = new();

        CommandLineOption[] offered = [.. options.GetCommandLineOptions()];

        var result = await options.ValidateOptionArgumentsAsync(offered[0], [argument]);

        await Assert.That(result.IsValid).IsEqualTo(valid);
    }

    /// <summary>The option takes exactly one argument.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task RejectsAnyOtherNumberOfArguments()
    {
        await Assert.That(StalledTestOptions.TryReadSeconds([], out _)).IsFalse();
        await Assert.That(StalledTestOptions.TryReadSeconds(["1", "2"], out _)).IsFalse();
    }

    /// <summary>The time comes from the option, and is 60 seconds without a usable value.</summary>
    /// <param name="argument">The argument, or null when the option is not set.</param>
    /// <param name="seconds">The seconds that apply.</param>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    [Arguments(null, 60)]
    [Arguments("soon", 60)]
    [Arguments("0", 0)]
    [Arguments("90", 90)]
    public async Task ReadsTheTime(string? argument, int seconds) =>
        await Assert.That(StalledTestOptions.ReadThreshold(new FakeHost(argument))).IsEqualTo(TimeSpan.FromSeconds(seconds));
}
