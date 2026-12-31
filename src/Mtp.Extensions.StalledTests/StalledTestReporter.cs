// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using System.Globalization;
using System.Runtime.CompilerServices;
using Microsoft.Testing.Platform.CommandLine;
using Microsoft.Testing.Platform.Extensions;
using Microsoft.Testing.Platform.Extensions.Messages;
using Microsoft.Testing.Platform.Extensions.OutputDevice;
using Microsoft.Testing.Platform.Extensions.TestHost;
using Microsoft.Testing.Platform.OutputDevice;
using Microsoft.Testing.Platform.Services;

namespace Mtp.Extensions.StalledTests;

/// <summary>Follows the running tests and reports each one that runs for too long.</summary>
/// <param name="output">Where reports go.</param>
/// <param name="options">The parsed command line.</param>
/// <param name="time">The clock that times the tests and the watch.</param>
internal sealed class StalledTestReporter(IOutputDevice output, ICommandLineOptions options, TimeProvider time) : IDataConsumer, ITestSessionLifetimeHandler, IOutputDeviceDataProducer
{
    /// <summary>The time between two looks at the running tests.</summary>
    private static readonly TimeSpan _interval = TimeSpan.FromSeconds(1);

    /// <summary>The running tests by their identifier.</summary>
    private readonly ConcurrentDictionary<string, RunningTest> _running = new(StringComparer.Ordinal);

    /// <summary>The time a test may run before its first report.</summary>
    private readonly TimeSpan _threshold = StalledTestOptions.ReadThreshold(options);

    /// <summary>Ends the watch.</summary>
    private CancellationTokenSource? _stop;

    /// <summary>The watch over the running tests.</summary>
    private Task _watch = Task.CompletedTask;

    /// <summary>The number of finished tests.</summary>
    private int _finished;

    /// <summary>The name of the test that finished last.</summary>
    private volatile string _lastName = string.Empty;

    /// <summary>The timestamp at which a test last finished.</summary>
    private long _lastFinished;

    /// <inheritdoc/>
    public string Uid => nameof(StalledTestReporter);

    /// <inheritdoc/>
    public string Version => "1.0.0";

    /// <inheritdoc/>
    public string DisplayName => "Stalled tests";

    /// <inheritdoc/>
    public string Description => "Reports tests that run for too long.";

    /// <inheritdoc/>
    public Type[] DataTypesConsumed { get; } = [typeof(TestNodeUpdateMessage)];

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<bool> IsEnabledAsync() => Task.FromResult(_threshold > TimeSpan.Zero);

    /// <inheritdoc/>
    public Task OnTestSessionStartingAsync(ITestSessionContext testSessionContext)
    {
        _stop = CancellationTokenSource.CreateLinkedTokenSource(testSessionContext.CancellationToken);
        _watch = WatchAsync(_stop.Token);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public async Task OnTestSessionFinishingAsync(ITestSessionContext testSessionContext)
    {
        if (_stop is not { } stop)
        {
            return;
        }

        await stop.CancelAsync();
        await _watch;
        stop.Dispose();
        _stop = null;
    }

    /// <inheritdoc/>
    public Task ConsumeAsync(IDataProducer dataProducer, IData value, CancellationToken cancellationToken)
    {
        if (value is not TestNodeUpdateMessage { TestNode: { } node })
        {
            return Task.CompletedTask;
        }

        switch (node.Properties.SingleOrDefault<TestNodeStateProperty>())
        {
            case InProgressTestNodeStateProperty:
            {
                // A test can report that it runs more than once. The first report is its start.
                _ = _running.TryAdd(node.Uid.Value, new(NameOf(node), LocationOf(node), time.GetTimestamp(), _threshold));
                break;
            }

            case null or DiscoveredTestNodeStateProperty:
            {
                break;
            }

            default:
            {
                if (_running.TryRemove(node.Uid.Value, out var test))
                {
                    _lastName = test.Name;
                    Volatile.Write(ref _lastFinished, time.GetTimestamp());
                    _ = Interlocked.Increment(ref _finished);
                }

                break;
            }
        }

        return Task.CompletedTask;
    }

    /// <summary>Gets the class and name of a test.</summary>
    /// <param name="node">The test.</param>
    /// <returns>The name.</returns>
    private static string NameOf(TestNode node) =>
        node.Properties.SingleOrDefault<TestMethodIdentifierProperty>() is { } method ? $"{method.TypeName}.{node.DisplayName}" : node.DisplayName;

    /// <summary>Gets the source file and line of a test.</summary>
    /// <param name="node">The test.</param>
    /// <returns>The location, or an empty text.</returns>
    private static string LocationOf(TestNode node) =>
        node.Properties.SingleOrDefault<TestFileLocationProperty>() is { } file
            ? string.Create(CultureInfo.InvariantCulture, $"{file.FilePath}:{file.LineSpan.Start.Line}")
            : string.Empty;

    /// <summary>Looks at the running tests until the run ends.</summary>
    /// <param name="cancellationToken">Ends the watch.</param>
    /// <returns>A task that completes when the run ends.</returns>
    private async Task WatchAsync(CancellationToken cancellationToken)
    {
        using PeriodicTimer timer = new(_interval, time);
        try
        {
            // The timer lives as long as this loop, so only cancellation ends the wait.
            while (true)
            {
                _ = await timer.WaitForNextTickAsync(cancellationToken);
                await ReportAsync(cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            // The run has ended.
        }
    }

    /// <summary>Reports each test that has reached its next report. The time between two reports of a test doubles.</summary>
    /// <param name="cancellationToken">Ends the output.</param>
    /// <returns>A task that completes when the reports are written.</returns>
    private async Task ReportAsync(CancellationToken cancellationToken)
    {
        foreach (var (uid, test) in _running)
        {
            var elapsed = time.GetElapsedTime(test.Started);
            if (elapsed < test.ReportAfter || !_running.TryUpdate(uid, test with { ReportAfter = elapsed + elapsed }, test))
            {
                continue;
            }

            List<string> others = [];
            foreach (var (otherUid, other) in _running)
            {
                if (otherUid != uid)
                {
                    others.Add(other.Name);
                }
            }

            RunProgress progress = new(
                Volatile.Read(ref _finished),
                _lastName,
                time.GetElapsedTime(Volatile.Read(ref _lastFinished)),
                ThreadPool.ThreadCount,
                ThreadPool.PendingWorkItemCount);
            await output.DisplayAsync(this, new WarningMessageOutputDeviceData(StalledTestText.Describe(test, elapsed, others, progress)), cancellationToken);
        }
    }
}
