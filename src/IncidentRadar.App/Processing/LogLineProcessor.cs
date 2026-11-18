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

    public LogStatsSnapshot GetStats() => new LogStatsSnapshot(
        _logStats.RequestsAmount,
        new ReadOnlyDictionary<int, int>(new Dictionary<int, int>(_logStats.ResponseCodesDistribution)),
        _logStats.TopResources.ToList().AsReadOnly(),
        _logStats.AvgResponseSize,
        _logStats.MaxResponseSize,
        _logStats.P95ResponseSize,
        _logStats.Protocols.ToList().AsReadOnly(), 
        new ReadOnlyDictionary<DayOfWeek, int>(new Dictionary<DayOfWeek, int>(_logStats.RequestsByDayOfWeek))
    );

    public LogLineProcessor(DateTime? startDate = null, DateTime? endDate = null)
    {
        _startDate = startDate;
        _endDate = endDate;
    }

    public void ProcessLine(string line)
    {
        ProcessedLinesCount++;
        try
        {
            var logRecord = LogLineParser.Parse(line);
            if (_startDate is not null && logRecord.TimeLocal.Date < _startDate)
            {
                return;
            }

            if (_endDate is not null && logRecord.TimeLocal.Date > _endDate)
            {
                return;
            }
            _logStats.AddToStats(logRecord);
        }
        catch (ArgumentException)
        {
            MalformedLinesCount++;
            Console.Error.WriteLine("WARN: skipped malformed log line");
        }
    }
}