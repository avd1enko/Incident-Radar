using IncidentRadar.App;
using IncidentRadar.App.Cli;

namespace IncidentRadar.Tests.Mandatory.Mr1;

/// <summary>Обязательные тесты: валидация аргументов командной строки.</summary>
public class CliValidationTest
{
    [Fact(DisplayName = "Не передан обязательный --path -> exit code 2")]
    public async Task MissingPathExitsWithTwo()
    {
        string[] args =
        [
            "--output-format", "json",
            "--output-path", "output.json"
        ];
        int exitCode = await RadarApplication.RunAsync(args);
        Assert.Equal(2, exitCode);
    }

    [Theory(DisplayName = "Неподдерживаемый --output-format -> exit code 2")]
    [InlineData("xml")]
    [InlineData("csv")]
    [InlineData("txt")]
    public async Task UnsupportedOutputFormatExitsWithTwo(string format)
    {
        string inputPath = "inputTest.log";
        await File.WriteAllTextAsync(inputPath, "");
        Assert.True(
            File.Exists(inputPath), "Не найден входной файл");
        string[] args =
        [
            "--path", inputPath,
            "--output-format", format,
            "--output-path", $"output.{format}"
        ];
        int exitCode = await RadarApplication.RunAsync(args);
        Assert.Equal(2, exitCode);
    }

    [Theory(DisplayName = "--from больше или равен --to -> exit code 2")]
    [InlineData("2025-03-11", "2024-03-11")]
    [InlineData("2025-03-11", "2025-03-11")]
    public async Task FromNotBeforeToExitsWithTwo(string from, string to)
    {
        string inputPath = "inputTest.log";
        await File.WriteAllTextAsync(inputPath, "");
        Assert.True(
            File.Exists(inputPath), "Не найден входной файл");

        string[] args =
        [
            "--path", inputPath,
            "--output-format", "json",
            "--output-path", "output.json",
            "--from", from,
            "--to", to
        ];
        int exitCode = await RadarApplication.RunAsync(args);
        Assert.Equal(2, exitCode);
    }

    [Fact(DisplayName = "Несуществующий локальный файл -> exit code 2")]
    public async Task MissingLocalFileExitsWithTwo()
    {
        string[] args =
        [
            "--path", "notExistingFile.log",
            "--output-format", "json",
            "--output-path", "output.json"
        ];
        int exitCode = await RadarApplication.RunAsync(args);
        Assert.Equal(2, exitCode);
    }

    [Fact(DisplayName = "Расширение файла отчёта не соответствует формату -> exit code 2")]
    public async Task OutputExtensionMismatchExitsWithTwo()
    {
        string inputPath = "inputTest.log";
        await File.WriteAllTextAsync(inputPath, "");
        Assert.True(
            File.Exists(inputPath), "Не найден входной файл");
        string[] args =
        [
            "--path", inputPath,
            "--output-format", "markdown",
            "--output-path", "output.json"
        ];
        int exitCode = await RadarApplication.RunAsync(args);
        Assert.Equal(2, exitCode);
    }
}