using System.ComponentModel;
using System.Reflection;

namespace CsvValidator;

partial class Program
{
    public static List<T> ProcessRows<T>(PropertyInfo[] mapping, IEnumerator<string> lines) where T : new()
    {
        int expectedColumnCount = mapping.Length;

        List<T> validList = [];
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

            var objT = new T();

            bool rowIsValid = true;
            for (int i = 0; i < values.Length; i++)
            {
                PropertyInfo property = mapping[i];

                if (TryConvertValue(values[i], property.PropertyType, out object? converted))
                {
                    property.SetValue(objT, converted);
                }
                else
                {
                    rowIsValid = false;
                    errors.Add(
                     new CsvValidationError(lineNumber,
                        $"Could not convert '{values[i]}' to {property.PropertyType.Name}."));
                }
            }
            if (rowIsValid)
            {
                validList.Add(objT);
            }

        }
        if (errors.Count > 0)
        {
            Console.Write("Not all processing was Error Free...");
            foreach (var error in errors)
            {
                Console.WriteLine(
                    $"Line {error.LineNumber}: {error.Message}");
            }
        }
        return validList;
    }

    static bool TryConvertValue(string value, Type targetType, out object? converted)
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