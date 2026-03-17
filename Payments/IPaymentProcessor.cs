using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw8.Payments
{
    public interface IPaymentProcessor
    {
        void ProcessPayment(double amount);
    }
}
