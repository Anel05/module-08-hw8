using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw8.Cafe
{
    public class Mocha : Beverage
    {
        public override string GetDescription() => "Mocha";
        public override double Cost() => 3.5;
    }
}
