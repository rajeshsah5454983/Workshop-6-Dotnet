using System;

namespace Task_2
{
    public delegate int Calculate(int a, int b);
    public delegate double DiscountStrategy(double price);

    internal class Program
    {
        
        public static int Add(int a, int b) => a + b;

        public static int Subtract(int a, int b) => a - b;

        
        public static double FestivalDiscount(double price) => price * 0.80; // 20% off

        public static double SeasonalDiscount(double price) => price * 0.90; // 10% off

        public static double NoDiscount(double price) => price; // no discount

        
        public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
        {
            return strategy(originalPrice);
        }

        
        static void Main(string[] args)
        {
            
            Calculate cal = Add;
            Console.WriteLine("Add: " + cal(10, 5));

            Calculate calc = Subtract;
            Console.WriteLine("Subtract: " + calc(10, 5));

            // Task 2.1 → Discount delegate calls
            double price = 2000;

            Console.WriteLine("Festival: " + CalculateFinalPrice(price, FestivalDiscount));
            Console.WriteLine("Seasonal: " + CalculateFinalPrice(price, SeasonalDiscount));
            Console.WriteLine("No Discount: " + CalculateFinalPrice(price, NoDiscount));

            // Task 2.1 → Lambda 30% discount
            Console.WriteLine("Lambda 30%: " + CalculateFinalPrice(price, p => p * 0.70));
        }
    }
}
