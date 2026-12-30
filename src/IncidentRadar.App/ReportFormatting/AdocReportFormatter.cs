using System.Net;
using System.Text;
using IncidentRadar.App.Domain;

namespace IncidentRadar.App.ReportFormatting;

public class AdocReportFormatter : IReportFormatter
{
    public string Format(ReportStats reportStats)
    {
        var builder = new StringBuilder();

        builder.AppendLine("= Статистика nginx-логов");
        builder.AppendLine();

        builder.AppendLine("== Источники");
        builder.AppendLine();

        foreach (string file in reportStats.Files)
        {
            builder.AppendLine($"* {file}");
        }

        builder.AppendLine();
        builder.AppendLine("== Общая информация");
        builder.AppendLine();
        builder.AppendLine($"* Количество источников: {reportStats.FilesCount}");
        builder.AppendLine($"* Прочитано строк: {reportStats.ProcessedLinesCount}");
        builder.AppendLine($"* Некорректных строк: {reportStats.MalformedLinesCount}");
        builder.AppendLine($"* Количество запросов: {reportStats.Stats.RequestsAmount}");

        builder.AppendLine();
        builder.AppendLine("== Размер ответа в байтах");
        builder.AppendLine();
        builder.AppendLine($"* Средний: {reportStats.Stats.AvgResponseSize:F2}");
        builder.AppendLine($"* Максимальный: {reportStats.Stats.MaxResponseSize}");
        builder.AppendLine($"* p95: {reportStats.Stats.P95ResponseSize:F2}");

        builder.AppendLine();
        builder.AppendLine("== Топ ресурсов");
        builder.AppendLine();

        foreach (var pair in reportStats.Stats.TopResources)
        {
            builder.AppendLine($"* {pair.Key}: {pair.Value}");
        }

        builder.AppendLine();
        builder.AppendLine("== Коды ответа");
        builder.AppendLine();

        foreach (var pair in reportStats.Stats.ResponseCodesDistribution)
        {
            builder.AppendLine($"* {pair.Key} {(HttpStatusCode)pair.Key}: {pair.Value}");
        }

        builder.AppendLine();
        builder.AppendLine("== Протоколы");
        builder.AppendLine();

        foreach (string protocol in reportStats.Stats.Protocols)
        {
            builder.AppendLine($"* {protocol}");
        }

        builder.AppendLine();
        builder.AppendLine("== Кол-во запросов по дням недели");
        builder.AppendLine();

        foreach (var pair in reportStats.Stats.RequestsByDayOfWeek)
        {
            builder.AppendLine($"* {pair.Key}: {pair.Value}");
        }

        return builder.ToString();
    }
}