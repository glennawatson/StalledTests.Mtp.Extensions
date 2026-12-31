// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.Testing.Platform.Builder;
using Microsoft.Testing.Platform.Capabilities.TestFramework;
using Microsoft.Testing.Platform.Extensions.TestFramework;

namespace StalledTests.Mtp.Extensions.Tests;

/// <summary>Tests that the hook adds the extension to a test application.</summary>
public class StalledTestsBuilderHookTests
{
    /// <summary>The exit code of a run with a command line that is not valid.</summary>
    private const int InvalidCommandLine = 5;

    /// <summary>The exit code of a run that has no tests.</summary>
    private const int NoTests = 8;

    /// <summary>A test application with the hook accepts a whole number of seconds and nothing else.</summary>
    /// <param name="seconds">The value of the option.</param>
    /// <param name="exitCode">The exit code of the application.</param>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    [Arguments("30", NoTests)]
    [Arguments("soon", InvalidCommandLine)]
    public async Task AddsTheOptionAndTheReporter(string seconds, int exitCode)
    {
        string[] arguments = ["--stalled-test-after", seconds];
        var builder = await TestApplication.CreateBuilderAsync(arguments);
        StalledTestsBuilderHook.AddExtensions(builder, arguments);
        _ = builder.RegisterTestFramework(static _ => new EmptyCapabilities(), static (_, _) => new EmptyFramework());

        using var application = await builder.BuildAsync();

        await Assert.That(await application.RunAsync()).IsEqualTo(exitCode);
    }

    /// <summary>The hook needs a builder.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task RejectsAMissingBuilder() =>
        await Assert.That(static () => StalledTestsBuilderHook.AddExtensions(null!, [])).Throws<ArgumentNullException>();

    /// <summary>The hook needs a command line.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task RejectsAMissingCommandLine()
    {
        var builder = await TestApplication.CreateBuilderAsync([]);

        await Assert.That(() => StalledTestsBuilderHook.AddExtensions(builder, null!)).Throws<ArgumentNullException>();
    }

    /// <summary>A test framework with no capabilities.</summary>
    private sealed class EmptyCapabilities : ITestFrameworkCapabilities
    {
        /// <inheritdoc/>
        public IReadOnlyCollection<ITestFrameworkCapability> Capabilities => [];
    }

    /// <summary>A test framework with no tests.</summary>
    private sealed class EmptyFramework : ITestFramework
    {
        /// <inheritdoc/>
        public string Uid => nameof(EmptyFramework);

        /// <inheritdoc/>
        public string Version => "1.0.0";

        /// <inheritdoc/>
        public string DisplayName => nameof(EmptyFramework);

        /// <inheritdoc/>
        public string Description => nameof(EmptyFramework);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Task<bool> IsEnabledAsync() => Task.FromResult(true);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Task<CreateTestSessionResult> CreateTestSessionAsync(CreateTestSessionContext context) =>
            Task.FromResult(new CreateTestSessionResult { IsSuccess = true });

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Task ExecuteRequestAsync(ExecuteRequestContext context)
        {
            context.Complete();
            return Task.CompletedTask;
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Task<CloseTestSessionResult> CloseTestSessionAsync(CloseTestSessionContext context) =>
            Task.FromResult(new CloseTestSessionResult { IsSuccess = true });
    }
}
