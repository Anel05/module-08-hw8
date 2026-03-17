using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw8.Payments
{
    public class StripePaymentAdapter : IPaymentProcessor
    {
        private StripePaymentService stripe;

        public StripePaymentAdapter(StripePaymentService stripe)
        {
            this.stripe = stripe;
        }

        public void ProcessPayment(double amount)
        {
            stripe.MakeTransaction(amount);
        }
    }
}
