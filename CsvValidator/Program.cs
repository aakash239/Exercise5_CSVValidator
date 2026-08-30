using System.ComponentModel;
using System.Reflection;

namespace CsvValidator;

partial class Program
{
    static readonly Type TypeClassWorkingWith = typeof(Person);
    static int Main(string[] args)
    {
        ValidateConsoleArgs(args);
        string csvPath = args[0];

        ValidateAndProcess(csvPath);
        return 0;
    }

    public static void ValidateAndProcess(string csvPath)
    {
        IEnumerator<string> lines = File.ReadLines(csvPath).GetEnumerator();

        ValidateCsvNotEmpty(lines);

        string firstLine = lines.Current;
        string[] firstLineValues = SplitCsvLine(firstLine);

        List<string> headerErrors = AreHeadersValid(firstLineValues, TypeClassWorkingWith);
        PropertyInfo[] mapping;

        mapping = MapColumnsToProperties(firstLineValues, TypeClassWorkingWith);
        int expectedColumnCount = mapping.Length;

        List<Person> people = [];
        List<CsvValidationError> errors = [];
        int lineNumber = 1;
        while (lines.MoveNext())
        {
            lineNumber++;
            string[] values = SplitCsvLine(lines.Current);
            if (values.Length != expectedColumnCount)
            {
                errors.Add(
                    new CsvValidationError(
                        lineNumber,
                        $"Expected {expectedColumnCount} columns, " +
                        $"but found {values.Length}."));

                continue;
            }

            Person person = new();

            bool rowIsValid = true;
            for (int i = 0; i < values.Length; i++)
            {
                PropertyInfo property = mapping[i];

                if (TryConvertValue(
                        values[i],
                        property.PropertyType,
                        out object? converted))
                {
                    property.SetValue(person, converted);
                }
                else
                {
                    rowIsValid = false;
                    errors.Add(
                     new CsvValidationError(
                         lineNumber,
                         $"Could not convert '{values[i]}' to {property.PropertyType.Name}."));
                }
            }
            if (rowIsValid)
            {
                people.Add(person);
            }

        }
        Console.WriteLine($"People processed: {people.Count}");

        if (errors.Count > 0)
        {
            foreach (var error in errors)
            {
                Console.WriteLine(
                    $"Line {error.LineNumber}: {error.Message}");
            }

        }
    }

    static bool TryConvertValue(
    string value,
    Type targetType,
    out object? converted)
    {
        try
        {
            var converter = TypeDescriptor.GetConverter(targetType);

            converted = converter.ConvertFromString(value);

            return true;
        }
        catch
        {
            converted = null;
            return false;
        }
    }
}