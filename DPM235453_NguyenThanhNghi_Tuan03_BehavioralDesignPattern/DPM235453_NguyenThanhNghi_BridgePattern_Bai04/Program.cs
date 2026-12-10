using System;

namespace DPM235453_NguyenThanhNghi_BridgePattern_Bai04
{
    // 1. Implementation Interface: Giao diện cho màu sắc
    public interface IColor
    {
        string FillColor();
    }

    // 2. Concrete Implementations: Các lớp màu sắc cụ thể
    public class RedColor : IColor
    {
        public string FillColor()
        {
            return "Mau Do (Red)";
        }
    }

    public class BlueColor : IColor
    {
        public string FillColor()
        {
            return "Mau Xanh Duong (Blue)";
        }
    }

    // 3. Abstraction: Lớp hình học trừu tượng chứa Bridge tới IColor
    public abstract class Shape
    {
        protected IColor _color;

        protected Shape(IColor color)
        {
            _color = color;
        }

        public abstract void Draw();
    }

    // 4. Refined Abstractions: Các hình học cụ thể
    public class Circle : Shape
    {
        public Circle(IColor color) : base(color) { }

        public override void Draw()
        {
            Console.WriteLine($"-> Ve Hinh Tron (Circle) duoc to bang {_color.FillColor()}");
        }
    }

    public class Square : Shape
    {
        public Square(IColor color) : base(color) { }

        public override void Draw()
        {
            Console.WriteLine($"-> Ve Hinh Vuong (Square) duoc to bang {_color.FillColor()}");
        }
    }

    // 5. Client
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "DPM235453_NguyenThanhNghi - Bridge Pattern Bai 04";
            Console.WriteLine("==================================================");
            Console.WriteLine("        THUC HANH BRIDGE PATTERN - BAI 04         ");
            Console.WriteLine("==================================================\n");

            // Khởi tạo các màu sắc
            IColor red = new RedColor();
            IColor blue = new BlueColor();

            // Kết hợp linh hoạt giữa Hình học và Màu sắc qua Bridge
            Shape redCircle = new Circle(red);
            Shape blueSquare = new Square(blue);
            Shape redSquare = new Square(red);

            Console.WriteLine("Danh sach cac hinh duoc ve:");
            redCircle.Draw();
            blueSquare.Draw();
            redSquare.Draw();

            Console.WriteLine("\n==================================================");
            Console.WriteLine("Nhan pham bat ky de ket thuc...");
            Console.ReadKey();
        }
    }
}