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
            string reportText = ReportFormatter.Format(reportStats, radarSettings.OutputFormat!);
            Console.WriteLine(string.Join(", ", logReader.Sources));
            Console.WriteLine(logReader.Sources.Count);
            Console.WriteLine(processor.ProcessedLinesCount);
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