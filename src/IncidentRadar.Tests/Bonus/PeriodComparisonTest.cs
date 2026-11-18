using IncidentRadar.App.Processing;

namespace IncidentRadar.Tests.Bonus;

public class PeriodComparisonTest
{
    [Fact]
    public void RequestsAreCountedForEachPeriod()
    {
        string log = "5.83.131.103 - petrova [01/Mar/2025:00:48:24 +0000]" +
                     " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";

        string secondLog = "5.83.131.103 - petrova [03/Mar/2025:00:48:24 +0000]" +
                           " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";

        var processor = new LogLineProcessor(new DateTime(2025, 3, 1), new DateTime(2025, 3, 2), 
            new DateTime(2025, 3, 3), 
            new DateTime(2025, 3, 4));

        processor.ProcessLine(log);
        processor.ProcessLine(log);
        processor.ProcessLine(secondLog);

        Assert.Equal(2, processor.GetStats().RequestsAmount);
        Assert.Equal(1, processor.GetCompareStats().RequestsAmount);
    }
}