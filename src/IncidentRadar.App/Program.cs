using IncidentRadar.App.Cli;
using IncidentRadar.App.IO;
using IncidentRadar.App.Processing;
if (args.Length == 0)
{
    throw new ArgumentException("Must have some arguments", nameof(args));
}


var parser = new CliParser();
ParsedArguments radarSettings = parser.ParseArguments(args);

var processor = new LogLineProcessor();
var logReader = new LogReader(radarSettings.InputPath, processor);
await logReader.ReadInputAsync();
Console.WriteLine(string.Join(", ", logReader.Sources));
Console.WriteLine(logReader.Sources.Count);
Console.WriteLine(processor.ProcessedLinesCount);

