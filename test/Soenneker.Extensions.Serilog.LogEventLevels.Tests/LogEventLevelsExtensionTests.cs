using Soenneker.Tests.HostedUnit;

namespace Soenneker.Extensions.Serilog.LogEventLevels.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class LogEventLevelsExtensionTests : HostedUnitTest
{
    public LogEventLevelsExtensionTests(Host host) : base(host)
    {
    }

    [Test]
    public void Default()
    {
    }

    [Test]
    public void Undefined_levels_keep_their_numeric_text()
    {
        foreach (int number in new[] { 6, 100, int.MaxValue, -1 })
        {
            var level = (global::Serilog.Events.LogEventLevel)number;
            if (level.ToShortLevelPrefix() != level.ToString().ToUpperInvariant())
                throw new System.InvalidOperationException();
        }
    }
}
