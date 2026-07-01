using System.Text;

public static class SalesReport
{
    public static void GenerateSalesSummary(string[] files, string outputFile)
    {
        decimal totalSales = 0;
        var sb = new StringBuilder();

        sb.AppendLine("Sales Summary");
        sb.AppendLine("----------------------------");
        sb.AppendLine("Details:");

        foreach (var file in files)
        {
            var content = File.ReadAllText(file);
            decimal sales = decimal.Parse(content);
            totalSales += sales;

            sb.AppendLine($"  {Path.GetFileName(file)}: {sales.ToString("C")}");
        }

        sb.AppendLine();
        sb.AppendLine($" Total Sales: {totalSales.ToString("C")}");

        File.WriteAllText(outputFile, sb.ToString());
    }
}
