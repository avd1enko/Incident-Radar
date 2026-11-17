using IncidentRadar.App.Processing;

namespace IncidentRadar.Tests.Mandatory.Mr2;

/// <summary>Обязательные тесты: фильтрация по датам.</summary>
public class DateFilterTest
{
    [Fact(DisplayName = "Без --from и --to обрабатываются все записи")]
    public void NoFilterKeepsEverything()
    {
        var processor = new LogLineProcessor();
        string log1 = "5.83.131.103 - petrova [01/Mar/2025:00:48:24 +0000]" +
                     " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";

        string log2 = "5.83.131.111 - notPetrova [01/Mar/2025:00:48:24 +0000]" +
                     " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";

        processor.ProcessLine(log1);
        processor.ProcessLine(log2);

        Assert.Equal(2, processor.ProcessedLinesCount);
    }

    [Fact(DisplayName = "Только --from: открытая правая граница")]
    public void OnlyFromIsOpenEnded()
    {
        var processor = new LogLineProcessor(startDate: new DateTime(2025, 3, 2));
        string log1 = "5.83.131.103 - petrova [01/Mar/2025:00:48:24 +0000]" +
                      " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";

        string log2 = "5.83.131.111 - notPetrova [02/Mar/2025:00:48:24 +0000]" +
                      " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";

        string log3 = "5.83.131.111 - notPetrova [03/Mar/2025:00:48:24 +0000]" +
                      " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";

        processor.ProcessLine(log1);
        processor.ProcessLine(log2);
        processor.ProcessLine(log3);

        Assert.Equal(2, processor.GetStats().RequestsAmount);
    }

    [Fact(DisplayName = "Только --to: открытая левая граница")]
    public void OnlyToIsOpenEnded()
    {
        var processor = new LogLineProcessor(
            endDate: new DateTime(2025, 3, 2));

        string log1 = "5.83.131.103 - petrova [01/Mar/2025:00:48:24 +0000]" +
                      " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";

        string log2 = "5.83.131.111 - notPetrova [02/Mar/2025:00:48:24 +0000]" +
                      " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";

        string log3 = "5.83.131.111 - notPetrova [03/Mar/2025:00:48:24 +0000]" +
                      " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";

        processor.ProcessLine(log1);
        processor.ProcessLine(log2);
        processor.ProcessLine(log3);

        Assert.Equal(2, processor.GetStats().RequestsAmount);
    }

    [Fact(DisplayName = "Обе границы: период включительно")]
    public void BothBoundsAreInclusive()
    {
        var processor = new LogLineProcessor(startDate: new DateTime(2025, 3, 2),
            endDate: new DateTime(2025, 3, 3));

        string log1 = "5.83.131.103 - petrova [01/Mar/2025:00:48:24 +0000]" +
                      " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";

        string log2 = "5.83.131.111 - notPetrova [02/Mar/2025:00:48:24 +0000]" +
                      " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";

        string log3 = "5.83.131.111 - notPetrova [03/Mar/2025:00:48:24 +0000]" +
                      " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";

        string log4 = "5.83.131.111 - notPetrova [04/Mar/2025:00:48:24 +0000]" +
                      " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";

        processor.ProcessLine(log1);
        processor.ProcessLine(log2);
        processor.ProcessLine(log3);
        processor.ProcessLine(log4);

        Assert.Equal(2, processor.GetStats().RequestsAmount);
    }
}