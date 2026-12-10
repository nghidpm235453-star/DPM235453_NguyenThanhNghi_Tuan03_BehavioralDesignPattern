using System;
using System.Collections.Generic;

namespace DPM235453_NguyenThanhNghi_CompositePattern_Bai06
{
    // 1. Component
    public abstract class OrderComponent
    {
        public abstract double GetPrice();
        public abstract void Display(int indent = 0);
    }

    // 2. Leaf (Sản phẩm đơn lẻ)
    public class Product : OrderComponent
    {
        private readonly string _name;
        private readonly double _price;

        public Product(string name, double price)
        {
            _name = name;
            _price = price;
        }

        public override double GetPrice() => _price;

        public override void Display(int indent = 0)
        {
            Console.WriteLine($"{new string(' ', indent)}- San pham: {_name} | Gia: {_price:N0} VNĐ");
        }
    }

    // 3. Composite (Hộp hàng có thể chứa sản phẩm hoặc hộp khác)
    public class Box : OrderComponent
    {
        private readonly string _boxName;
        private readonly List<OrderComponent> _components = new List<OrderComponent>();

        public Box(string boxName)
        {
            _boxName = boxName;
        }

        public void Add(OrderComponent component) => _components.Add(component);

        public override double GetPrice()
        {
            double total = 0;
            foreach (var comp in _components)
            {
                total += comp.GetPrice();
            }
            return total;
        }

        public override void Display(int indent = 0)
        {
            Console.WriteLine($"{new string(' ', indent)}+ Hop hang: [{_boxName}]");
            foreach (var comp in _components)
            {
                comp.Display(indent + 4);
            }
        }
    }

    // 4. Client
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "DPM235453_NguyenThanhNghi - Composite Pattern Bai 06";
            Console.WriteLine("==================================================");
            Console.WriteLine("       THUC HANH COMPOSITE PATTERN - BAI 06       ");
            Console.WriteLine("==================================================\n");

            // Tạo các sản phẩm lẻ
            Product phone = new Product("Dien thoai Smartphone", 15000000);
            Product charger = new Product("Sac nhanh 65W", 500000);
            Product headphones = new Product("Tai nghe Bluetooth", 1200000);

            // Đóng gói vào hộp nhỏ
            Box accessoryBox = new Box("Hop phu kien");
            accessoryBox.Add(charger);
            accessoryBox.Add(headphones);

            // Đóng gói tất cả vào thùng hàng chính
            Box mainBox = new Box("Thung hang tong");
            mainBox.Add(phone);
            mainBox.Add(accessoryBox);

            // Hiển thị chi tiết và tính tổng tiền
            Console.WriteLine("Chi tiet kiem ke kien hang:");
            mainBox.Display();
            Console.WriteLine($"\n==> TONG GIA TRI DON HANG: {mainBox.GetPrice():N0} VNĐ");

            Console.WriteLine("\n==================================================");
            Console.WriteLine("Nhan pham bat ky de ket thuc...");
            Console.ReadKey();
        }
    }
}