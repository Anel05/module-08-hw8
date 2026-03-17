using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw8.Cafe
{
    public class Vanilla : BeverageDecorator
    {
        public Vanilla(Beverage beverage) : base(beverage) { }

        public override string GetDescription()
        {
            return beverage.GetDescription() + ", Vanilla";
        }

        public override double Cost()
        {
            return beverage.Cost() + 0.6;
        }
    }
}
