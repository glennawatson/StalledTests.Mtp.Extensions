// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Testing.Platform.Builder;
using Microsoft.Testing.Platform.Extensions;
using Microsoft.Testing.Platform.Services;

namespace StalledTests.Mtp.Extensions;

/// <summary>Adds the stalled test reporter to a test application.</summary>
public static class StalledTestsBuilderHook
{
    /// <summary>Registers the reporter and its option.</summary>
    /// <param name="builder">The builder of the test application.</param>
    /// <param name="arguments">The command line of the test application.</param>
    public static void AddExtensions(ITestApplicationBuilder builder, string[] arguments)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(arguments);

        CompositeExtensionFactory<StalledTestReporter> reporter = new(static services => new StalledTestReporter(services.GetOutputDevice(), services.GetCommandLineOptions(), TimeProvider.System));
        builder.CommandLine.AddProvider(static () => new StalledTestOptions());
        builder.TestHost.AddDataConsumer(reporter);
        builder.TestHost.AddTestSessionLifetimeHandler(reporter);
    }
}
