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

    static bool IsHeaderRow(string[] values, Type classType)
    {
        var remainingProperties = classType.GetProperties()
            .Select(p => p.Name)
            .ToList();

        foreach (var value in values)
        {
            string? match = remainingProperties.FirstOrDefault(
                p => p.Equals(value, StringComparison.OrdinalIgnoreCase));

            if (match == null)
            {
                return false; // this column doesn't match any *unclaimed* property
            }

            remainingProperties.Remove(match);  
        }
        if(remainingProperties.Count > 0)
        {
            return false;
        }

        return true;
    }

    static PropertyInfo?[] MapColumnsToProperties(string[] headerValues, Type classType)
    {
        var properties = classType.GetProperties();
        var mapping = new PropertyInfo?[headerValues.Length];

        for (int i = 0; i < headerValues.Length; i++)
        {
            mapping[i] = properties.FirstOrDefault(
                p => p.Name.Equals(headerValues[i], StringComparison.OrdinalIgnoreCase));
            // System.Console.WriteLine(mapping[i]);
        }

        return mapping; // returns the mapping for the properties it correspond with wrt ordered csv values
    }

    // mapping if there is no header
    static PropertyInfo?[] MapColumnsToPosition(int columnCount, Type classType)
    {
        var properties = classType.GetProperties();
        var mapping = new PropertyInfo?[columnCount];

        for (int i = 0; i < columnCount; i++)
        {
            mapping[i] = i < properties.Length ? properties[i] : null;
        }
        return mapping;
    }

    static bool TryConvertValue(string value, Type targetType, out object? converted)
    {
        try
        {
            var converter = TypeDescriptor.GetConverter(targetType);
            converted = converter.ConvertFromString(value);
            return true;
        }
        catch(FormatException)
        {
            converted = null;
            return false;
        }
    }
}