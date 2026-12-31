// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Mtp.Extensions.StalledTests.Tests;

/// <summary>Tests the report of a stalled test and the option that sets when it is written.</summary>
public class StalledTestTextTests
{
    /// <summary>The seconds that the stalled test has run, which is over two minutes.</summary>
    private const int LongRun = 125;

    /// <summary>The seconds that a test has run, just under a minute.</summary>
    private const int ShortRun = 59;

    /// <summary>The seconds since a test finished.</summary>
    private const int SinceLast = 9;

    /// <summary>The number of finished tests.</summary>
    private const int Finished = 886;

    /// <summary>The threads of the thread pool.</summary>
    private const int PoolThreads = 4;

    /// <summary>The work items that wait.</summary>
    private const int WaitingWork = 7;

    /// <summary>A report names the test, its source, the other tests and what finished last.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task Describe_GivesTheTestAndTheStateOfTheRun()
    {
        RunningTest test = new("Pager.Moves", "Pager.cs:12", 0, TimeSpan.Zero);
        RunProgress progress = new(Finished, "Menu.Opens", TimeSpan.FromSeconds(SinceLast), PoolThreads, WaitingWork);

        var text = StalledTestText.Describe(test, TimeSpan.FromSeconds(LongRun), ["A", "B", "C", "D", "E", "F", "G"], progress);

        await Assert.That(text).IsEqualTo(
            "Stalled test: Pager.Moves has run for 2m 05s.\n  Source: Pager.cs:12\n  Also running: A, B, C, D, E and 2 more"
            + "\n  Finished: 886 tests, the last one 9s ago: Menu.Opens\n  Thread pool: 4 threads, 7 work items waiting");
    }

    /// <summary>A report leaves out the source and the last test when there are none.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task Describe_LeavesOutWhatIsUnknown()
    {
        RunningTest test = new("Pager.Moves", string.Empty, 0, TimeSpan.Zero);

        var text = StalledTestText.Describe(test, TimeSpan.FromSeconds(ShortRun), [], new(0, string.Empty, TimeSpan.Zero, PoolThreads, 0));

        await Assert.That(text).IsEqualTo(
            "Stalled test: Pager.Moves has run for 59s.\n  Also running: nothing\n  Finished: 0 tests\n  Thread pool: 4 threads, 0 work items waiting");
    }

    /// <summary>The option takes one whole number that is not negative.</summary>
    /// <param name="argument">The argument.</param>
    /// <param name="valid">Whether the option accepts it.</param>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    [Arguments("0", true)]
    [Arguments("90", true)]
    [Arguments("-1", false)]
    [Arguments("1.5", false)]
    [Arguments("soon", false)]
    public async Task TryReadSeconds_AcceptsWholeSeconds(string argument, bool valid) =>
        await Assert.That(StalledTestOptions.TryReadSeconds([argument], out _)).IsEqualTo(valid);
}
