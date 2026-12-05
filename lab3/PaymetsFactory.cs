using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    internal class AbstractFactory
    {

        public interface IPaymentProcess
        {
            bool Charge(string OrderID, decimal Amount, string Currency);
        }
        public interface IReceiptGenerator
        {
            bool Generate(string OrderID, decimal Amount);
        }

        public class LocalPayment: IPaymentProcess 
        {
            public bool Charge(string orderNumber, decimal amount, string currency)
            {
                Console.WriteLine($"списание {amount} {currency} заказа {orderNumber}(Local)");
                return true;
            }
        }

        public class LocalReceip: IReceiptGenerator
        {
            public bool Generate(string orderNumber, decimal amount)
            {
                Console.WriteLine($"чек {amount} RUB заказа {orderNumber} (Local)");
                return true;
            }
        }
        public class InternationalPayment : IPaymentProcess
        {
            public bool Charge(string orderNumber, decimal amount, string currency)
            {
                Console.WriteLine($"списание {amount} {currency} заказа {orderNumber}(Inter)");
                return true;
            }
        }

        public class InetnationalReceip : IReceiptGenerator
        {
            public bool Generate(string orderNumber, decimal amount)
            {
                Console.WriteLine($"чек {amount} USD заказа {orderNumber} (Inter)");
                return true;
            }
        }

        public interface IPaymentFactory
        {
            IPaymentProcess CreatePaymentProcess();
            IReceiptGenerator CreateReceiptGenerator();
        }

        public class LocalCheckoutFactory : IPaymentFactory 
        {
            public IPaymentProcess CreatePaymentProcess() => new LocalPayment();
            public IReceiptGenerator CreateReceiptGenerator() => new LocalReceip();
        }

        public class InternationaCheckoutFactory : IPaymentFactory
        {
            public IPaymentProcess CreatePaymentProcess() => new InternationalPayment();
            public IReceiptGenerator CreateReceiptGenerator() => new InetnationalReceip();
        }
    }
}
