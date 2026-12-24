using Xunit;

public class NevrHttpRulesTests
{
    [Fact]
    public void Only200IsAnAcceptedAnswer()
    {
        Assert.Null(NevrHttpRules.RefusalFor(200));
        foreach (long code in new long[] { 301, 302, 307, 308, 204, 206, 404, 500, 0 })
            Assert.False(string.IsNullOrEmpty(NevrHttpRules.RefusalFor(code)), code.ToString());
    }

    [Fact]
    public void RedirectsAreNamedAsRedirects()
    {
        Assert.Contains("another address", NevrHttpRules.RefusalFor(302));
    }
}

public class NevrStallWatchdogTests
{
    [Fact]
    public void ProgressKeepsItAlive()
    {
        var watchdog = new NevrStallWatchdog(stallSeconds: 30, totalSeconds: 3600, startSeconds: 0);
        long bytes = 0;
        for (double t = 1; t < 200; t += 10)
        {
            bytes += 1000;
            Assert.Null(watchdog.Check(bytes, t));
        }
    }

    [Fact]
    public void NoBytesForTheStallTimeIsAStall()
    {
        var watchdog = new NevrStallWatchdog(30, 3600, 0);
        Assert.Null(watchdog.Check(100, 5));
        Assert.Null(watchdog.Check(100, 34));
        Assert.Contains("stopped", watchdog.Check(100, 36));
    }

    [Fact]
    public void NeverStartingCountsFromTheStart()
    {
        var watchdog = new NevrStallWatchdog(30, 3600, 100);
        Assert.Null(watchdog.Check(0, 129));
        Assert.NotNull(watchdog.Check(0, 131));
    }

    [Fact]
    public void TotalTimeIsCappedEvenWithProgress()
    {
        var watchdog = new NevrStallWatchdog(30, 3600, 0);
        long bytes = 0;
        for (double t = 10; t <= 3600; t += 10)
            Assert.Null(watchdog.Check(bytes += 1, t));
        Assert.Contains("too long", watchdog.Check(bytes += 1, 3601));
    }
}
