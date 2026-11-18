using IncidentRadar.App.Domain;
namespace IncidentRadar.App.ReportFormatting;

public class ReportFormatter
{
    public static string Format(ReportStats reportStats, string outputFormat)
    {
        IReportFormatter formatter = outputFormat switch
        {
            "markdown" => new MarkdownReportFormatter(),
            "json" => new JsonReportFormatter(),
            "adoc" => new AdocReportFormatter(),
            _ => throw new ArgumentException("Unknown output format")
        };

        return formatter.Format(reportStats);
    }
}