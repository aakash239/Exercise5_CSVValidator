namespace CsvValidator;

public class CsvValidationError
{
    public int LineNumber { get; }
    public string Message { get; }

    public CsvValidationError(int lineNumber, string message)
    {
        LineNumber = lineNumber;
        Message = message;
    }
}