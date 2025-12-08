using System;

class ElectricityBilling
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Write("Enter number of consumers: ");
        int N = int.Parse(Console.ReadLine());

        double totalRevenue = 0;
        double highestBill = 0;
        string highestConsumer = "";

        int domesticCount = 0, commercialCount = 0;

        for (int i = 0; i < N; i++)
        {
            Console.WriteLine("\nEnter details for consumer " + (i + 1));

            Console.Write("Consumer ID: ");
            string id = Console.ReadLine();

            Console.Write("Units Consumed: ");
            int units = int.Parse(Console.ReadLine());

            Console.Write("Connection Type (1=Domestic, 2=Commercial): ");
            int type = int.Parse(Console.ReadLine());

            double baseCharge = 0;

            // Domestic Calculation
            if (type == 1)
            {
                domesticCount++;
                if (units <= 100) baseCharge = units * 1.50;
                else if (units <= 300) baseCharge = units * 2.50;
                else baseCharge = units * 4.00;
            }
            // Commercial Calculation
            else
            {
                commercialCount++;
                if (units <= 200) baseCharge = units * 5.00;
                else if (units <= 500) baseCharge = units * 6.50;
                else baseCharge = units * 8.00;
            }

            double surcharge = 0.03 * baseCharge;

            double penalty = 0;
            if (units > 500) penalty = 200;

            double total = baseCharge + surcharge + penalty;

            double discount = 0;
            if (total > 2000)
                discount = total * 0.05;

            double finalBill = total - discount;

            Console.WriteLine($"\n{id}  Type: {(type == 1 ? "Domestic" : "Commercial")}");
            Console.WriteLine($"Units: {units}");
            Console.WriteLine($"Base Charge: ₹{baseCharge:F2}");
            Console.WriteLine($"Surcharge: ₹{surcharge:F2}");
            Console.WriteLine($"Penalty: ₹{penalty:F2}");
            Console.WriteLine($"Discount: ₹{discount:F2}");
            Console.WriteLine($"Final Bill: ₹{finalBill:F2}");

            // Track summary info
            totalRevenue += finalBill;

            if (finalBill > highestBill)
            {
                highestBill = finalBill;
                highestConsumer = id;
            }
        }

        // Summary
        Console.WriteLine("\n--- Summary ---");
        Console.WriteLine("Total Consumers: " + N);
        Console.WriteLine("Total Revenue: ₹" + totalRevenue);
        Console.WriteLine("Highest Bill: " + highestConsumer + " ₹" + highestBill);
        Console.WriteLine("Domestic Count: " + domesticCount);
        Console.WriteLine("Commercial Count: " + commercialCount);
    }
}