namespace IncidentRadar.App.Cli;

public class CliParser
{
    public ParsedArguments ParseArguments(string[] args)
    {
        string? inputPath = null;
        string? outputFormat = null;
        string? outputPath = null;
        DateTime? from = null;
        DateTime? to = null;
        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--path":
                case "-p":
                    inputPath = args[i+1];
                    i++;
                    break;
                case "--output-format":
                case "-f":
                     outputFormat = args[i+1];
                     i++;
                    break;
                case "--output-path":
                case "-o":
                    outputPath = args[i+1];
                    i++;
                    break;
                case "--from":
                    from = DateTime.Parse(args[i + 1]);
                    i++;
                    break;
                case "--to":
                    to = DateTime.Parse(args[i + 1]);
                    i++;
                    break;
            }
        }

        if (inputPath == null)
        {
            throw new ArgumentNullException(nameof(inputPath));
        }
        if (outputFormat != "json" && outputFormat != "markdown" &&  outputFormat != null)
        {
            throw new ArgumentException("Output format ust be either json or markdown",nameof(inputPath));
        }
        var parsedArguments = new ParsedArguments(inputPath, outputFormat, outputPath, from, to);
        return parsedArguments;
    }
}