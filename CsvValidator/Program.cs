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

        // If the columns.Length do not match, the csv file is Invalid by default 
        if (!ColumnCountMatches(firstLineValues, typeof(Person)))
        {
            Console.WriteLine($"Error: expected {typeof(Person).GetProperties().Length} columns, got {firstLineValues.Length}.");
           
            return 1;
        }

        bool isHeaderPresent = IsHeaderRow(firstLineValues, typeof(Person));

        if (isHeaderPresent)
        {
            headerValues = firstLineValues;
            Console.WriteLine("Header detected:");
            foreach (var h in headerValues)
            {
                Console.WriteLine($"  {h}");
            }
        }
        else
        {
            Console.WriteLine("No header detected — first line is data:");
            foreach (var v in firstLineValues)
            {
                Console.WriteLine($"  {v}");
            }
            // TODO: this row still needs to go through data validation later
        }

        // Remaining lines are always data rows, regardless of header or not
        while (lines.MoveNext())
        {
            Console.WriteLine($"Data row: {lines.Current}");
            // TODO: validate this row too, once validation exists
        }

        return 0;
    }
}