using System.Collections;

namespace CsvValidator;

partial class Program
{
    static int Main(string[] args)
    {
        // string ErrorMessage;
        // if (!AreConsoleArgsValid(args, out ErrorMessage))
        // {
        //     throw new ArgumentException($"Errro: {ErrorMessage}");
        //     // return 1;
        // }

        ValidateConsoleArgs(args);

        string csvPath = args[0];
        IEnumerator<string> lines = File.ReadLines(csvPath).GetEnumerator();

        ValidateCsvNotEmpty(lines);

        string firstLine = lines.Current;
        string[] firstLineValues = SplitCsvLine(firstLine);
        bool isHeaderPresent = IsHeaderRow(firstLineValues, typeof(Person));

        if (isHeaderPresent)
        {
            var mapping = MapColumnsToProperties(firstLineValues, typeof(Person));
            string[]? headerValues = firstLineValues;
            Console.WriteLine("Header detected:");
        }
        else
        {
            var mapping = MapColumnsToPosition(firstLineValues.Length, typeof(Person));
            Console.WriteLine("Header not detected!");
        }

        return 0;
    }
}