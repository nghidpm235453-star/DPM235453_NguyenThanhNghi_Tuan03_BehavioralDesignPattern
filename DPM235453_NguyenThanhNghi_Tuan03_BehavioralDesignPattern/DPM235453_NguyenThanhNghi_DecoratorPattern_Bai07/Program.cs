using System;

namespace DPM235453_NguyenThanhNghi_DecoratorPattern_Bai07
{
    // 1. Component Interface
    public interface ICoffee
    {
        string GetDescription();
        double GetCost();
    }

    // 2. Concrete Component
    public class SimpleCoffee : ICoffee
    {
        public string GetDescription() => "Ca phe nguyen chat";
        public double GetCost() => 25000;
    }

    // 3. Base Decorator
    public abstract class CoffeeDecorator : ICoffee
    {
        protected ICoffee _coffee;

        protected CoffeeDecorator(ICoffee coffee)
        {
            _coffee = coffee;
        }

        public virtual string GetDescription() => _coffee.GetDescription();
        public virtual double GetCost() => _coffee.GetCost();
    }

    // 4. Concrete Decorators
    public class MilkDecorator : CoffeeDecorator
    {
        public MilkDecorator(ICoffee coffee) : base(coffee) { }

        public override string GetDescription() => base.GetDescription() + " + Sua tuoi";
        public override double GetCost() => base.GetCost() + 5000;
    }

    public class SugarDecorator : CoffeeDecorator
    {
        public SugarDecorator(ICoffee coffee) : base(coffee) { }

        public override string GetDescription() => base.GetDescription() + " + Duong";
        public override double GetCost() => base.GetCost() + 2000;
    }

    // 5. Client
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "DPM235453_NguyenThanhNghi - Decorator Pattern Bai 07";
            Console.WriteLine("==================================================");
            Console.WriteLine("       THUC HANH DECORATOR PATTERN - BAI 07       ");
            Console.WriteLine("==================================================\n");

            // 1. Ly cà phê đen nguyên chất
            ICoffee myCoffee = new SimpleCoffee();
            Console.WriteLine($"Mon 1: {myCoffee.GetDescription()} | Gia: {myCoffee.GetCost():N0} VNĐ");

            // 2. Thêm sữa vào cà phê
            myCoffee = new MilkDecorator(myCoffee);
            Console.WriteLine($"Mon 2: {myCoffee.GetDescription()} | Gia: {myCoffee.GetCost():N0} VNĐ");

            // 3. Thêm tiếp đường vào ly cà phê sữa
            myCoffee = new SugarDecorator(myCoffee);
            Console.WriteLine($"Mon 3 (Hoan chinh): {myCoffee.GetDescription()} | Gia: {myCoffee.GetCost():N0} VNĐ");

            Console.WriteLine("\n==================================================");
            Console.WriteLine("Nhan pham bat ky de ket thuc...");
            Console.ReadKey();
        }
    }
}