namespace CsvValidator;

partial class Program
{
    static readonly int ExpectedArgumentCount = 1;
    static readonly string CsvFileExtension = "csv";

    static int Main(string[] args)
    {
        if (!AreConsoleArgsValid(args))
        {
            return 1;
        }

        string csvPath = args[0];
        string[]? headerValues = null;

        var lines = File.ReadLines(csvPath).GetEnumerator();

        if (!lines.MoveNext())
        {
            Console.WriteLine("Error: CSV file is empty.");
            return 1;
        }

        string firstLine = lines.Current;
        string[] firstLineValues = SplitCsvLine(firstLine);
        bool isHeaderPresent = IsHeaderRow(firstLineValues, typeof(Person));

        if (isHeaderPresent)
        {
            var mapping = MapColumnsToProperties(firstLineValues, typeof(Person));
            headerValues = firstLineValues;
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