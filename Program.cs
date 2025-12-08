using System;
namespace MyNamespace
{
    class Sales
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the number of days in the month: ");
            int days = int.Parse(Console.ReadLine());
            int[] sales = new int[days];
            // reading the array
            for (int i = 0; i < days; i++)
            {
                Console.WriteLine($"Enter the sales of the day:");
                sales[i] = int.Parse(Console.ReadLine());
            }
            //displaying the array
            for (int i = 0; i < sales.Length; i++) 
            {
                Console.WriteLine(sales[i] + " ");
            }
            int[] backupSales = new int[days];
            Array.Copy(sales, backupSales, days);
            Array.Sort(sales);
            Console.WriteLine("\n\nSorted Sales data: ");
            for (int i = 0; i < sales.Length; i++) 
            {
                Console.WriteLine(sales[i] + " ");

            }
            int total = sales.Sum();
            int highest = sales.Max();
            int lowest = sales.Min();

            Console.WriteLine($"\n\nTotal Sales for the month: {total}");
            Console.WriteLine($"Highest single-day sales: {highest}");
            Console.WriteLine($"Lowest single-day sales: {lowest}");

            Console.Write("\nEnter a sales value to search: ");
            int searchValue = int.Parse(Console.ReadLine());

            int index = Array.BinarySearch(sales, searchValue);

            if (index >= 0)
                Console.WriteLine("Sales value found in the data.");
            else
                Console.WriteLine("Sales value NOT found.");

            Console.WriteLine("\nEnter another set of sales for comparison:");
            int[] newSales = new int[days];

            for (int i = 0; i < days; i++)
            {
                Console.Write($"Enter sales for Day {i + 1}: ");
                newSales[i] = int.Parse(Console.ReadLine());
            }

            bool areEqual = sales.SequenceEqual(newSales);
            if (areEqual)
                Console.WriteLine("\nBoth sales data sets are EQUAL.");
            else
                Console.WriteLine("\nBoth sales data sets are NOT equal.");

            Console.WriteLine("\nBackup copy saved successfully!");



        }
    }
}