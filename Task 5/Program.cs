namespace Task_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // --------------------------------------------
            // PART 1: Aggregation Operators
            // --------------------------------------------
            List<CashierSales> salesList = new List<CashierSales>
            {
                new CashierSales { CashierName = "Aashish", SalesAmount = 2000 },
                new CashierSales { CashierName = "Bikash",  SalesAmount = 3500 },
                new CashierSales { CashierName = "Manisha", SalesAmount = 1800 },
                new CashierSales { CashierName = "Sneha",   SalesAmount = 4200 }
            };

            int totalCashiers = salesList.Count();
            double totalSales = salesList.Sum(s => s.SalesAmount);
            double highestSale = salesList.Max(s => s.SalesAmount);
            double lowestSale = salesList.Min(s => s.SalesAmount);
            double avgSale = salesList.Average(s => s.SalesAmount);

            Console.WriteLine("=== Aggregation Operator ===");
            Console.WriteLine("Total Cashiers: " + totalCashiers);
            Console.WriteLine("Total Sales: " + totalSales);
            Console.WriteLine("Highest Sale: " + highestSale);
            Console.WriteLine("Lowest Sale: " + lowestSale);
            Console.WriteLine("Average Sale: " + avgSale);
            Console.WriteLine();


            // --------------------------------------------
            // PART 2: Quantifier Operators (Any/All)
            // --------------------------------------------
            List<Applicant> applicants = new List<Applicant>
            {
                new Applicant { Name = "Ramesh", Age = 17 },
                new Applicant { Name = "Sita",   Age = 20 },
                new Applicant { Name = "Hari",   Age = 25 }
            };

            bool anyUnder18 = applicants.Any(a => a.Age < 18);
            bool allAbove16 = applicants.All(a => a.Age > 16);

            Console.WriteLine("=== Quantifier Operator ===");
            Console.WriteLine("Any applicant under 18? " + anyUnder18);
            Console.WriteLine("Are all applicants above 16? " + allAbove16);
            Console.WriteLine();


            // --------------------------------------------
            // PART 3: Element Operators (First, Last, FirstOrDefault)
            // --------------------------------------------
            List<Music> songs = new List<Music>
            {
                new Music { SongName = "Song A", DurationInSec = 180 }, // 3 min
                new Music { SongName = "Song B", DurationInSec = 250 }, // 4 min 10 sec
                new Music { SongName = "Song C", DurationInSec = 400 }, // 6 min 40 sec
                new Music { SongName = "Song D", DurationInSec = 150 }
            };

            var firstSong = songs.First();
            var lastSong = songs.Last();

            var firstAbove4Min = songs.First(s => s.DurationInSec > 240);
            var safeAbove10Min = songs.FirstOrDefault(s => s.DurationInSec > 600);

            Console.WriteLine("=== Element Operators ===");
            Console.WriteLine("First Song: " + firstSong.SongName);
            Console.WriteLine("Last Song: " + lastSong.SongName);
            Console.WriteLine("First Song > 4 minutes: " + firstAbove4Min.SongName);

            Console.WriteLine("First Song > 10 minutes (safe): " +
                (safeAbove10Min != null ? safeAbove10Min.SongName : "No song found"));
        }
    }
}
