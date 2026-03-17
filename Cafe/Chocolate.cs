using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw8.Cafe
{
    public class Chocolate : BeverageDecorator
    {
        public Chocolate(Beverage beverage) : base(beverage) { }

        public override string GetDescription()
        {
            return beverage.GetDescription() + ", Chocolate";
        }

        public override double Cost()
        {
            return beverage.Cost() + 0.9;
        }
    }
}
