namespace IncidentRadar.App.Domain;

public class ReportStats
{
    public IReadOnlyList<string> Files { get; }
    public int FilesCount => Files.Count;
    public int ProcessedLinesCount { get; }
    public int MalformedLinesCount { get; }
    public LogStatsSnapshot Stats { get; }
    public LogStatsSnapshot? CompareStats { get; }
    public string? FirstPeriod { get; }
    public string? SecondPeriod { get; }

    public ReportStats(
        IReadOnlyList<string> files, int processedLinesCount,
        int malformedLinesCount, LogStatsSnapshot stats, LogStatsSnapshot? compareStats = null, string? firstPeriod = null, string? secondPeriod = null)
    {
        if (files is null)
        {
            throw new ArgumentNullException(nameof(files));
        }
        if (stats is null)
        {
            throw new ArgumentNullException(nameof(stats));
        }
        if (processedLinesCount < 0 || malformedLinesCount < 0 || stats.RequestsAmount < 0 || malformedLinesCount > processedLinesCount)
        {
            throw new ArgumentException("Wrong data for report");
        }

        Files = files.ToList().AsReadOnly();
        ProcessedLinesCount = processedLinesCount;
        MalformedLinesCount = malformedLinesCount;
        Stats = stats;
        CompareStats = compareStats;
        FirstPeriod = firstPeriod;
        SecondPeriod = secondPeriod;
    }
}