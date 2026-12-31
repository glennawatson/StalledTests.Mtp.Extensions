// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Testing.Platform.Services;
using Microsoft.Testing.Platform.TestHost;

namespace Mtp.Extensions.StalledTests.Tests;

/// <summary>A test session with its own identifier.</summary>
/// <param name="CancellationToken">Ends the session.</param>
internal sealed record FakeSessionContext(CancellationToken CancellationToken) : ITestSessionContext
{
    /// <inheritdoc/>
    public SessionUid SessionUid { get; } = new("session");
}
