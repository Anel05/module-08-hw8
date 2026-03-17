using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw8.Payments
{
    public class CryptoPaymentAdapter : IPaymentProcessor
    {
        private CryptoPaymentService crypto;

        public CryptoPaymentAdapter(CryptoPaymentService crypto)
        {
            this.crypto = crypto;
        }

        public void ProcessPayment(double amount)
        {
            crypto.SendCrypto(amount);
        }
    }
}
