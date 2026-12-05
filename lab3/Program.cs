using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace lab3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var AppConfig = Config.getInstance();
            var AppConfig1 = Config.getInstance();
            AppConfig.SetSetting("Environment", "Development");
            Console.WriteLine($"Окружение из config1: {AppConfig1.GetSetting("Environment")}");
            
            NotificationFactory emailService = new EmailNotificationFactory();
            emailService.NotifyUser("user@example.com", "Ваш заказ подтвержден.");

            NotificationFactory smsService = new SmsNotificationFactory();
            smsService.NotifyUser("+79991234567", "Код подтверждения: 4815");
            Console.WriteLine();

            RetailOrderBuilder RBuilder = new RetailOrderBuilder();
            OrderDirector director = new OrderDirector();
            director.ConstructOrder(RBuilder, 
                "1",
                new List<string> { "item1", "item2" },
                100);
            Order rOrder = RBuilder.GetResult();
            Console.WriteLine(rOrder.ToString());
            CorporateOrderBuilder CBuilder = new CorporateOrderBuilder();
            director.ConstructOrder(
                CBuilder,
                "2",
                new List<string> { "item3","item4"},
                500
                );
            Order COrder = CBuilder.GetResult();
            Console.WriteLine(COrder.ToString());



        }
    }
}
