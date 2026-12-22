namespace ConsoleApp3
{
    public class ReportService
    {
        public void GenerateReport(IReport report)
        {
            report.Generate();
        }
    }
}