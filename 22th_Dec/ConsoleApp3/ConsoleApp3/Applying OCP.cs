// Open for extension. Close for modification. 
// If needed to add a new feature. Class must be open to extend and add a new feature but should not allow modification

interface IReport
{
    void Generate();
}

class PdfReport : IReport
{
    public void Generate()
    {
        Console.WriteLine("Generating PDF");
    }
}

class ExcelReport : IReport
{
    public void Generate()
    {
        Console.WriteLine("Generating Excel");
    }
}   

class CsvReport : IReport
{
    public void Generate()
    {
        Console.WriteLine("Generating CSV");
    }
}