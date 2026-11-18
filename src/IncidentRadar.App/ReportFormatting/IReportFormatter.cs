using IncidentRadar.App.Domain;

namespace IncidentRadar.App.ReportFormatting;

public interface IReportFormatter
{
    string Format(ReportStats reportStats);
}