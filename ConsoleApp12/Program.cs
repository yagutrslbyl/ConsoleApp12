using System;
using System.Collections.Generic;
using System.Linq;

public class ReportGenerator<T>
{
   
    public delegate void ReportHandler(T data);

    private ReportHandler handler;

    
    public ReportGenerator(ReportHandler handler)
    {
        this.handler = handler;
    }

   
    public void GenerateReport(T data)
    {
        handler?.Invoke(data);
    }
}

class Program
{
   
    static void GenerateSalesReport(List<int> sales)
    {
        if (sales == null || sales.Count == 0)
        {
            Console.WriteLine("No sales data available.");
            return;
        }

        double average = sales.Average();
        Console.WriteLine("Sales Report:");
        Console.WriteLine($"Total Sales: {sales.Sum()}");
        Console.WriteLine($"Average Sales: {average:F2}");
        Console.WriteLine();
    }

  
    static void GenerateEmployeeReport(List<string> employees)
    {
        Console.WriteLine("Employee Report:");
        Console.WriteLine($"Number of employees: {employees.Count}");
        Console.WriteLine("Employee Names:");
        foreach (var name in employees)
        {
            Console.WriteLine($"- {name}");
        }
        Console.WriteLine();
    }
    
    static void GenerateErrorReport(List<string> errors)
    {
        Console.WriteLine("Error Report:");
        if (errors.Count == 0)
        {
            Console.WriteLine("No errors found.");
        }
        else
        {
            foreach (var error in errors)
            {
                Console.WriteLine($"- {error}");
            }
        }
        Console.WriteLine();
    }

    static void Main()
    {
        
        var salesReportGenerator = new ReportGenerator<List<int>>(GenerateSalesReport);
        var salesData = new List<int> { 100, 200, 150, 300 };
        salesReportGenerator.GenerateReport(salesData);

        
        var employeeReportGenerator = new ReportGenerator<List<string>>(GenerateEmployeeReport);
        var employees = new List<string> { "Alice", "Bob", "Charlie" };
        employeeReportGenerator.GenerateReport(employees);

        
        var errorReportGenerator = new ReportGenerator<List<string>>(GenerateErrorReport);
        var errors = new List<string> { "File not found", "Invalid input" };
        errorReportGenerator.GenerateReport(errors);
    }
}
