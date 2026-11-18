namespace IncidentRadar.App.Domain;

public record LogStatsSnapshot(
        int RequestsAmount,
        IReadOnlyDictionary<int, int> ResponseCodesDistribution,
        IReadOnlyList<KeyValuePair<string, int>> TopResources,
        decimal AvgResponseSize,
        long MaxResponseSize,
        decimal P95ResponseSize,
        IReadOnlyList<string> Protocols,
        IReadOnlyDictionary<DayOfWeek, int> RequestsByDayOfWeek
    );