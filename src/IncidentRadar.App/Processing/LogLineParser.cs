using IncidentRadar.App.Domain;

namespace IncidentRadar.App.Processing;

public static class LogLineParser
{
    public static LogRecord Parse(string line)
    {
        List<char> stopSymbols = [' ', '[', '"'];
        List<string> lineParts = [];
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
                        lineParts.Add(line[fieldStart..start]);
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
                        throw new ArgumentException();
                    }

                    lineParts.Add(line[(start + 1)..innerIndex]);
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
                        throw new ArgumentException();
                    }

                    lineParts.Add(line[(start + 1)..innerIndex]);
                    start = innerIndex;
                    i = innerIndex;
                    fieldStart = innerIndex + 1;
                }
            }
            start++;
        }

        var logRecord = CreateLogRecord(lineParts);
        return logRecord;
    }

    private static LogRecord CreateLogRecord(List<string> lineParts)
    {
        if (lineParts.Count != 9)
        {
            throw new ArgumentException();
        }

        string ip = lineParts[0];
        string dash = lineParts[1];
        string remoteUser = lineParts[2];
        string timestamp = lineParts[3];
        int separatorIndex = timestamp.IndexOf(':');

        if (separatorIndex < 0)
        {
            throw new ArgumentException();
        }

        string normalizedTimestamp =
            timestamp[..separatorIndex] + " " + timestamp[(separatorIndex + 1)..];

        if (!DateTimeOffset.TryParse(normalizedTimestamp, out DateTimeOffset dateTimeOffset))
        {
            throw new ArgumentException();
        }

        string[] request = lineParts[4].Split(" ");
        if (request.Length != 3)
        {
            throw new ArgumentException();
        }

        (string method, string resource, string protocol) = (request[0], request[1], request[2]);

        if (!int.TryParse(lineParts[5], out var statusCode))
        {
            throw new ArgumentException();
        }

        if (!long.TryParse(lineParts[6], out var responseSize))
        {
            throw new ArgumentException();
        }

        string httpReferer = lineParts[7];
        string httpUserAgent = lineParts[8];

        var logRecord = new LogRecord(
            ip,
            remoteUser,
            dateTimeOffset,
            method,
            resource,
            protocol,
            statusCode,
            responseSize,
            httpReferer,
            httpUserAgent
        );

        return logRecord;
    }
}