namespace IncidentRadar.App.Domain;

public class LogStats
{
    public int RequestsAmount { get; private set; } = 0;
    public Dictionary<int, int> ResponseCodesDistribution { get; private set; } = new Dictionary<int, int>();
    public Dictionary<string, int> ResourcesDistribution { get; private set; } = new Dictionary<string, int>();
    public Dictionary<DayOfWeek, int> RequestsByDayOfWeek { get; } = [];
    public HashSet<string> Protocols { get; } = [];

    public IEnumerable<KeyValuePair<string, int>> TopResources =>
        ResourcesDistribution
            .OrderByDescending(pair => pair.Value)
            .Take(10);

    private long _totalResponseSize;
    public decimal AvgResponseSize => RequestsAmount == 0 ? 0m : Math.Round((decimal)_totalResponseSize / RequestsAmount, 2);
    public long MaxResponseSize { get; private set; } = 0;

    public decimal P95ResponseSize
    {
        get
        {
            if (_responseSizes.Count == 0)
            {
                return 0m;
            }

            long[] sortedSizes = _responseSizes.Order().ToArray();
            int rank = (int)Math.Ceiling(0.95m * sortedSizes.Length);

            return sortedSizes[rank - 1];
        }
    }

    private readonly List<long> _responseSizes = [];


    public void AddToStats(LogRecord logRecord)
    {
        AddRequest();
        AddResponseCode(logRecord.StatusCode);
        AddResource(logRecord.Resource);
        _totalResponseSize += logRecord.ResponseSize;
        MaxResponseSize = Math.Max(MaxResponseSize, logRecord.ResponseSize);
        _responseSizes.Add(logRecord.ResponseSize);
        Protocols.Add(logRecord.Protocol);
        DayOfWeek day = logRecord.TimeLocal.DayOfWeek;

        if (!RequestsByDayOfWeek.ContainsKey(day))
        {
            RequestsByDayOfWeek[day] = 0;
        }

        RequestsByDayOfWeek[day]++;
    }

    private void AddRequest()
    {
        RequestsAmount += 1;
    }

    private void AddResponseCode(int code)
    {
        if (!ResponseCodesDistribution.ContainsKey(code))
        {
            ResponseCodesDistribution[code] = 0;
        }

        ResponseCodesDistribution[code]++;
    }

    private void AddResource(string resource)
    {
        if (!ResourcesDistribution.ContainsKey(resource))
        {
            ResourcesDistribution[resource] = 0;
        }

        ResourcesDistribution[resource]++;
    }
}