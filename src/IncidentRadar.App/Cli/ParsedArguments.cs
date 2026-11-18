namespace IncidentRadar.App.Cli;

public class ParsedArguments
{
    public string InputPath { get; }
    public string? OutputFormat { get; }
    public string? OutputPath { get; }
    public DateTime? From { get; }
    public DateTime? To { get; }
    public DateTime? CompareFrom { get; }
    public DateTime? CompareTo { get; }

    public ParsedArguments(string inputPath, string? outputFormat, string? outputPath, DateTime? from, DateTime? to,  DateTime? compareFrom = null, DateTime? compareTo = null)
    {
        InputPath = inputPath;
        OutputFormat = outputFormat;
        OutputPath = outputPath;
        From = from;
        To = to;
        CompareFrom = compareFrom;
        CompareTo = compareTo;  
    }
}