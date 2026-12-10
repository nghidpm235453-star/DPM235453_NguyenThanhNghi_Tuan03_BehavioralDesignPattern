using System;

namespace DPM235453_NguyenThanhNghi_DecoratorPattern_Bai08
{
    // 1. Component Interface
    public interface INotifier
    {
        void Send(string message);
    }

    // 2. Concrete Component (Kênh thông báo cơ bản)
    public class EmailNotifier : INotifier
    {
        public void Send(string message)
        {
            Console.WriteLine($"[EMAIL]: Gui thu thanh cong - Noi dung: '{message}'");
        }
    }

    // 3. Base Decorator
    public abstract class NotifierDecorator : INotifier
    {
        protected INotifier _notifier;

        protected NotifierDecorator(INotifier notifier)
        {
            _notifier = notifier;
        }

        public virtual void Send(string message)
        {
            _notifier.Send(message);
        }
    }

    // 4. Concrete Decorators
    public class SMSNotifierDecorator : NotifierDecorator
    {
        public SMSNotifierDecorator(INotifier notifier) : base(notifier) { }

        public override void Send(string message)
        {
            base.Send(message);
            Console.WriteLine($"[SMS]: Gui tin nhan SMS thanh cong - Noi dung: '{message}'");
        }
    }

    public class SlackNotifierDecorator : NotifierDecorator
    {
        public SlackNotifierDecorator(INotifier notifier) : base(notifier) { }

        public override void Send(string message)
        {
            base.Send(message);
            Console.WriteLine($"[SLACK]: Gui tin nhan Slack thanh cong - Noi dung: '{message}'");
        }
    }

    // 5. Client
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "DPM235453_NguyenThanhNghi - Decorator Pattern Bai 08";
            Console.WriteLine("==================================================");
            Console.WriteLine("       THUC HANH DECORATOR PATTERN - BAI 08       ");
            Console.WriteLine("==================================================\n");

            string alertMsg = "He thong phat hien truy cap bat thuong!";

            // 1. Chỉ gửi qua Email
            Console.WriteLine("--- 1. Gui thong bao qua Email ---");
            INotifier notifier = new EmailNotifier();
            notifier.Send(alertMsg);

            // 2. Gửi qua Email + SMS
            Console.WriteLine("\n--- 2. Bop ngoai them kenh SMS ---");
            notifier = new SMSNotifierDecorator(notifier);
            notifier.Send(alertMsg);

            // 3. Gửi qua Email + SMS + Slack
            Console.WriteLine("\n--- 3. Bop ngoai them kenh Slack (Gui da kenh) ---");
            notifier = new SlackNotifierDecorator(notifier);
            notifier.Send(alertMsg);

            Console.WriteLine("\n==================================================");
            Console.WriteLine("Nhan pham bat ky de ket thuc...");
            Console.ReadKey();
        }
    }
}