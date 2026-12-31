// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using Microsoft.Testing.Platform.CommandLine;
using Microsoft.Testing.Platform.Extensions;
using Microsoft.Testing.Platform.Extensions.CommandLine;

namespace Mtp.Extensions.StalledTests;

/// <summary>The command line option that sets when a running test counts as stalled.</summary>
internal sealed class StalledTestOptions : ICommandLineOptionsProvider
{
    /// <summary>The name of the option.</summary>
    internal const string After = "stalled-test-after";

    /// <summary>The seconds that apply without the option.</summary>
    internal const int DefaultSeconds = 60;

    /// <inheritdoc/>
    public string Uid => nameof(StalledTestOptions);

    /// <inheritdoc/>
    public string Version => "1.0.0";

    /// <inheritdoc/>
    public string DisplayName => "Stalled test options";

    /// <inheritdoc/>
    public string Description => "Sets when a running test counts as stalled.";

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<bool> IsEnabledAsync() => Task.FromResult(true);

    /// <inheritdoc/>
    public IReadOnlyCollection<CommandLineOption> GetCommandLineOptions() =>
        [new CommandLineOption(After, "The seconds a test may run before it is reported as stalled (default 60, 0 turns it off).", ArgumentArity.ExactlyOne, false)];

    /// <inheritdoc/>
    public Task<ValidationResult> ValidateOptionArgumentsAsync(CommandLineOption commandOption, string[] arguments) =>
        TryReadSeconds(arguments, out _) ? ValidationResult.ValidTask : ValidationResult.InvalidTask($"--{After} needs a whole number of seconds.");

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<ValidationResult> ValidateCommandLineOptionsAsync(ICommandLineOptions commandLineOptions) => ValidationResult.ValidTask;

    /// <summary>Reads the option from the command line.</summary>
    /// <param name="options">The parsed command line.</param>
    /// <returns>The time a test may run, which is zero when reports are off.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static TimeSpan ReadThreshold(ICommandLineOptions options) =>
        TimeSpan.FromSeconds(options.TryGetOptionArgumentList(After, out var arguments) && TryReadSeconds(arguments, out var seconds) ? seconds : DefaultSeconds);

    /// <summary>Reads a whole number of seconds that is not negative.</summary>
    /// <param name="arguments">The arguments of the option.</param>
    /// <param name="seconds">The seconds.</param>
    /// <returns>True when the arguments hold one such number.</returns>
    internal static bool TryReadSeconds(string[] arguments, out int seconds)
    {
        seconds = 0;
        return arguments is [var text] && int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out seconds);
    }
}
