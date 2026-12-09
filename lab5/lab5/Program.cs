using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace lab5
{
    

    internal class Program
    {
        static void Main(string[] args)
        {
            bdActions bd = new bdActions();
            bdActionsProtected bdProtected = new bdActionsProtected(false, bd);

            bdProtected.addItem("item1");
            bdProtected.addItem("item2");
            //bdProtected.isAdmin = true;
            bdProtected.addItem("item31234567890");
            bdProtected.removeItem("item1");
            bdProtected.ReadItems();
            bd.ReadItems();


            var legacyApi = new LegacyBankApi();
            IPaymentProcessor adapter = new LegacyBankAdapter(legacyApi);
            var checkout = new CheckoutService(adapter);
            checkout.Checkout(49.99m);

            IDevice tv = new TV();
            RemoteControl basicTvRemote = new BasicRemote(tv);
            basicTvRemote.TogglePower(); 
            basicTvRemote.StepUp();   

            IDevice ac = new AC();
            ProRemote proAcRemote = new ProRemote(ac);
            proAcRemote.TogglePower();   
            proAcRemote.StepDown();    
        }
    }
}

