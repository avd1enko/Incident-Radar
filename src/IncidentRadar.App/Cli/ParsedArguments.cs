namespace IncidentRadar.App.Cli;

public class ParsedArguments
{
    public string InputPath { get; set; }
    public string? OutputFormat { get; set; }
    public string? OutputPath { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }

    public ParsedArguments(string inputPath, string? outputFormat, string? outputPath, DateTime? from, DateTime? to )
    {
        InputPath = inputPath;
        OutputFormat = outputFormat;
        OutputPath = outputPath;
        From = from;
        To = to;
    }
    
}