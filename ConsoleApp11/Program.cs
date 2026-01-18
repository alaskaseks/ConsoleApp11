using System.Text.Json;

namespace ConsoleApp11
{
    internal class Program
    {
        class Fraction
        {
            public int numerator { get; set; }
            public int denominator { get; set; }

            public override string ToString()
            {
                return $"{numerator}/{denominator}";
            }
        }
        class Magazine
        {
            public string Name { get; set; }
            public string Author { get; set; }
            public DateTime Data { get; set; }
            public int Pages { get; set; }

            public override string ToString()
            {
                return $"Name: {Name}\nAuthor: {Author}\nDate: {Data}\nPages: {Pages}";
            }
        }
        static void Main(string[] args)
        {
            Console.Write("Number of fractions: ");
            int how = Convert.ToInt32(Console.ReadLine());

            Fraction[] fractions = new Fraction[how];

            for (int i = 0; i < how; i++)
            {
                Console.WriteLine($"fraction {i + 1}");
                Console.Write("Numerator: ");
                int num = Convert.ToInt32(Console.ReadLine());
                Console.Write("Denominator: ");
                int den = Convert.ToInt32(Console.ReadLine());

                fractions[i] = new Fraction
                {
                    numerator = num,
                    denominator = den
                };
                string file = JsonSerializer.Serialize(fractions);

                File.WriteAllText("fractions.txt", file);
                Console.WriteLine("\nFraction array saved to file");

                string load = File.ReadAllText("fractions.txt");
                Fraction[] loaded = JsonSerializer.Deserialize<Fraction[]>(load);

                Console.WriteLine("\nDeserialized array:");
                foreach (var f in load)
                {
                    Console.WriteLine(f);
                }
            }


            Magazine magazine = new Magazine();

            Console.Write("Name of magazine: ");
            magazine.Name = Console.ReadLine();

            Console.Write("Name of the author: ");
            magazine.Author = Console.ReadLine();

            Console.Write("Release date (yyyy-mm-dd): ");
            magazine.Data = DateTime.Parse(Console.ReadLine());

            Console.Write("Number of pages: ");
            magazine.Pages = Convert.ToInt32(Console.ReadLine());

            string file2 = JsonSerializer.Serialize(magazine);

            File.WriteAllText("magazine.txt", file2);
            Console.WriteLine("\nЖурнал збережено у файл.");

            string load2 = File.ReadAllText("magazine.txt");
            Magazine loaded2 = JsonSerializer.Deserialize<Magazine>(load2);

            Console.WriteLine("\nDeserialized magazine:");
            Console.WriteLine(load2);
        }
        }
    }
