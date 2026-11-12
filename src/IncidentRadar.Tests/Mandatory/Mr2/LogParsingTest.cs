using IncidentRadar.App.Domain;
using IncidentRadar.App.Processing;

namespace IncidentRadar.Tests.Mandatory.Mr2;

/// <summary>Обязательные тесты: разбор строки лога.</summary>
public class LogParsingTest
{
    [Fact(DisplayName = "Эталонная строка разбирается на корректные поля")]
    public void ReferenceLineIsParsedCorrectly()
    {
        string log = "5.83.131.103 - petrova [01/Mar/2025:00:48:24 +0000]" +
                     " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";
        LogRecord correctLogModel = new LogRecord(
        "5.83.131.103",
        "petrova",
        new DateTimeOffset(2025, 3, 1, 0, 48, 24, TimeSpan.Zero),
        "GET",
        "/api/v1/accounts",
        "HTTP/2.0",
        200,
        2124,
        "-",
        "Debian APT-HTTP/1.3 (2.6.1)");

        var processedLog = LogLineParser.Parse(log);

        Assert.Equivalent(correctLogModel, processedLog, strict: true);
    }

    [Fact(DisplayName = "Метод, ресурс и протокол разбираются в три отдельных поля")]
    public void RequestIsSplitIntoThreeFields()
    {
        string log = "5.83.131.103 - petrova [01/Mar/2025:00:48:24 +0000]" +
                     " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";
        LogRecord correctLogModel = new LogRecord(
            "5.83.131.103",
            "petrova",
            new DateTimeOffset(2025, 3, 1, 0, 48, 24, TimeSpan.Zero),
            "GET",
            "/api/v1/accounts",
            "HTTP/2.0",
            200,
            2124,
            "-",
            "Debian APT-HTTP/1.3 (2.6.1)");

        var processedLog = LogLineParser.Parse(log);

        Assert.Equal("GET", processedLog.Method);
        Assert.Equal("/api/v1/accounts", processedLog.Resource);
        Assert.Equal("HTTP/2.0", processedLog.Protocol);
    }

    [Fact(DisplayName = "Битая строка пропускается с warning'ом, программа не падает")]
    public void MalformedLineIsSkippedWithWarning()
    {
        string invalidLog = "5.83.131.103abcdefgh" +
                     " \"/api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";
        using var stringWriter = new StringWriter();
        TextWriter originalError = Console.Error;
        var processor = new LogLineProcessor();
        try
        {
            Console.SetError(stringWriter);
            processor.ProcessLine(invalidLog);
        }
        finally
        {
            Console.SetError(originalError);
        }

        Assert.Contains("WARN: skipped malformed log line", stringWriter.ToString());
        Assert.Equal(0, processor.GetStats().RequestsAmount);
    }
}