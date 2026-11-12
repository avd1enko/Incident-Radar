using IncidentRadar.App.Domain;
using IncidentRadar.App.Processing;

namespace IncidentRadar.Tests.Mandatory.Mr2;

/// <summary>Обязательные тесты: подсчёт статистики.</summary>
public class StatisticsTest
{
    [Fact(DisplayName = "Распределение кодов: 200,200,404,500,500,500 -> 200:2, 404:1, 500:3")]
    public void ResponseCodesAreCounted()
    {
        var logStats = new LogStats();
        var record200 = new LogRecord(
            "46.4.66.76", "-",
            new DateTimeOffset(2025, 3, 1, 0, 29, 6, TimeSpan.Zero),
            "GET", "/static/app.js", "HTTP/1.1",
            200, 449,
            "https://www.tbank.ru/", "Debian APT-HTTP/1.3 (2.6.1)");

        var record404 = new LogRecord(
            "37.26.93.214", "-",
            new DateTimeOffset(2025, 3, 1, 0, 47, 37, TimeSpan.Zero),
            "GET", "/api/v1/transfers", "HTTP/2.0",
            404, 764,
            "-", "curl/8.7.1");

        var record500 = new LogRecord(
            "46.4.66.76", "-",
            new DateTimeOffset(2025, 3, 1, 0, 31, 51, TimeSpan.Zero),
            "PUT", "/health", "HTTP/1.1",
            500, 6396,
            "-", "kube-probe/1.30");

        logStats.AddToStats(record200);
        logStats.AddToStats(record200);
        logStats.AddToStats(record404);
        logStats.AddToStats(record500);
        logStats.AddToStats(record500);
        logStats.AddToStats(record500);

        Assert.Equal(2, logStats.ResponseCodesDistribution[200]);
        Assert.Equal(1, logStats.ResponseCodesDistribution[404]);
        Assert.Equal(3, logStats.ResponseCodesDistribution[500]);
    }

    [Fact(DisplayName = "Top-10 ресурсов отсортирован по убыванию количества")]
    public void TopResourcesAreSortedDescending()
    {
        var processor = new LogLineProcessor();
        var resources = new Dictionary<string, int>
        {
            ["/resource-01"] = 10,
            ["/resource-02"] = 11,
            ["/resource-03"] = 12,
            ["/resource-04"] = 13,
            ["/resource-05"] = 20,
            ["/resource-06"] = 23,
            ["/resource-07"] = 25,
            ["/resource-08"] = 3,
            ["/resource-09"] = 2,
            ["/resource-10"] = 31,
            ["/resource-11"] = 1,
        };
        foreach (var (resource, count) in resources)
        {
            string log = "5.83.131.103 - petrova [01/Mar/2025:00:48:24 +0000]" +
                         $" \"GET {resource} HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";
            for (int i = 0; i < count; i++)
            {
                processor.ProcessLine(log);
            }
        }

        string[] expectedResources =
        [
            "/resource-10",
            "/resource-07",
            "/resource-06",
            "/resource-05",
            "/resource-04",
            "/resource-03",
            "/resource-02",
            "/resource-01",
            "/resource-08",
            "/resource-09"
        ];

        string[] actualResources = processor.GetStats()
            .TopResources
            .Select(pair => pair.Key)
            .ToArray();

        Assert.Equal(expectedResources, actualResources);
    }

    [Fact(DisplayName = "Размеры 100..500: average 300, max 500, p95 500")]
    public void ResponseSizeStatistics()
    {
        var processor = new LogLineProcessor();
        List<int> sizes = [100, 200, 300, 400, 500];

        foreach (var size in sizes)
        {
            string log = "5.83.131.103 - petrova [01/Mar/2025:00:48:24 +0000]" +
                         $" \"GET /api/v1/accounts HTTP/2.0\" 200 {size} \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";
            processor.ProcessLine(log);
        }

        Assert.Equal(300, processor.GetStats().AvgResponseSize);
        Assert.Equal(500, processor.GetStats().MaxResponseSize);
        Assert.Equal(500, processor.GetStats().P95ResponseSize);
    }

    [Fact(DisplayName = "Дробные значения округляются до 2 знаков после запятой")]
    public void FractionalValuesAreRoundedToTwoDecimals()
    {
        var processor = new LogLineProcessor();
        List<int> sizes = [100, 100, 101];

        foreach (var size in sizes)
        {
            string log = "5.83.131.103 - petrova [01/Mar/2025:00:48:24 +0000]" +
                         $" \"GET /api/v1/accounts HTTP/2.0\" 200 {size} \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";
            processor.ProcessLine(log);
        }
        Assert.Equal(100.33m, processor.GetStats().AvgResponseSize);
    }

    [Fact(DisplayName = "Выбранный метод расчёта p95 зафиксирован и воспроизводим")]
    public void P95MethodIsDocumentedAndStable()
    {
        var processor = new LogLineProcessor();

        foreach (int size in Enumerable.Range(1, 20))
        {
            string log = "5.83.131.103 - petrova [01/Mar/2025:00:48:24 +0000]" +
                         $" \"GET /api/v1/accounts HTTP/2.0\" 200 {size} \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";
            processor.ProcessLine(log);
        }

        // метод ближ ранга ceil(0.95*20) = 19
        Assert.Equal(19m, processor.GetStats().P95ResponseSize);
    }
}