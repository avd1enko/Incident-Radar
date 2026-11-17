namespace IncidentRadar.App.Domain;

public class ReportStats
{
    public IReadOnlyList<string> Files { get; }
    public int FilesCount => Files.Count;
    public int ProcessedLinesCount { get; }
    public int MalformedLinesCount { get; }
    public LogStatsSnapshot Stats { get; }

    public ReportStats(
        IReadOnlyList<string> files, int processedLinesCount,
        int malformedLinesCount, LogStatsSnapshot stats)
    {
        if (files is null)
        {
            throw new ArgumentNullException(nameof(files));
        }
        if (stats is null)
        {
            throw new ArgumentNullException(nameof(stats));
        }
        if (processedLinesCount < 0 || malformedLinesCount < 0 || stats.RequestsAmount < 0 || malformedLinesCount > processedLinesCount )
        {
            throw new ArgumentException("Wrong data for report");
        }

        Files = files.ToList().AsReadOnly();
        ProcessedLinesCount = processedLinesCount;
        MalformedLinesCount = malformedLinesCount;
        Stats = stats;
    }
}