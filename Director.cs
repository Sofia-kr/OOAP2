using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ООАП_лаб_2
{
    public class Director
    {
        public void Construct(ICarBuilder builder)
        {
            builder.BuildEngine();
            builder.BuildSafety();
            builder.BuildComfort();
            builder.BuildInterior();
            builder.BuildPrice();
        }
    }
}
