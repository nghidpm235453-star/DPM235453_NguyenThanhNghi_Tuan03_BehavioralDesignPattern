using System;
using System.Threading;

namespace DPM235453_NguyenThanhNghi_ProxyPattern_Bai12
{
    // 1. Subject Interface
    public interface IImage
    {
        void Display();
    }

    // 2. RealSubject: Đối tượng thực sự tốn nhiều tài nguyên khi khởi tạo
    public class RealImage : IImage
    {
        private readonly string _fileName;

        public RealImage(string fileName)
        {
            _fileName = fileName;
            LoadImageFromDisk();
        }

        private void LoadImageFromDisk()
        {
            Console.WriteLine($"[RealImage]: Dang tai anh nang '{_fileName}' tu o dia...");
            Thread.Sleep(1500); // Giả lập thời gian tải
            Console.WriteLine($"[RealImage]: Da tai xong anh '{_fileName}'!");
        }

        public void Display()
        {
            Console.WriteLine($"[RealImage]: Hien thi anh '{_fileName}' tren man hinh.");
        }
    }

    // 3. Proxy (Virtual Proxy): Trì hoãn việc khởi tạo RealImage đến khi cần thiết
    public class ProxyImage : IImage
    {
        private RealImage _realImage;
        private readonly string _fileName;

        public ProxyImage(string fileName)
        {
            _fileName = fileName;
        }

        public void Display()
        {
            // Chỉ khởi tạo RealImage ở lần gọi Display() đầu tiên
            if (_realImage == null)
            {
                Console.WriteLine("[Proxy]: Khoi tao RealImage (Lazy Loading)...");
                _realImage = new RealImage(_fileName);
            }
            else
            {
                Console.WriteLine("[Proxy]: Tai su dung anh da luu trong Cache.");
            }

            _realImage.Display();
        }
    }

    // 4. Client
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "DPM235453_NguyenThanhNghi - Proxy Pattern Bai 12";
            Console.WriteLine("==================================================");
            Console.WriteLine("        THUC HANH PROXY PATTERN - BAI 12          ");
            Console.WriteLine("==================================================\n");

            // Khởi tạo ProxyImage (chưa tải ảnh ngay, tiết kiệm bộ nhớ)
            IImage image1 = new ProxyImage("HighRes_Photo_4K.jpg");

            Console.WriteLine("Client tao xong ProxyImage (Chua tai anh).");

            Console.WriteLine("\n--- Lan 1: Client thuc su yeu cau Hien thi anh ---");
            image1.Display();

            Console.WriteLine("\n--- Lan 2: Client yeu cau Hien thi lai anh ---");
            image1.Display();

            Console.WriteLine("\n==================================================");
            Console.WriteLine("Nhan pham bat ky de ket thuc...");
            Console.ReadKey();
        }
    }
}