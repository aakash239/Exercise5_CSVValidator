namespace CsvValidator;
public class Person
{
    [ColumnName("Employee Name")]
    public string Name { get; set; } = string.Empty;
    
    [ColumnName("Employee Age")]
    public int Age { get; set; }
    [ColumnName("Joining Date")]
    public DateTime SignupDate { get; set; }
}