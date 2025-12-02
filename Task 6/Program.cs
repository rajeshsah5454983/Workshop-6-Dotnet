namespace Task_6
{
    public class TourBooking
    {
        public string CustomerName { get; set; }
        public string Destination { get; set; }
        public double Price { get; set; }
        public int DurationInDays { get; set; }
        public bool IsInternational { get; set; }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // Sample List of Bookings
            List<TourBooking> bookings = new List<TourBooking>()
            {
                new TourBooking { CustomerName="Aarav", Destination="Pokhara", Price=8000, DurationInDays=3, IsInternational=false },
                new TourBooking { CustomerName="Sita", Destination="Thailand", Price=45000, DurationInDays=6, IsInternational=true },
                new TourBooking { CustomerName="Rahul", Destination="Delhi", Price=12000, DurationInDays=5, IsInternational=false },
                new TourBooking { CustomerName="Priya", Destination="Dubai", Price=65000, DurationInDays=7, IsInternational=true },
                new TourBooking { CustomerName="Kiran", Destination="Chitwan", Price=15000, DurationInDays=4, IsInternational=false }
            };

            // ---------------- FILTERING ----------------
            var filteredTours = bookings
                .Where(b => b.Price > 10000 && b.DurationInDays > 4);

            // ---------------- PROJECTION (TRANSFORM) ----------------
            var projectedTours = filteredTours
                .Select(b => new
                {
                    b.CustomerName,
                    b.Destination,
                    Category = b.IsInternational ? "International" : "Domestic",
                    b.Price
                });

            // ---------------- SORTING ----------------
            var sortedTours = projectedTours
                .OrderBy(t => t.Category)      // Domestic first
                .ThenBy(t => t.Price);         // Then sort by price

            // ---------------- DISPLAY ----------------
            Console.WriteLine("--------- TOUR SUMMARY REPORT ---------\n");

            foreach (var t in sortedTours)
            {
                Console.WriteLine(
                    $"Customer: {t.CustomerName}\n" +
                    $"Destination: {t.Destination}\n" +
                    $"Category: {t.Category}\n" +
                    $"Price: Rs. {t.Price}\n" +
                    "---------------------------------------");
            }

            Console.ReadLine();
        }
    }
}
