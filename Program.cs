using ООАП_лаб_2;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== Меню комплектації =====");
            Console.WriteLine("1 - Base");
            Console.WriteLine("2 - Comfort");
            Console.WriteLine("3 - Luxury");
            Console.WriteLine("4 - Sport");
            Console.WriteLine("0 - Вихід");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine();

            if (choice == "0")
            {
                Console.WriteLine("Вихід з програми...");
                break;
            }

            ICarBuilder builder = choice switch
            {
                "1" => new BaseBuilder(),
                "2" => new ComfortBuilder(),
                "3" => new LuxuryBuilder(),
                "4" => new SportBuilder(),
                _ => null
            };

            if (builder == null)
            {
                //Console.WriteLine("Невірний вибір! Натисніть будь-яку клавішу...");
                Console.ReadKey();
                continue;
            }

            Director director = new Director();
            director.Construct(builder);

            Car car = builder.GetResult();
            Console.WriteLine("\n=== Створений автомобіль ===");
            car.ShowInfo();

            //Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися в меню...");
            Console.ReadKey();
            continue;
        }
    }
}
