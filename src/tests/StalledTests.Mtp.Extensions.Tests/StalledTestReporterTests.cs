// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Extensions.Time.Testing;
using Microsoft.Testing.Platform.Extensions.Messages;
using Microsoft.Testing.Platform.TestHost;

namespace StalledTests.Mtp.Extensions.Tests;

/// <summary>Tests which tests the reporter reports, and when.</summary>
public class StalledTestReporterTests
{
    /// <summary>The seconds a test may run in these tests.</summary>
    private const string Threshold = "10";

    /// <summary>The line on which the sample test starts.</summary>
    private const int StartLine = 12;

    /// <summary>The name of the test that runs for too long.</summary>
    private const string Slow = "Moves";

    /// <summary>The name of the other test.</summary>
    private const string Quick = "Opens";

    /// <summary>The time a test may run in these tests.</summary>
    private static readonly TimeSpan _threshold = TimeSpan.FromSeconds(10);

    /// <summary>Half of that time.</summary>
    private static readonly TimeSpan _half = _threshold / 2;

    /// <summary>The time between two looks at the running tests.</summary>
    private static readonly TimeSpan _second = TimeSpan.FromSeconds(1);

    /// <summary>The longest real time to wait for a report.</summary>
    private static readonly TimeSpan _wait = TimeSpan.FromSeconds(30);

    /// <summary>A test that runs for too long is reported with its class and source.</summary>
    /// <param name="cancellationToken">Ends the test.</param>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task ReportsAStalledTestWithItsClassAndSource(CancellationToken cancellationToken)
    {
        FakeHost host = new(Threshold);
        FakeTimeProvider time = new();
        StalledTestReporter reporter = new(host, host, time);
        FakeSessionContext session = new(cancellationToken);
        await reporter.OnTestSessionStartingAsync(session);

        await PublishAsync(
            reporter,
            "1",
            Slow,
            cancellationToken,
            InProgressTestNodeStateProperty.CachedInstance,
            new TestMethodIdentifierProperty("Samples.dll", "Samples", "Pager", Slow, 0, [], "System.Void"),
            new TestFileLocationProperty("Pager.cs", new(new(StartLine, 0), new(StartLine, 0))));
        var report = await NextReportAsync(host, time, _threshold, cancellationToken);
        await reporter.OnTestSessionFinishingAsync(session);

        await Assert.That(report).StartsWith("Stalled test: Pager.Moves has run for 10s.\n  Source: Pager.cs:12\n  Also running: nothing\n  Finished: 0 tests\n");
    }

    /// <summary>The time between two reports of one test doubles.</summary>
    /// <param name="cancellationToken">Ends the test.</param>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task DoublesTheTimeBetweenReports(CancellationToken cancellationToken)
    {
        FakeHost host = new(Threshold);
        FakeTimeProvider time = new();
        StalledTestReporter reporter = new(host, host, time);
        FakeSessionContext session = new(cancellationToken);
        await reporter.OnTestSessionStartingAsync(session);
        await PublishAsync(reporter, "1", Slow, cancellationToken, InProgressTestNodeStateProperty.CachedInstance);

        var first = await NextReportAsync(host, time, _threshold, cancellationToken);
        time.Advance(_threshold - _second);
        var second = await NextReportAsync(host, time, _second, cancellationToken);
        await reporter.OnTestSessionFinishingAsync(session);

        await Assert.That(first).StartsWith("Stalled test: Moves has run for 10s.\n");
        await Assert.That(second).StartsWith("Stalled test: Moves has run for 20s.\n");
        await Assert.That(host.Warnings.TryRead(out _)).IsFalse();
    }

    /// <summary>A finished test is not reported, and the report of another test names it.</summary>
    /// <param name="cancellationToken">Ends the test.</param>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task CountsFinishedTestsAndNamesTheOtherRunningTests(CancellationToken cancellationToken)
    {
        FakeHost host = new(Threshold);
        FakeTimeProvider time = new();
        StalledTestReporter reporter = new(host, host, time);
        FakeSessionContext session = new(cancellationToken);
        await reporter.OnTestSessionStartingAsync(session);
        await PublishAsync(reporter, "done", Quick, cancellationToken, InProgressTestNodeStateProperty.CachedInstance);
        await PublishAsync(reporter, "done", Quick, cancellationToken, PassedTestNodeStateProperty.CachedInstance);
        await PublishAsync(reporter, "slow", Slow, cancellationToken, InProgressTestNodeStateProperty.CachedInstance);
        time.Advance(_half);
        await PublishAsync(reporter, "new", "Closes", cancellationToken, InProgressTestNodeStateProperty.CachedInstance);

        var report = await NextReportAsync(host, time, _half, cancellationToken);
        await reporter.OnTestSessionFinishingAsync(session);

        await Assert.That(report).Contains("Stalled test: Moves has run for 10s.\n  Also running: Closes\n  Finished: 1 tests, the last one 10s ago: Opens\n");
    }

    /// <summary>A second start report does not restart the clock, and messages without a result change nothing.</summary>
    /// <param name="cancellationToken">Ends the test.</param>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task KeepsTheFirstStartOfATest(CancellationToken cancellationToken)
    {
        FakeHost host = new(Threshold);
        FakeTimeProvider time = new();
        StalledTestReporter reporter = new(host, host, time);
        FakeSessionContext session = new(cancellationToken);
        await reporter.OnTestSessionStartingAsync(session);
        await PublishAsync(reporter, "1", Slow, cancellationToken, InProgressTestNodeStateProperty.CachedInstance);
        time.Advance(_half);
        await PublishAsync(reporter, "1", Slow, cancellationToken, InProgressTestNodeStateProperty.CachedInstance);
        await PublishAsync(reporter, "1", Slow, cancellationToken, DiscoveredTestNodeStateProperty.CachedInstance);
        await PublishAsync(reporter, "1", Slow, cancellationToken);
        await PublishAsync(reporter, "never started", Quick, cancellationToken, PassedTestNodeStateProperty.CachedInstance);
        await reporter.ConsumeAsync(null!, new PropertyBagData(), cancellationToken);

        var report = await NextReportAsync(host, time, _half, cancellationToken);
        await reporter.OnTestSessionFinishingAsync(session);

        await Assert.That(report).Contains("Moves has run for 10s.\n  Also running: nothing\n  Finished: 0 tests\n");
    }

    /// <summary>A session that never started finishes without an error, and can finish twice.</summary>
    /// <param name="cancellationToken">Ends the test.</param>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task FinishesASessionThatIsNotRunning(CancellationToken cancellationToken)
    {
        FakeHost host = new(null);
        StalledTestReporter reporter = new(host, host, new FakeTimeProvider());
        FakeSessionContext session = new(cancellationToken);

        await reporter.OnTestSessionFinishingAsync(session);
        await reporter.OnTestSessionStartingAsync(session);
        await reporter.OnTestSessionFinishingAsync(session);

        await Assert.That(async () => await reporter.OnTestSessionFinishingAsync(session)).ThrowsNothing();
    }

    /// <summary>The reporter is on unless the option is zero.</summary>
    /// <param name="seconds">The value of the option, or null when it is not set.</param>
    /// <param name="enabled">Whether the reporter is on.</param>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    [Arguments(null, true)]
    [Arguments("1", true)]
    [Arguments("0", false)]
    public async Task IsOnUnlessTheTimeIsZero(string? seconds, bool enabled)
    {
        FakeHost host = new(seconds);
        StalledTestReporter reporter = new(host, host, TimeProvider.System);

        await Assert.That(await reporter.IsEnabledAsync()).IsEqualTo(enabled);
    }

    /// <summary>The reporter describes itself and asks for test updates.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task DescribesItself()
    {
        FakeHost host = new(null);
        StalledTestReporter reporter = new(host, host, TimeProvider.System);

        await Assert.That(reporter.Uid).IsEqualTo(nameof(StalledTestReporter));
        await Assert.That(reporter.Version).IsEqualTo("1.0.0");
        await Assert.That(reporter.DisplayName).IsEqualTo("Stalled tests");
        await Assert.That(reporter.Description).IsNotEmpty();
        await Assert.That(reporter.DataTypesConsumed).IsEquivalentTo([typeof(TestNodeUpdateMessage)]);
    }

    /// <summary>Gives the reporter an update of one test.</summary>
    /// <param name="reporter">The reporter.</param>
    /// <param name="uid">The identifier of the test.</param>
    /// <param name="name">The name of the test.</param>
    /// <param name="cancellationToken">Ends the update.</param>
    /// <param name="properties">The properties of the update.</param>
    /// <returns>A task that completes when the reporter has the update.</returns>
    private static async Task PublishAsync(StalledTestReporter reporter, string uid, string name, CancellationToken cancellationToken, params IProperty[] properties)
    {
        TestNode node = new() { Uid = new(uid), DisplayName = name, Properties = new(properties) };
        await reporter.ConsumeAsync(null!, new TestNodeUpdateMessage(new SessionUid("session"), node), cancellationToken);
    }

    /// <summary>Moves the clock and waits for the next report.</summary>
    /// <param name="host">The host that receives reports.</param>
    /// <param name="time">The clock.</param>
    /// <param name="advance">How far to move the clock.</param>
    /// <param name="cancellationToken">Ends the wait.</param>
    /// <returns>The report.</returns>
    private static async Task<string> NextReportAsync(FakeHost host, FakeTimeProvider time, TimeSpan advance, CancellationToken cancellationToken)
    {
        time.Advance(advance);
        return await host.Warnings.ReadAsync(cancellationToken).AsTask().WaitAsync(_wait, cancellationToken);
    }

    /// <summary>A message that is not about a test.</summary>
    private sealed class PropertyBagData : IData
    {
        /// <inheritdoc/>
        public string DisplayName => "Other";

        /// <inheritdoc/>
        public string? Description => null;
    }
}
