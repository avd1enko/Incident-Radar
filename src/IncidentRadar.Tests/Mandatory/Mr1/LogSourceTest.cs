using IncidentRadar.App;
using IncidentRadar.App.IO;
using IncidentRadar.App.Processing;
using System.Net;
using System.Text;


namespace IncidentRadar.Tests.Mandatory.Mr1;

/// <summary>Обязательные тесты: источники логов.</summary>
public class LogSourceTest
{
    [Fact(DisplayName = "Локальный файл читается")]
    public async Task ReadsLocalFile()
    {
        string inputPath = "inputTest.log";
        string log = "5.83.131.103 - petrova [01/Mar/2025:00:48:24 +0000]" +
                    " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";

        await File.WriteAllTextAsync(inputPath, log);
        Assert.True(
            File.Exists(inputPath), "Не найден входной файл");
        string[] args =
        [
            "--path", inputPath
        ];
        var processor = new LogLineProcessor();
        var reader = new LogReader(inputPath, processor);
        await reader.ReadInputAsync();
        Assert.Equal(1, processor.ProcessedLinesCount);
    }

    [Fact(DisplayName = "Glob-маска: в отчёт попадают все подошедшие файлы")]
    public async Task ReadsAllFilesMatchingGlob()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDir);

        File.WriteAllText(Path.Combine(tempDir, "test.log"), "a");
        File.WriteAllText(Path.Combine(tempDir, "test1.log"), "a");
        File.WriteAllText(Path.Combine(tempDir, "notValid.txt"), "a");

        string inputPath = Path.Combine(tempDir, "*.log");
        var processor = new LogLineProcessor();
        var reader = new LogReader(inputPath, processor);
        await reader.ReadInputAsync();
        Directory.Delete(tempDir, true);

        Assert.Equal(2, reader.Sources.Count);
        Assert.Contains(Path.Combine(tempDir, "test.log"), reader.Sources);
        Assert.Contains(Path.Combine(tempDir, "test1.log"), reader.Sources);
    }

    [Fact(DisplayName = "Лог читается по URL")]
    public async Task ReadsRemoteFile()
    {
        const string serverAddress = "http://127.0.0.1:18763/";
        string log = "5.83.131.103 - petrova [01/Mar/2025:00:48:24 +0000]" +
                    " \"GET /api/v1/accounts HTTP/2.0\" 200 2124 \"-\" \"Debian APT-HTTP/1.3 (2.6.1)\"";

        string inputPath = serverAddress + "url.log";

        using var server = new HttpListener();
        server.Prefixes.Add(serverAddress);
        server.Start();

        Task serverTask = Task.Run(async () =>
            {
                HttpListenerContext context = await server.GetContextAsync();
                await using StreamWriter writer = new(context.Response.OutputStream);
                await writer.WriteLineAsync(log);
                await writer.FlushAsync();
                context.Response.Close();
            });

        var processor = new LogLineProcessor();
        var reader = new LogReader(inputPath, processor);

        await reader.ReadInputAsync();
        await serverTask;

        Assert.Equal(1, processor.ProcessedLinesCount);
        Assert.Contains(inputPath, reader.Sources);
    }

    [Fact(DisplayName = "URL вернул 404 -> exit code 2")]
    public async Task Remote404ExitsWithTwo()
    {
        const string serverAddress = "http://127.0.0.1:18763/";
        string inputPath = serverAddress + "url.log";

        using var server = new HttpListener();
        server.Prefixes.Add(serverAddress);
        server.Start();

        Task serverTask = Task.Run(async () =>
        {
            HttpListenerContext context = await server.GetContextAsync();
            context.Response.StatusCode = 404;
            context.Response.Close();
        });

        string[] args = ["--path", inputPath];
        int exitCode = await RadarApplication.RunAsync(args);
        await serverTask;

        Assert.Equal(2, exitCode);
    }
}