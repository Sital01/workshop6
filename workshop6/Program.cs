using System;
using System.Collections.Generic;
using System.Linq;

namespace Workshop6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Task 1: Rectangle
            Console.WriteLine("Task 1: Rectangle");
            var rect = new Rectangle { Length = 7.0, Breadth = 4.0 };
            Console.WriteLine($"Area: {rect.Area()}");
            Console.WriteLine($"Perimeter: {rect.Perimeter()}");
            Console.WriteLine();

            // Task 2: Arithmetic Operations
            Console.WriteLine("Task 2: Arithmetic Operations");
            int num1 = 10, num2 = 5;
            Console.WriteLine($"Simple Addition: {num1 + num2}");
            Console.WriteLine($"Simple Subtraction: {num1 - num2}");

            ArithmeticOperations.Calculate calc = ArithmeticOperations.Add;
            Console.WriteLine($"Addition using delegate: {calc(4, 7)}");
            calc = ArithmeticOperations.Subtract;
            Console.WriteLine($"Subtraction using delegate: {calc(5, 8)}");
            Console.WriteLine();

            // Task 2: Discount Strategies
            Console.WriteLine("Task 2: Discount Strategies");
            double originalPrice = 1200;
            Console.WriteLine($"Festival Discount on Rs100: {Discount.FestivalDiscount(100)}");
            Console.WriteLine($"Seasonal Discount on Rs100: {Discount.SeasonalDiscount(100)}");
            Console.WriteLine($"No Discount on Rs100: {Discount.NoDiscount(100)}");
            Console.WriteLine($"Festival Price ({originalPrice}): {Discount.CalculateFinalPrice(originalPrice, Discount.FestivalDiscount)}");
            Console.WriteLine($"Seasonal Price ({originalPrice}): {Discount.CalculateFinalPrice(originalPrice, Discount.SeasonalDiscount)}");
            Console.WriteLine($"No Discount Price ({originalPrice}): {Discount.CalculateFinalPrice(originalPrice, Discount.NoDiscount)}");
            Console.WriteLine($"Lambda 30% Discount ({originalPrice}): {Discount.CalculateFinalPrice(originalPrice, p => p * 0.7)}");
            Console.WriteLine();

            //Task 3: Built-in Delegate
            Console.WriteLine("Task 3: Process Numbers");
            int[] numbers = { 3, 8, 15, 22, 27, 32 };
            Console.WriteLine("Even numbers:");
            NumberProcessor.ProcessNumbers(numbers, n => n % 2 == 0);
            Console.WriteLine("Numbers > 10:");
            NumberProcessor.ProcessNumbers(numbers, n => n > 10);
            Console.WriteLine();

            //Task 4: LINQ Basics
            Console.WriteLine("Task 4: LINQ Basics");
            var nums = new List<int> { 1, 2, 3, 4, 5 };
            Console.WriteLine("Squared Numbers: " + string.Join(", ", nums.Select(n => n * n)));

            var books = new List<Book>
            {
                new Book { Title = "C#", Price = 950 },
                new Book { Title = "Java", Price = 2000 },
                new Book { Title = "LINQ", Price = 1450 },
                new Book { Title = "SQL Pro", Price = 800 }
            };

            Console.WriteLine("Premium Books (Price > 1000):");
            foreach (var book in books.Where(b => b.Price > 1000))
                Console.WriteLine($"{book.Title} - Rs. {book.Price}");

            var students = new List<Student>
            {
                new Student { Name = "Aarav" },
                new Student { Name = "Bhuwan" },
                new Student { Name = "Hari" },
                new Student { Name = "Divya" },
                new Student { Name = "Isha" },
                new Student { Name = "Om" },
                new Student { Name = "Gauri" },
                new Student { Name = "Shyam" },
                new Student { Name = "Indira" },
                new Student { Name = "Jivan" }
            };
            Console.WriteLine("AAA Scholarship Students (Alphabetical):");
            Console.WriteLine(string.Join(", ", students.OrderBy(s => s.Name).Select(s => s.Name)));
            Console.WriteLine();

            // Task 5: Aggregation and Quantifiers
            Console.WriteLine("Task 5: Aggregation and Quantifiers");
            var cashierSales = new List<CashierSales>
            {
                new CashierSales { CashierName = "Aditi", SalesAmount = 7200 },
                new CashierSales { CashierName = "Bikram", SalesAmount = 8300 },
                new CashierSales { CashierName = "Dipika", SalesAmount = 6100 },
                new CashierSales { CashierName = "Diwash", SalesAmount = 4800 }
            };
            Console.WriteLine($"Total Cashiers: {cashierSales.Count}");
            Console.WriteLine($"Total Sales: Rs. {cashierSales.Sum(s => s.SalesAmount)}");
            Console.WriteLine($"Highest Sale: Rs. {cashierSales.Max(s => s.SalesAmount)}");
            Console.WriteLine($"Lowest Sale: Rs. {cashierSales.Min(s => s.SalesAmount)}");
            Console.WriteLine($"Average Sale: Rs. {cashierSales.Average(s => s.SalesAmount):F2}");

            var applicants = new List<Applicant>
            {
                new Applicant { Name = "Kiran", Age = 21 },
                new Applicant { Name = "Laxmi", Age = 18 },
                new Applicant { Name = "Mohan", Age = 19 },
                new Applicant { Name = "Nisha", Age = 22 }
            };
            Console.WriteLine($"Any applicant under 18? {applicants.Any(a => a.Age < 18)}");
            Console.WriteLine($"All applicants above 16? {applicants.All(a => a.Age > 16)}");

            var songs = new List<Music>
            {
                new Music { Title = "Resham Firiri", DurationSeconds = 140 },
                new Music { Title = "Gaun Gaun Bata Utha", DurationSeconds = 280 },
                new Music { Title = "Phoolko Aankhama", DurationSeconds = 320 },
                new Music { Title = "Surke Thaili Khai", DurationSeconds = 500 }
            };
            Console.WriteLine($"First Song: {songs.First().Title}");
            Console.WriteLine($"Last Song: {songs.Last().Title}");
            Console.WriteLine($"First song > 4 min: {songs.First(s => s.DurationSeconds > 240).Title}");
            Console.WriteLine($"First song > 10 min: {songs.FirstOrDefault(s => s.DurationSeconds > 600)?.Title ?? "None"}");
            Console.WriteLine();

            // Task 6: Tour Bookings
            Console.WriteLine("Task 6: Tour Bookings");
            var bookings = new List<TourBooking>
            {
                new TourBooking { CustomerName = "Bina", Destination = "Lumbini Gardens", Price = 12000, DurationInDay = 5 },
                new TourBooking { CustomerName = "Khyam", Destination = "Sikkim Hills", Price = 22000, DurationInDay = 7, IsInternational = true },
                new TourBooking { CustomerName = "Dina", Destination = "Annapurna Trek", Price = 45000, DurationInDay = 12, IsInternational = true },
                new TourBooking { CustomerName = "Prem", Destination = "Chitwan Jungle Safari", Price = 10500, DurationInDay = 6 }
            };

            // Filtered tours using query syntax
            var filteredTours = (from t in bookings
                                 where t.Price > 10000 && t.DurationInDay > 4
                                 select t).ToList();

            Console.WriteLine("Filtered Tours");
            foreach (var t in filteredTours)
            {
                Console.WriteLine($"Customer: {t.CustomerName}, Destination: {t.Destination}, Price: {t.Price}, Duration: {t.DurationInDay}, International: {t.IsInternational}");
            }

            Console.WriteLine($"Count: {filteredTours.Count}");
            Console.WriteLine($"Average Price: Rs. {filteredTours.Average(t => t.Price):F2}");
            Console.WriteLine();


            // Tour Summaries
            Console.WriteLine("Projected & Sorted Tour Summaries:");
            var summaries = filteredTours
                .Select(t => new TourSummary
                {
                    CustomName = $"{t.CustomerName} ({t.DurationInDay}d)",
                    Destination = t.Destination,
                    Category = t.IsInternational ? "International" : "Domestic",
                    Price = t.Price
                })
                .OrderBy(s => s.Category != "Domestic")
                .ThenBy(s => s.Price)
                .ToList();

            Console.WriteLine($"{"Name",-20} | {"Destination",-30} | {"Category",-12} | {"Price",10}");
            Console.WriteLine(new string('-', 90));
            foreach (var s in summaries)
                Console.WriteLine(s);
            Console.WriteLine($"\nTotal summaries: {summaries.Count}");
        }
    }
}
