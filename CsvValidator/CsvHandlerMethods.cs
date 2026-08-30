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

    static void ValidateHeaders(string[] csvHeaders, Type classType)
    {   
        List<string> errors = [];
        var properties = classType.GetProperties();

        var duplicateHeaders = csvHeaders
            .GroupBy(h => h, StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key);

        foreach (var duplicateHeader in duplicateHeaders)
        {
            errors.Add($"Duplicate column: {duplicateHeader}");
        }
        
        List<string> expectedHeaders = properties
            .Select(property =>
                property.GetCustomAttribute<ColumnNameAttribute>()?.Name)
            .OfType<string>()
            .ToList();

        if(expectedHeaders.Count == 0)
        {
            throw new ArgumentException("Did not add headers to any property here!!!");
        }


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
        if(errors.Count > 0)
        {   Console.WriteLine("Header Invalid!");
            foreach(var error in errors)
            {
                Console.WriteLine(error);
            }

            throw new ArgumentException("CSV and ViewModel class donot match!!");
        }

        return;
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