using System;
using System.Collections.Generic;
using System.Text;

namespace Task_1.classes
{
    internal class CashPayment : PaymentMethod
    {
        public CashPayment(decimal amount) : base(amount)
        {

        }

        public override void Pay()
        {
            Console.WriteLine($"Paid {Amount:F2} EGP in cash.");
        }
    }
}
