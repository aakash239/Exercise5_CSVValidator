using System.ComponentModel;
using System.Reflection;

namespace CsvValidator;

partial class Program
{
    static void ValidateCsvNotEmpty<T>(IEnumerator<T> enumerator)
    {
        if (!enumerator.MoveNext())
        {
            throw new InvalidDataException("CSV file is empty.");
        }
    }
    static string[] SplitCsvLine(string line)
    {
        string[] parts = line.Split(',');

        for (int i = 0; i < parts.Length; i++)
        {
            parts[i] = parts[i].Trim();
        }

        return parts;
    }

    static List<string> AreHeadersValid(string[] csvHeaders, Type classType)
    {   
        var properties = classType.GetProperties();
        var expectedHeaders = properties
        .Select(property =>
            property.GetCustomAttribute<ColumnNameAttribute>()?.Name)
        .Where(name => name != null)
        .ToList();
        
        var remainingClassProperties = classType.GetProperties().ToList();
        List<string> errors = [];

        foreach (var expectedHeader in expectedHeaders)
        {
            bool exists = csvHeaders.Any(
                header => header.Equals(
                    expectedHeader,
                    StringComparison.OrdinalIgnoreCase));

            if (!exists)
            {
                errors.Add($"Missing required column: {expectedHeader}");
            }
        }

        foreach (var csvHeader in csvHeaders)
        {
            bool exists = expectedHeaders.Any(
                expectedHeader => expectedHeader.Equals(
                    csvHeader,
                    StringComparison.OrdinalIgnoreCase));

            if (!exists)
            {
                errors.Add($"Unknown column: {csvHeader}");
            }
        }

        return errors;
    }

    static PropertyInfo[] MapColumnsToProperties(string[] csvHeaders, Type classType)
    {
        var properties = classType.GetProperties();
        var mapping = new PropertyInfo[csvHeaders.Length];

        for (int i = 0; i < csvHeaders.Length; i++)
        {
            mapping[i] = properties.First(
                property =>
                {
                    var attr =
                        property.GetCustomAttribute<ColumnNameAttribute>();

                    return attr != null &&
                        attr.Name.Equals(
                            csvHeaders[i],
                            StringComparison.OrdinalIgnoreCase);
                });
        }

        return mapping;
    }

    
}