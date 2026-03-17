using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw8.Payments
{
    public class CryptoPaymentService
    {
        public void SendCrypto(double value)
        {
            Console.WriteLine($"Crypto payment: ${value}");
        }
    }
}
