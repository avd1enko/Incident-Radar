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
            bool comparePeriods = false;
            if (radarSettings.CompareFrom != null || radarSettings.CompareTo != null)
            {
                comparePeriods = true;
            }
            var processor = new LogLineProcessor(radarSettings.From, radarSettings.To, radarSettings.CompareFrom, radarSettings.CompareTo);
            var logReader = new LogReader(radarSettings.InputPath, processor);
            await logReader.ReadInputAsync();
            LogStatsSnapshot? compareStats = null;
            string? firstPeriod = null;
            string? secondPeriod = null;

            if (comparePeriods)
            {
                compareStats = processor.GetCompareStats();

                string from = "";
                string to = "";
                string compareFrom = "";
                string compareTo= "";

                if (radarSettings.From is not null)
                {
                    from = radarSettings.From.Value.ToString("yyyy-MM-dd");
                }

                if (radarSettings.To is not null)
                {
                    to = radarSettings.To.Value.ToString("yyyy-MM-dd");
                }

                if (radarSettings.CompareFrom is not null)
                {
                    compareFrom = radarSettings.CompareFrom.Value.ToString("yyyy-MM-dd");
                }

                if (radarSettings.CompareTo is not null)
                {
                    compareTo = radarSettings.CompareTo.Value.ToString("yyyy-MM-dd");
                }

                firstPeriod = $"{from} : {to}";
                secondPeriod = $"{compareFrom} : {compareTo}";
            }

            var reportStats = new ReportStats(
                logReader.Sources,
                processor.ProcessedLinesCount,
                processor.MalformedLinesCount,
                processor.GetStats(),
                compareStats,
                firstPeriod,
                secondPeriod);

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
            
            if (comparePeriods && outputFormat != "markdown")
            {
                throw new ArgumentException("Period comparison supports only markdown");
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