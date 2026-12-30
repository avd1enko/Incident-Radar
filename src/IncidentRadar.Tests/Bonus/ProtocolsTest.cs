using IncidentRadar.App.Processing;

namespace IncidentRadar.Tests.Bonus;

public class ProtocolsTest
{
    [Fact(DisplayName = "одинаковый протокол не добавляется дважды")]
    public void ProtocolsAreUnique()
    {
        string log = "5.83.131.103 - petrova [01/Mar/2025:00:48:24 +0000]" +
                            " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";

        var processor = new LogLineProcessor();

        processor.ProcessLine(log);
        processor.ProcessLine(log);

        var stats = processor.GetStats();

        Assert.Single(stats.Protocols);
        Assert.Contains("HTTP/2.0", stats.Protocols);
    }
}