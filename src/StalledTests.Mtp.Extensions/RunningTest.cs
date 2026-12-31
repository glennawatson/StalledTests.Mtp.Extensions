// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace StalledTests.Mtp.Extensions;

/// <summary>A test that has started and not finished.</summary>
/// <param name="Name">The class and name of the test.</param>
/// <param name="Location">The source file and line, or an empty text when unknown.</param>
/// <param name="Started">The <see cref="TimeProvider"/> timestamp of the start.</param>
/// <param name="ReportAfter">How long the test runs before its next report.</param>
internal readonly record struct RunningTest(string Name, string Location, long Started, TimeSpan ReportAfter);
