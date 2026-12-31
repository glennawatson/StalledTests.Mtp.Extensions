// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Microsoft.Testing.Platform.CommandLine;
using Microsoft.Testing.Platform.Extensions.OutputDevice;
using Microsoft.Testing.Platform.OutputDevice;

namespace Mtp.Extensions.StalledTests.Tests;

/// <summary>The command line that a reporter reads and the output that it writes.</summary>
/// <param name="seconds">The value of the option, or null when it is not set.</param>
internal sealed class FakeHost(string? seconds) : ICommandLineOptions, IOutputDevice
{
    /// <summary>The warnings that the reporter wrote.</summary>
    private readonly Channel<string> _warnings = Channel.CreateUnbounded<string>();

    /// <summary>Gets the warnings that the reporter wrote.</summary>
    internal ChannelReader<string> Warnings => _warnings.Reader;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsOptionSet(string optionName) => TryGetOptionArgumentList(optionName, out _);

    /// <inheritdoc/>
    public bool TryGetOptionArgumentList(string optionName, [NotNullWhen(true)] out string[]? arguments)
    {
        arguments = seconds is not null && optionName == StalledTestOptions.After ? [seconds] : null;
        return arguments is not null;
    }

    /// <inheritdoc/>
    public async Task DisplayAsync(IOutputDeviceDataProducer producer, IOutputDeviceData data, CancellationToken cancellationToken) =>
        await _warnings.Writer.WriteAsync(((WarningMessageOutputDeviceData)data).Message, cancellationToken);
}
