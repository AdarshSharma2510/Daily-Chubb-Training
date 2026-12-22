class ReportService
{
    public void Generate(string reportType)
    {
        if (reportType == "PDF")
        {
            Console.WriteLine("Fenerating PDF");
        }
        else if (reportType == "Excel")
        {
            Console.WriteLine("Generating Excel");
        }
        else if (reportType == "CSV")
        {
            Console.WriteLine("Generating CSV");
        }
    }
}