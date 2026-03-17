using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw8.Cafe
{
    public class Tea : Beverage
    {
        public override string GetDescription() => "Tea";
        public override double Cost() => 1.5;
    }
}
