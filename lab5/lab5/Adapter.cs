using System;
using System.Collections.Generic;
using System.Text;

namespace lab5
{

    public interface IPaymentProcessor
    {
        void Pay(decimal amount, string currency);
    }

    public class LegacyBankApi
    {
        public bool ExecuteTransaction(int amountInCents, string isoCurrencyCode)
        {
            Console.WriteLine($"[Legacy] Списание {amountInCents} центов ({isoCurrencyCode})");
            return true;
        }
    }

    
    public class LegacyBankAdapter : IPaymentProcessor
    {
        private readonly LegacyBankApi bankApi;

        public LegacyBankAdapter(LegacyBankApi bankApi)
        {
            this.bankApi = bankApi;
        }

        public void Pay(decimal amount, string currency)
        {
         
            int cents = (int)Math.Round(amount * 100);
            string upCurrency = currency.ToUpperInvariant();

            bool isSuccess = bankApi.ExecuteTransaction(cents, upCurrency);

            if (!isSuccess)
            {
                Console.WriteLine("Ошибка");
            }
        }
    }

    
    public class CheckoutService
    {
        private readonly IPaymentProcessor processor;

        public CheckoutService(IPaymentProcessor processor)
        {
            this.processor = processor;
        }

        public void Checkout(decimal orderTotal)
        {
            this.processor.Pay(orderTotal, "usd");
        }
    }

    internal class Adapter
    {
    }
}
