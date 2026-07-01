# Assignment Notes

## Part 1: ContosoPizza Web API
- Part 1 Evidence
![RestApi result and also the service code](<Screenshot 2026-07-01 at 11.53.39 AM.png>)

- Evidence: Screenshot showing the seeded pizzas list with the additional record.
- Example request/response tests:
  - **GET /pizza** → 200 OK  
    Returns all pizzas including the new records.
  - **POST /pizza** → 201 Created  
    Adds a new pizza and returns it with its assigned ID.
  - **PUT /pizza/{id}** → 204 No Content  
    Updates an existing pizza.
  - **DELETE /pizza/{id}** → 204 No Content  
    Removes a pizza by ID.

## Part 2: SalesSummaryApp Console Project
- Sales Summary Function:
- Part 2 Evidence
The generated sales summary report file: [SalesSummary.txt](SalesSummaryApp/SalesSummary.txt)

```csharp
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
