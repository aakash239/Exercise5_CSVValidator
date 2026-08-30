using System.Reflection;

namespace CsvValidator;

partial class Program
{
    static int Main(string[] args)
    {
        ValidateConsoleArgs(args);
        string csvPath = args[0];

        var temp = ValidateAndProcess<Person>(csvPath);
        return 0;
    }

    public static List<T> ValidateAndProcess<T>(string csvPath) where T : new()
    {
        IEnumerator<string> lines = File.ReadLines(csvPath).GetEnumerator();

        ValidateCsvNotEmpty(lines);

        string firstLine = lines.Current;
        string[] firstLineValues = SplitCsvLine(firstLine);

        ValidateHeaders(firstLineValues, typeof(T));

        PropertyInfo[] mapping = MapColumnsToProperties(firstLineValues, typeof(T));
        return ProcessRows<T>(mapping, lines);
    }
}