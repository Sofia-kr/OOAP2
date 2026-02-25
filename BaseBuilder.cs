using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ООАП_лаб_2
{
    public class BaseBuilder : ICarBuilder
    {
        private Car _car = new Car();

        public void BuildEngine()
        {
            _car.EngineType = "Бензиновий";
            _car.EngineVolume = 1.6;
        }

        public void BuildSafety()
        {
            _car.ABS = true;
            _car.ESP = false;
            _car.Airbags = 2;
        }

        public void BuildComfort()
        {
            _car.OnBoardComputer = false;
            _car.ClimateSystem = "Кондиціонер";
        }

        public void BuildInterior()
        {
            _car.Interior = "Тканина";
        }

        public void BuildPrice()
        {
            _car.Price = 18000;
        }

        public Car GetResult()
        {
            return _car;
        }
    }
}
