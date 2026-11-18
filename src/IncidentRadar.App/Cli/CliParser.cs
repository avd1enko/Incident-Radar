namespace IncidentRadar.App.Cli;

public class CliParser
{
    public ParsedArguments ParseArguments(string[] args)
    {
        if (args.Length % 2 != 0)
        {
            throw new ArgumentException("Arguments must be provided in pairs");
        }

        string? inputPath = null;
        string? outputFormat = null;
        string? outputPath = null;
        DateTime? from = null;
        DateTime? to = null;
        DateTime? compareFrom = null;
        DateTime? compareTo = null;
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i + 1].StartsWith("--"))
            {
                throw new ArgumentException("Each flag must have an argument value");
            }

            switch (args[i])
            {
                case "--path":
                case "-p":
                    inputPath = args[i + 1];
                    i++;
                    break;
                case "--output-format":
                case "-f":
                    outputFormat = args[i + 1];
                    i++;
                    break;
                case "--output-path":
                case "-o":
                    outputPath = args[i + 1];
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
                case "--compare-from":
                    compareFrom = DateTime.Parse(args[i + 1]);
                    i++;
                    break;

                case "--compare-to":
                    compareTo = DateTime.Parse(args[i + 1]);
                    i++;
                    break;
                
                default:
                    throw new ArgumentException($"Unknown argument {args[i]}");
            }
        }

        if (from is not null && to is not null && from >= to)
        {
            throw new ArgumentException("From must be earlier than To");
        }
        if (compareFrom is not null &&
            compareTo is not null &&
            compareFrom >= compareTo)
        {
            throw new ArgumentException("compareFrom must be earlier than compareTo");
        }

        if (inputPath == null || string.IsNullOrWhiteSpace(inputPath) || inputPath == "")
        {
            throw new ArgumentException("Path is required");
        }

        string? outputExtension = Path.GetExtension(outputPath);
        if (outputFormat != "json" && outputFormat != "markdown" && outputFormat != "adoc" && outputFormat != null)
        {
            throw new ArgumentException("Output format must be either json, markdown or adoc", nameof(outputFormat));
        }

        if (outputPath is not null)
        {

            if (outputFormat == "json" && outputExtension != ".json")
            {
                throw new ArgumentException("Output file extension must be same as output format (json - .json)");
            }

            if (outputFormat == "markdown" && outputExtension != ".md")
            {
                throw new ArgumentException("Output file extension must be same as output format (markdown - .md)");
            }
            
            if (outputFormat == "adoc" && outputExtension != ".adoc")
            {
                throw new ArgumentException(
                    "Output file extension must be same as output format (adoc - .adoc)");
            }
        }

        var parsedArguments = new ParsedArguments(inputPath, outputFormat, outputPath, from, to, compareFrom, compareTo);
        return parsedArguments;
    }
}