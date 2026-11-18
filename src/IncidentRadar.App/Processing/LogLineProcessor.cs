using System.Collections.ObjectModel;
using IncidentRadar.App.Domain;

namespace IncidentRadar.App.Processing;

public class LogLineProcessor : ILogLineProcessor
{
    public int ProcessedLinesCount { get; private set; }
    public int MalformedLinesCount { get; private set; }
    private readonly LogStats _logStats = new LogStats();
    private readonly DateTime? _startDate;
    private readonly DateTime? _endDate;
    private readonly LogStats _compareStats = new LogStats();
    private readonly DateTime? _compareFrom;
    private readonly DateTime? _compareTo;
    public LogStatsSnapshot GetStats() => CreateSnapshot(_logStats);

    public LogStatsSnapshot GetCompareStats() => CreateSnapshot(_compareStats);

    private static LogStatsSnapshot CreateSnapshot(LogStats stats)
    {
        return new LogStatsSnapshot(
            stats.RequestsAmount,
            new ReadOnlyDictionary<int, int>(
                new Dictionary<int, int>(stats.ResponseCodesDistribution)),
            stats.TopResources.ToList().AsReadOnly(),
            stats.AvgResponseSize,
            stats.MaxResponseSize,
            stats.P95ResponseSize,
            stats.Protocols.ToList().AsReadOnly(),
            new ReadOnlyDictionary<DayOfWeek, int>(
                new Dictionary<DayOfWeek, int>(stats.RequestsByDayOfWeek))
        );
    }
    
    public LogLineProcessor(DateTime? startDate = null, DateTime? endDate = null, DateTime? compareFrom = null, DateTime? compareTo = null)
    {
        _startDate = startDate;
        _endDate = endDate;
        _compareFrom = compareFrom;
        _compareTo = compareTo;
    }

    public void ProcessLine(string line)
    {
        ProcessedLinesCount++;
        try
        {
            var logRecord = LogLineParser.Parse(line);
            DateTime date = logRecord.TimeLocal.Date;
            
            if ((_startDate is null || date >= _startDate) && (_endDate is null || date <= _endDate))
            {
                _logStats.AddToStats(logRecord);
            }

            if (_compareFrom is not null || _compareTo is not null)
            {
                if ((_compareFrom is null || date >= _compareFrom) && (_compareTo is null || date <= _compareTo))
                {
                    _compareStats.AddToStats(logRecord);
                }
            }
        }
        catch (ArgumentException)
        {
            MalformedLinesCount++;
            Console.Error.WriteLine("WARN: skipped malformed log line");
        }
    }
}