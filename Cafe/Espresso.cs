using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw8.Cafe
{
    public class Espresso : Beverage
    {
        public override string GetDescription() => "Espresso";
        public override double Cost() => 2.0;
    }
}
