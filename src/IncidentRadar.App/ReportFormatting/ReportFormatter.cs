using IncidentRadar.App.Domain;
namespace IncidentRadar.App.ReportFormatting;

public class ReportFormatter
{
    public static string Format(ReportStats reportStats, string outputFormat)
    {
        return outputFormat switch
        {
            "markdown" => MarkdownReportFormatter.Format(reportStats),
            "json" => JsonReportFormatter.Format(reportStats),
            // "adoc" => AdocReportFormatter.Format(reportStats),
            _ => throw new ArgumentException()
        };
    }
}