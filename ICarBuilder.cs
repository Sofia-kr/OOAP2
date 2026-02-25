using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ООАП_лаб_2
{
        public interface ICarBuilder
        {
            void BuildEngine();
            void BuildSafety();
            void BuildComfort();
            void BuildInterior();
            void BuildPrice();
            Car GetResult();
        }
    
}
