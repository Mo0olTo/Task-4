using System;
using System.Collections.Generic;
using System.Text;

namespace Task_1.classes
{
    public abstract class PaymentMethod
    {
        public decimal Amount { get; }

        protected PaymentMethod(decimal amount)
        {
            Amount = amount;
        }

        public void printReceipt()
        {
            Console.WriteLine($"Payment type : {GetType().Name}");
            Console.WriteLine($"Amount : {Amount:F2} EGP");
            Console.WriteLine("=============================================");
        }

        public abstract void Pay();
    }
}
