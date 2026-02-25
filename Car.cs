using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ООАП_лаб_2
{ 
        public class Car
        {
            public string EngineType { get; set; }
            public double EngineVolume { get; set; }
            public bool ABS { get; set; }
            public bool ESP { get; set; }
            public int Airbags { get; set; }
            public bool OnBoardComputer { get; set; }
            public string ClimateSystem { get; set; }
            public string Interior { get; set; }
            public decimal Price { get; set; }

            public void ShowInfo()
            {
                Console.WriteLine("\n--- Характеристики автомобіля ---");
                Console.WriteLine($"Тип двигуна: {EngineType}");
                Console.WriteLine($"Об'єм двигуна: {EngineVolume} л");
                Console.WriteLine($"ABS: {(ABS ? "Так" : "Ні")}");
                Console.WriteLine($"ESP: {(ESP ? "Так" : "Ні")}");
                Console.WriteLine($"Подушки безпеки: {Airbags}");
                Console.WriteLine($"Бортовий комп'ютер: {(OnBoardComputer ? "Так" : "Ні")}");
                Console.WriteLine($"Кліматична система: {ClimateSystem}");
                Console.WriteLine($"Обшивка салону: {Interior}");
                Console.WriteLine($"Вартість: {Price}$");
            }
        }
    

}
