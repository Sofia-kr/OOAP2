using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ООАП_лаб_2
{
    public class ComfortBuilder : ICarBuilder
    {
        private Car _car = new Car();

        public void BuildEngine()
        {
            _car.EngineType = "Дизельний";
            _car.EngineVolume = 2.0;
        }

        public void BuildSafety()
        {
            _car.ABS = true;
            _car.ESP = true;
            _car.Airbags = 4;
        }

        public void BuildComfort()
        {
            _car.OnBoardComputer = true;
            _car.ClimateSystem = "Клімат-контроль";
        }

        public void BuildInterior()
        {
            _car.Interior = "Покращена тканина";
        }

        public void BuildPrice()
        {
            _car.Price = 22000;
        }

        public Car GetResult()
        {
            return _car;
        }
    }
}
