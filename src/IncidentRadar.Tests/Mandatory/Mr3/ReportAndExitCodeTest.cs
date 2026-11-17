using System.Text.Json;
using IncidentRadar.App;

namespace IncidentRadar.Tests.Mandatory.Mr3;

/// <summary>Обязательные тесты: отчёты и коды возврата — blackbox-проверки CLI.</summary>
public class ReportAndExitCodeTest
{
    [Fact(DisplayName = "JSON-отчёт валиден и содержит все обязательные поля")]
    public async Task JsonReportIsValidAndComplete()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDir);

        string inputPath = Path.Combine(tempDir, "input.log");
        string outputPath = Path.Combine(tempDir, "report.json");

        string log = "5.83.131.103 - petrova [01/Mar/2025:00:48:24 +0000]" +
                     " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";

        try
        {
            await File.WriteAllTextAsync(inputPath, log);

            string[] args =
            [
                "--path", inputPath,
                "--output-format", "json",
                "--output-path", outputPath
            ];

            await RadarApplication.RunAsync(args);

            string json = await File.ReadAllTextAsync(outputPath);
            using JsonDocument document = JsonDocument.Parse(json);
            
            JsonElement report = document.RootElement;

            string[] fields =
            [
                "files",
                "filesCount",
                "processedLinesCount",
                "malformedLinesCount",
                "totalRequestsCount",
                "responseSizeInBytes",
                "resources",
                "responseCodes"
            ];

            foreach (string field in fields)
            {
                Assert.True(report.TryGetProperty(field, out _));
            }

            JsonElement sizes = report.GetProperty("responseSizeInBytes");

            Assert.True(sizes.TryGetProperty("average", out _));
            Assert.True(sizes.TryGetProperty("max", out _));
            Assert.True(sizes.TryGetProperty("p95", out _));
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }

    [Fact(DisplayName = "Markdown-отчёт содержит заголовок и таблицы")]
    public async Task MarkdownReportHasHeaderAndTables()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDir);

        string inputPath = Path.Combine(tempDir, "input.log");
        string outputPath = Path.Combine(tempDir, "report.md");

        string log = "5.83.131.103 - petrova [01/Mar/2025:00:48:24 +0000]" +
                     " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";

        try
        {
            await File.WriteAllTextAsync(inputPath, log);

            string[] args =
            [
                "--path", inputPath,
                "--output-format", "markdown",
                "--output-path", outputPath
            ];

            await RadarApplication.RunAsync(args);
            string report = await File.ReadAllTextAsync(outputPath);

            Assert.Contains("# Статистика nginx-логов", report);
            Assert.Contains("| Название |", report);
            Assert.Contains("| --- |", report);
            Assert.Contains("| Метрика | Значение |", report);
            Assert.Contains("| --- | --- |", report);
            Assert.Contains("| Количество запросов | 1 |", report);
            Assert.Contains("| /api/v1/accounts | 1 |", report);
            Assert.Contains("| 200 OK | 1 |", report);
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }

    [Fact(DisplayName = "Существующий файл отчёта не перезаписывается -> ошибка")]
    public async Task ExistingOutputFileIsNotOverwritten()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDir);

        string inputPath = Path.Combine(tempDir, "input.log");
        string outputPath = Path.Combine(tempDir, "report.json");

        string log = "5.83.131.103 - petrova [01/Mar/2025:00:48:24 +0000]" +
                     " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";
        try
        {
            await File.WriteAllTextAsync(inputPath, log);
            await File.WriteAllTextAsync(outputPath, "some text");

            string[] args =
            [
                "--path", inputPath,
                "--output-format", "json",
                "--output-path", outputPath
            ];

            int exitCode = await RadarApplication.RunAsync(args);
            string report = await File.ReadAllTextAsync(outputPath);

            Assert.Equal(2, exitCode);
            Assert.Equal("some text", report);
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }

    [Fact(DisplayName = "Успешный запуск -> exit code 0")]
    public async Task SuccessfulRunExitsWithZero()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDir);

        string inputPath = Path.Combine(tempDir, "input.log");
        string outputPath = Path.Combine(tempDir, "report.json");

        string log = "5.83.131.103 - petrova [01/Mar/2025:00:48:24 +0000]" +
                     " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";
        try
        {
            await File.WriteAllTextAsync(inputPath, log);

            string[] args =
            [
                "--path", inputPath,
                "--output-format", "json",
                "--output-path", outputPath
            ];

            int exitCode = await RadarApplication.RunAsync(args);

            Assert.Equal(0, exitCode);
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }

    [Fact(DisplayName = "Некорректное использование -> exit code 2, а не 1")]
    public async Task MisuseExitsWithTwoNotOne()
    {
        int exitCode = await RadarApplication.RunAsync([]);

        Assert.Equal(2, exitCode);
    }
}