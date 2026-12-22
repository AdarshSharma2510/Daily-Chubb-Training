using ConsoleApp3;

class Program
{
    public static void Main()
    {
        ReportService service = new ReportService();

        service.GenerateReport(new PdfReport());
        service.GenerateReport(new ExcelReport());
        service.GenerateReport(new CsvReport());

    }
}