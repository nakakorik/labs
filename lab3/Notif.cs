using System;

namespace lab3
{
    public interface INotification
    {
        void Send(string recipient, string message);
    }
    public class EmailNotification : INotification
    {
        public void Send(string recipient, string message)
        {
            Console.WriteLine($"Email {recipient}: {message}");
        }
    }
    public class SmsNotification : INotification
    {
        public void Send(string recipient, string message)
        {
            Console.WriteLine($"SMS {recipient} {message}");
        }
    }

    public abstract class NotificationFactory
    {
        public abstract INotification CreateNotification();

        public void NotifyUser(string recipient, string text)
        {
            INotification notification = CreateNotification();
            notification.Send(recipient, text);
        }
    }

    public class EmailNotificationFactory : NotificationFactory
    {
        public override INotification CreateNotification() => new EmailNotification();
    }

    public class SmsNotificationFactory : NotificationFactory
    {
        public override INotification CreateNotification() => new SmsNotification();
    }
}