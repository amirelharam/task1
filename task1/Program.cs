namespace task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            


            {
                
                const double pricePerSmall = 25;
                const double pricePerLarge = 35;
                const double salesTaxRate = 0.06; 
                const int estimateExpiryDays = 30;

                Console.WriteLine("Welcome to Islam Clean Carpet Cleaning Service");
                

                
                Console.Write("Number of small carpets: ");
                int small = int.Parse(Console.ReadLine());

                Console.Write("Number of large carpets: ");
                int large = int.Parse(Console.ReadLine());

                
                double cost = (small * pricePerSmall) + (large * pricePerLarge);
                double tax = cost * salesTaxRate;
                double totalEstimate = cost + tax;

                
                Console.WriteLine("\nEstimate for carpet cleaning service");
                Console.WriteLine($"Number of small carpets: {small}");
                Console.WriteLine($"Number of large carpets: {large}");
                Console.WriteLine($"Price per small : ${pricePerSmall}");
                Console.WriteLine($"Price per large : ${pricePerLarge}");

                Console.WriteLine($"Cost : ${cost}");
                Console.WriteLine($"Tax: ${tax}");

                
                Console.WriteLine($"Total estimate: ${totalEstimate}");
                Console.WriteLine($"This estimate is valid for {estimateExpiryDays} days");

                
                Console.ReadLine();
            }
        }
    }
}
    

