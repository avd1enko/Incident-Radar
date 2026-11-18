using System.Net;
using System.Text;
using IncidentRadar.App.Domain;

namespace IncidentRadar.App.ReportFormatting;

public class MarkdownReportFormatter : IReportFormatter
{
    public string Format(ReportStats reportStats)
    {
        var builder = new StringBuilder();

        builder.AppendLine("# Статистика nginx-логов");

        builder.AppendLine("## Источники");
        builder.AppendLine();
        builder.AppendLine("| Название |");
        builder.AppendLine("| --- |");
        foreach (string file in reportStats.Files)
        {
            builder.AppendLine($"| {file} |");
        }

        builder.AppendLine();
        builder.AppendLine("## Общая информация");
        builder.AppendLine();
        builder.AppendLine("| Метрика | Значение |");
        builder.AppendLine("| --- | --- |");
        builder.AppendLine($"| Количество источников | {reportStats.FilesCount} |");
        builder.AppendLine($"| Прочитано строк | {reportStats.ProcessedLinesCount} |");
        builder.AppendLine($"| Некорректных строк | {reportStats.MalformedLinesCount} |");
        builder.AppendLine($"| Количество запросов | {reportStats.Stats.RequestsAmount} |");
        builder.AppendLine();

        builder.AppendLine("## Размер ответа в байтах");
        builder.AppendLine();
        builder.AppendLine("| Метрика | Значение |");
        builder.AppendLine("| --- | --- |");
        builder.AppendLine($"| Средний | {reportStats.Stats.AvgResponseSize:F2} |");
        builder.AppendLine($"| Максимальный | {reportStats.Stats.MaxResponseSize} |");
        builder.AppendLine($"| p95 | {reportStats.Stats.P95ResponseSize:F2} |");
        builder.AppendLine();

        builder.AppendLine("## Топ ресурсов");
        builder.AppendLine();
        builder.AppendLine("| Метрика | Значение |");
        builder.AppendLine("| --- | --- |");
        foreach (var pair in reportStats.Stats.TopResources)
        {
            builder.AppendLine($"| {pair.Key} | {pair.Value} |");
        }

        builder.AppendLine();
        builder.AppendLine("## Коды ответа");
        builder.AppendLine();
        builder.AppendLine("| Метрика | Значение |");
        builder.AppendLine("| --- | --- |");
        foreach (var pair in reportStats.Stats.ResponseCodesDistribution)
        {
            builder.AppendLine($"| {pair.Key} {(HttpStatusCode)pair.Key} | {pair.Value} |");
        }
        builder.AppendLine();
        builder.AppendLine("## Протоколы");
        builder.AppendLine();
        builder.AppendLine("| Название |");
        builder.AppendLine("| --- |");

        foreach (string protocol in reportStats.Stats.Protocols)
        {
            builder.AppendLine($"| {protocol} |");
        }
        
        builder.AppendLine();
        builder.AppendLine("## Кол-во запросов по дням недели");
        builder.AppendLine();
        builder.AppendLine("| День | Количество запросов |");
        builder.AppendLine("| --- | --- |");

        foreach (var pair in reportStats.Stats.RequestsByDayOfWeek)
        {
            builder.AppendLine($"| {pair.Key} | {pair.Value} |");
        }
        
        if (reportStats.CompareStats is not null)
        {
            LogStatsSnapshot first = reportStats.Stats;
            LogStatsSnapshot second = reportStats.CompareStats;

            builder.AppendLine();
            builder.AppendLine("## Сравнение периодов");
            builder.AppendLine();
            builder.AppendLine($"Первый период: {reportStats.FirstPeriod}");
            builder.AppendLine();
            builder.AppendLine($"Второй период: {reportStats.SecondPeriod}");
            builder.AppendLine();
            builder.AppendLine("| Метрика | Первый период | Второй период | Разница |");
            builder.AppendLine("| --- | --- | --- | --- |");
            builder.AppendLine(
                $"| Количество запросов | {first.RequestsAmount} | {second.RequestsAmount} | {second.RequestsAmount - first.RequestsAmount} |");
            builder.AppendLine(
                $"| Средний размер ответа | {first.AvgResponseSize:F2} | {second.AvgResponseSize:F2} | {second.AvgResponseSize - first.AvgResponseSize:F2} |");
            builder.AppendLine(
                $"| Максимальный размер ответа | {first.MaxResponseSize} | {second.MaxResponseSize} | {second.MaxResponseSize - first.MaxResponseSize} |");
            builder.AppendLine(
                $"| p95 | {first.P95ResponseSize:F2} | {second.P95ResponseSize:F2} | {second.P95ResponseSize - first.P95ResponseSize:F2} |");

            builder.AppendLine();
            builder.AppendLine("### Коды ответа");
            builder.AppendLine();
            builder.AppendLine("| Код | Первый период | Второй период | Разница |");
            builder.AppendLine("| --- | --- | --- | --- |");

            var codes = first.ResponseCodesDistribution.Keys
                .Union(second.ResponseCodesDistribution.Keys);

            foreach (int code in codes)
            {
                first.ResponseCodesDistribution.TryGetValue(code, out int firstCount);
                second.ResponseCodesDistribution.TryGetValue(code, out int secondCount);

                builder.AppendLine(
                    $"| {code} | {firstCount} | {secondCount} | {secondCount - firstCount} |");
            }
        }
        
        return builder.ToString();
    }
}