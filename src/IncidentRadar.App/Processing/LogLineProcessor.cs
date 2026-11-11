using IncidentRadar.App.Domain;

namespace IncidentRadar.App.Processing;

public class LogLineProcessor : ILogLineProcessor
{
    public int ProcessedLinesCount { get; private set; }

    public void ProcessLine(string line)
    {
        List<char> stopSymbols = [' ', '[', '"'];
        List<string> parsed = [];
        int start = 1;
        int fieldStart = 0;
        for (int i = 0; i < line.Length; i++)
        {
            if (start < line.Length)
            {
                char curSym = line[start];
                if (stopSymbols.Contains(curSym))
                {
                    if (fieldStart < start)
                    {
                        parsed.Add(line[fieldStart..start]);
                    }

                    i = start;
                    fieldStart = start + 1;
                }

                if (curSym == '[')
                {
                    int innerIndex = start + 1;
                    while (innerIndex < line.Length && line[innerIndex] != ']')
                    {
                        innerIndex++;
                    }

                    if (innerIndex == line.Length)
                    {
                        return;
                    }

                    parsed.Add(line[(start + 1)..innerIndex]);
                    start = innerIndex;
                    i = innerIndex;
                    fieldStart = innerIndex + 1;
                }

                if (curSym == '"')
                {
                    int innerIndex = start + 1;
                    while (innerIndex < line.Length && line[innerIndex] != '"')
                    {
                        innerIndex++;
                    }

                    if (innerIndex == line.Length)
                    {
                        return;
                    }

                    parsed.Add(line[(start + 1)..innerIndex]);
                    start = innerIndex;
                    i = innerIndex;
                    fieldStart = innerIndex + 1;
                }
            }

            start++;
        }

        if (fieldStart < line.Length)
        {
            parsed.Add(line[fieldStart..]);
        }
    }
}