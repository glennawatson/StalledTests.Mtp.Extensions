// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Mtp.Extensions.StalledTests;

/// <summary>What a test run has done so far.</summary>
/// <param name="Finished">The number of finished tests.</param>
/// <param name="LastName">The name of the test that finished last.</param>
/// <param name="SinceLast">The time since that test finished.</param>
/// <param name="PoolThreads">The threads of the thread pool.</param>
/// <param name="WaitingWork">The work items that wait for a thread.</param>
internal readonly record struct RunProgress(int Finished, string LastName, TimeSpan SinceLast, int PoolThreads, long WaitingWork);
