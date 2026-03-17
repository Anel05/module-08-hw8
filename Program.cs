using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hw8.Cafe;
using hw8.Payments;

namespace hw8
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Cafe Orders");

            // 1 напиток
            Beverage drink = new Espresso();
            drink = new Milk(drink);
            drink = new Sugar(drink);
            drink = new WhippedCream(drink);

            Console.WriteLine(drink.GetDescription());
            Console.WriteLine("Cost: $" + drink.Cost().ToString("F1", System.Globalization.CultureInfo.InvariantCulture));

            Console.WriteLine();

            // 2 напиток
            Beverage drink2 = new Latte();
            drink2 = new Syrup(drink2);
            drink2 = new Milk(drink2);

            Console.WriteLine(drink2.GetDescription());
            Console.WriteLine("Cost: $" + drink2.Cost().ToString("F1", System.Globalization.CultureInfo.InvariantCulture));

            Console.WriteLine("\nPayments");

            IPaymentProcessor paypal = new PayPalPaymentProcessor();
            paypal.ProcessPayment(100);

            IPaymentProcessor stripe = new StripePaymentAdapter(new StripePaymentService());
            stripe.ProcessPayment(200);

            IPaymentProcessor crypto = new CryptoPaymentAdapter(new CryptoPaymentService());
            crypto.ProcessPayment(300);

            Console.WriteLine("\nNew Drinks");

            // 3 напиток
            Beverage drink3 = new Mocha();
            drink3 = new Chocolate(drink3);
            drink3 = new Caramel(drink3);
            drink3 = new WhippedCream(drink3);

            Console.WriteLine(drink3.GetDescription());
            Console.WriteLine("Cost: $" + drink3.Cost().ToString("F1", System.Globalization.CultureInfo.InvariantCulture));
        }
    }
}
