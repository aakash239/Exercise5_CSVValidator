namespace CsvValidator;

public class CsvValidationError(int lineNumber, string message)
{
    public int LineNumber { get; } = lineNumber;
    public string Message { get; } = message;
}