using Task_1.classes;
using Task_1.interfaces;

namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PaymentMethod[] payments =
            {
             new CashPayment(1780),
             new CreditPayment(1650),

            };

            foreach (PaymentMethod payment in payments)
            {
                payment.Pay();
                payment.printReceipt();

                if(payment is Irefundable refundable)
                {
                    refundable.Refund();
                }
            }

        }
    }
}
