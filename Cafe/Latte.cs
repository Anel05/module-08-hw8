using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw8.Cafe
{
    public class Latte : Beverage
    {
        public override string GetDescription() => "Latte";
        public override double Cost() => 3.0;
    }
}
