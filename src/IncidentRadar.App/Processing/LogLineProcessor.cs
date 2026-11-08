namespace IncidentRadar.App.Processing;

public class LogLineProcessor : ILogLineProcessor
{
    public int ProcessedLinesCount { get; private set; }

    public void ProcessLine(string line)
    {
        ProcessedLinesCount++;
    }
}