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
        await File.WriteAllTextAsync(inputPath, "hello :)");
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
    public void ReadsRemoteFile()
    {
        const string serverAddress = "http://127.0.0.1:18763/";
        string inputPath = serverAddress + "url.log";

        using var server = new HttpListener();
        server.Prefixes.Add(serverAddress);
        server.Start();
    }

    [Fact(DisplayName = "URL вернул 404 -> exit code 2",
          Skip = "MR1: реализуй тест и удали эту строку")]
    public void Remote404ExitsWithTwo()
    {
        Assert.Fail("Тест не реализован");
    }
}