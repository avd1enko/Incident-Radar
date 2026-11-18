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
        
        return builder.ToString();
    }
}