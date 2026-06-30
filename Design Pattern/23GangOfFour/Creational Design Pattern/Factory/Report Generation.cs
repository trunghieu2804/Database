using System;
namespace FactoryDesignPattern
{
    //Define the Product Interface
    public interface IReportGenerator
    {
        void GenerateReport();
    }

    //Concrete Implementations for the Products
    public class SalesReport : IReportGenerator
    {
        public void GenerateReport()
        {
            Console.WriteLine("Generating Sales Report...");
            // Logic for generating sales report
        }
    }

    public class InventoryReport : IReportGenerator
    {
        public void GenerateReport()
        {
            Console.WriteLine("Generating Inventory Report...");
            // Logic for generating inventory report
        }
    }

    public class HRReport : IReportGenerator
    {
        public void GenerateReport()
        {
            Console.WriteLine("Generating HR Report...");
            // Logic for generating HR report
        }
    }

    //Factory Class to Produce the Products
    public static class ReportFactory
    {
        public static IReportGenerator CreateReport(string reportType)
        {
            switch (reportType.ToLower())
            {
                case "sales":
                    return new SalesReport();
                case "inventory":
                    return new InventoryReport();
                case "hr":
                    return new HRReport();
                default:
                    throw new ArgumentException("Invalid report type");
            }
        }
    }
    
    // Testing the Factory Design Pattern
    public class Program8
    {
        public static void Main1()
        {
            Console.WriteLine("Select the type of report you want to generate (sales, inventory, hr): ");
            string reportType = Console.ReadLine();

            try
            {
                IReportGenerator reportGenerator = ReportFactory.CreateReport(reportType);
                reportGenerator.GenerateReport();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.ReadKey();
        }
    }
}