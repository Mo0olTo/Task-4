using System;
using System.Collections.Generic;
using System.Text;
using Task_1.interfaces;

namespace Task_1.classes
{
    internal class CreditPayment : PaymentMethod, Irefundable
    {
        public CreditPayment(decimal amount) : base(amount)
        {
            {

            }
        }

        public override void Pay()
        {
            Console.WriteLine($"Paid {Amount:F2} EGP with credit Card");
        }

        public void Refund()
        {
            Console.WriteLine($"{Amount:F2}EGP has refunded to the credit card");
        }
    }
}
