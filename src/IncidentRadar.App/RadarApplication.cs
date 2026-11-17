using IncidentRadar.App.Cli;
using IncidentRadar.App.Domain;
using IncidentRadar.App.IO;
using IncidentRadar.App.Processing;
using IncidentRadar.App.ReportFormatting;

namespace IncidentRadar.App;

public static class RadarApplication
{
    public static async Task<int> RunAsync(string[] args)
    {
        try
        {
            if (args.Length == 0)
            {
                throw new ArgumentException("Must have some arguments", nameof(args));
            }

            var parser = new CliParser();
            ParsedArguments radarSettings = parser.ParseArguments(args);

            var processor = new LogLineProcessor(radarSettings.From, radarSettings.To);
            var logReader = new LogReader(radarSettings.InputPath, processor);
            await logReader.ReadInputAsync();
            var reportStats = new ReportStats(
                logReader.Sources,
                processor.ProcessedLinesCount,
                processor.MalformedLinesCount,
                processor.GetStats()
                );

            string outputFormat;

            if (radarSettings.OutputPath is not null)
            {
                if (radarSettings.OutputPath.EndsWith(".md"))
                {
                    outputFormat = "markdown";
                }
                else if (radarSettings.OutputPath.EndsWith(".json"))
                {
                    outputFormat = "json";
                }
                else if (radarSettings.OutputPath.EndsWith(".adoc"))
                {
                    outputFormat = "adoc";
                }
                else
                {
                    throw new ArgumentException($"Unknown output file format {radarSettings.OutputPath}");
                }
                
            }
            else
            {
                outputFormat = radarSettings.OutputFormat ?? "markdown";
            }
            
            string reportText = ReportFormatter.Format(reportStats, outputFormat);
            if (radarSettings.OutputPath is not null)
            {
                if (File.Exists(radarSettings.OutputPath))
                {
                    throw new IOException("File already exists");
                }
                await File.WriteAllTextAsync(radarSettings.OutputPath, reportText);
            }
            else
            {
                Console.WriteLine(reportText);
            }

            return 0;
        }
        catch (Exception ex) when (
            ex is ArgumentException or FormatException or IOException or HttpRequestException)
        {
            Console.Error.WriteLine(ex.Message);
            return 2;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.Message);
            return 1;
        }
    }
}