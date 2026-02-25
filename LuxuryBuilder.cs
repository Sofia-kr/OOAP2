using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ООАП_лаб_2
{
    public class LuxuryBuilder : ICarBuilder
    {
        private Car _car = new Car();

        public void BuildEngine()
        {
            _car.EngineType = "Дизельний";
            _car.EngineVolume = 2.5;
        }

        public void BuildSafety()
        {
            _car.ABS = true;
            _car.ESP = true;
            _car.Airbags = 6;
        }

        public void BuildComfort()
        {
            _car.OnBoardComputer = true;
            _car.ClimateSystem = "Двозонний клімат-контроль";
        }

        public void BuildInterior()
        {
            _car.Interior = "Шкіра";
        }

        public void BuildPrice()
        {
            _car.Price = 30000;
        }

        public Car GetResult()
        {
            return _car;
        }
    }
}
