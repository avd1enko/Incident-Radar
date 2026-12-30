using System.Text.Json;
using IncidentRadar.App.Domain;

namespace IncidentRadar.App.ReportFormatting;

public class JsonReportFormatter : IReportFormatter
{
    public string Format(ReportStats reportStats)
    {
        var report = new
        {
            files = reportStats.Files,
            filesCount = reportStats.FilesCount,
            processedLinesCount = reportStats.ProcessedLinesCount,
            malformedLinesCount = reportStats.MalformedLinesCount,
            totalRequestsCount = reportStats.Stats.RequestsAmount,
            responseSizeInBytes = new
            {
                average = reportStats.Stats.AvgResponseSize,
                max = reportStats.Stats.MaxResponseSize,
                p95 = reportStats.Stats.P95ResponseSize
            },
            resources = reportStats.Stats.TopResources.Select(pair => new
            {
                resource = pair.Key,
                count = pair.Value
            }),
            responseCodes = reportStats.Stats.ResponseCodesDistribution,
            protocols = reportStats.Stats.Protocols,
            requestsByDayOfWeek = reportStats.Stats.RequestsByDayOfWeek
        };
        return JsonSerializer.Serialize(report);
    }
}