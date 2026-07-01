class Program
{
    static void Main()
    {
        string[] salesFiles = { "jan.txt", "feb.txt", "mar.txt" };
        string reportFile = "SalesSummary.txt";

        SalesReport.GenerateSalesSummary(salesFiles, reportFile);
        Console.WriteLine("Sales summary generated!");
    }
}

