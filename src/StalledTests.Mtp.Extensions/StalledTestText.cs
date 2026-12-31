// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

namespace StalledTests.Mtp.Extensions;

/// <summary>Writes the report of a stalled test.</summary>
internal static class StalledTestText
{
    /// <summary>The most other running tests that a report names.</summary>
    private const int MostNames = 5;

    /// <summary>Describes a stalled test and what the rest of the run is doing.</summary>
    /// <param name="test">The stalled test.</param>
    /// <param name="elapsed">How long the test has run.</param>
    /// <param name="others">The names of the other running tests.</param>
    /// <param name="progress">What the run has done so far.</param>
    /// <returns>The report.</returns>
    internal static string Describe(in RunningTest test, TimeSpan elapsed, List<string> others, in RunProgress progress)
    {
        var source = test.Location.Length > 0 ? $"\n  Source: {test.Location}" : string.Empty;
        var last = progress.Finished > 0 ? $", the last one {Duration(progress.SinceLast)} ago: {progress.LastName}" : string.Empty;
        var pool = string.Create(CultureInfo.InvariantCulture, $"{progress.PoolThreads} threads, {progress.WaitingWork} work items waiting");
        return string.Create(
            CultureInfo.InvariantCulture,
            $"Stalled test: {test.Name} has run for {Duration(elapsed)}.{source}\n  Also running: {Names(others)}\n  Finished: {progress.Finished} tests{last}\n  Thread pool: {pool}");
    }

    /// <summary>Writes a time in minutes and seconds.</summary>
    /// <param name="time">The time.</param>
    /// <returns>The text, such as <c>2m 05s</c>.</returns>
    internal static string Duration(TimeSpan time) =>
        time.TotalMinutes < 1
            ? string.Create(CultureInfo.InvariantCulture, $"{time.Seconds}s")
            : string.Create(CultureInfo.InvariantCulture, $"{(long)time.TotalMinutes}m {time.Seconds:00}s");

    /// <summary>Lists the first names, and counts the rest.</summary>
    /// <param name="names">The names.</param>
    /// <returns>The list.</returns>
    private static string Names(List<string> names) => names.Count switch
    {
        0 => "nothing",
        <= MostNames => string.Join(", ", names),
        _ => string.Create(CultureInfo.InvariantCulture, $"{string.Join(", ", names[..MostNames])} and {names.Count - MostNames} more"),
    };
}
