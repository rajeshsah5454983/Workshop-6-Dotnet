namespace Task_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ------------------------------
            // 1. Selecting / Projection
            // ------------------------------
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

            var squaredNumbers = numbers.Select(n => n * n);

            Console.WriteLine("Squared Numbers:");
            foreach (var num in squaredNumbers)
            {
                Console.WriteLine(num);
            }

            Console.WriteLine();


            // ------------------------------
            // 2. Filtering Books (Where)
            // ------------------------------
            List<Book> books = new List<Book>
            {
                new Book { Title = "C# Programming", Price = 850 },
                new Book { Title = "Data Science Handbook", Price = 1500 },
                new Book { Title = "AI & ML Basics", Price = 1200 },
                new Book { Title = "Java Fundamentals", Price = 700 }
            };

            var premiumBooks = books.Where(b => b.Price > 1000);

            Console.WriteLine("Books priced above Rs.1000:");
            foreach (var b in premiumBooks)
            {
                Console.WriteLine($"{b.Title} - Rs. {b.Price}");
            }

            Console.WriteLine();


            // ------------------------------
            // 3. Sorting Students (OrderBy)
            // ------------------------------
            List<Student> students = new List<Student>
            {
                new Student { Name = "Sita" },
                new Student { Name = "Ram" },
                new Student { Name = "Amit" },
                new Student { Name = "Bishal" },
                new Student { Name = "Kiran" },
                new Student { Name = "Manish" },
                new Student { Name = "Riya" },
                new Student { Name = "Sunita" },
                new Student { Name = "Dipesh" },
                new Student { Name = "Anish" }
            };

            var sortedStudents = students.OrderBy(s => s.Name);

            Console.WriteLine("Students sorted alphabetically:");
            foreach (var s in sortedStudents)
            {
                Console.WriteLine(s.Name);
            }
        }
    }
}
