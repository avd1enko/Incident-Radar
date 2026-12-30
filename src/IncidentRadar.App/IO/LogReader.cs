using IncidentRadar.App.Processing;
using System.IO;


namespace IncidentRadar.App.IO;

public class LogReader
{
    private string InputPath { get; }

    private string Extension
    {
        get
        {
            if (GetPathType() == "URL")
            {
                var uri = new Uri(InputPath);
                return Path.GetExtension(uri.AbsolutePath);
            }

            return Path.GetExtension(InputPath);
        }
    }

    private readonly ILogLineProcessor _processor;
    private readonly List<string> _sources = [];
    public IReadOnlyList<string> Sources => _sources;

    public LogReader(string inputPath, ILogLineProcessor processor)
    {
        InputPath = inputPath;
        if (Extension != ".log" && Extension != ".txt")
        {
            throw new ArgumentException("Invalid input file format");
        }

        _processor = processor;
    }

    public async Task ReadInputAsync()
    {
        string pathType = GetPathType();
        if (pathType == "URL")
        {
            await ReadUrlAsync();
            _sources.Add(InputPath);
        }
        else if (pathType == "glob")
        {
            await ReadGlobAsync();
        }

        else if (pathType == "file")
        {
            await ReadFileAsync(InputPath);
            _sources.Add(InputPath);
        }
    }

    private string GetPathType()
    {
        if (InputPath.StartsWith("http"))
        {
            return "URL";
        }

        if (InputPath.Contains('*') || InputPath.Contains('?'))
        {
            return "glob";
        }

        return "file";
    }

    private async Task ReadUrlAsync()
    {
        using var client = new HttpClient();

        using HttpResponseMessage response = await client.GetAsync(InputPath, HttpCompletionOption.ResponseHeadersRead);
        response.EnsureSuccessStatusCode();
        using Stream stream = await response.Content.ReadAsStreamAsync();
        using var reader = new StreamReader(stream);

        await ProcessLinesAsync(reader);
    }

    private async Task ReadGlobAsync()
    {
        string? directory = Path.GetDirectoryName(InputPath);
        string searchPattern = Path.GetFileName(InputPath);
        if (string.IsNullOrEmpty(directory))
        {
            directory = ".";
        }

        string[] matchingFiles = Directory.GetFiles(directory, searchPattern);
        if (matchingFiles.Length == 0)
        {
            throw new FileNotFoundException($"No files be {InputPath}");
        }

        foreach (var filePath in matchingFiles)
        {
            await ReadFileAsync(filePath);
            _sources.Add(filePath);
        }
    }

    private async Task ProcessLinesAsync(StreamReader reader)
    {
        string? line;
        while ((line = await reader.ReadLineAsync()) is not null)
        {
            _processor.ProcessLine(line);
        }
    }

    private async Task ReadFileAsync(string path)
    {
        try
        {
            using var reader = new StreamReader(path);
            await ProcessLinesAsync(reader);
        }
        catch (IOException)
        {
            throw new IOException($"Failed to read log file from {path}");
        }
    }
}