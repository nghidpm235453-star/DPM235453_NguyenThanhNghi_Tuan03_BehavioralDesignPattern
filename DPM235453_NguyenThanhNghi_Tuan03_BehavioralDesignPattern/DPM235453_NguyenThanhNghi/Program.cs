using System;

namespace DPM235453_NguyenThanhNghi_AdapterPattern_Bai01
{
    // 1. Target Interface: Chuẩn giao tiếp sạc Type-C mà Client mong muốn sử dụng
    public interface ITypeC
    {
        void ChargeWithTypeC();
    }

    // 2. Adaptee: Lớp thiết bị cũ chỉ hỗ trợ cổng Micro USB
    public class MicroUsbPhone
    {
        public void ChargeWithMicroUsb()
        {
            Console.WriteLine("-> Dang sạc dien thoai qua cong Micro USB (Chuan cu).");
        }
    }

    // 3. Adapter: Lớp chuyển đổi giữa giao diện ITypeC và đối tượng MicroUsbPhone
    public class MicroUsbToTypeCAdapter : ITypeC
    {
        private readonly MicroUsbPhone _microUsbPhone;

        public MicroUsbToTypeCAdapter(MicroUsbPhone microUsbPhone)
        {
            _microUsbPhone = microUsbPhone;
        }

        public void ChargeWithTypeC()
        {
            Console.WriteLine("[Adapter]: Dang chuyen doi tin hieu tu Type-C sang Micro USB...");
            _microUsbPhone.ChargeWithMicroUsb();
        }
    }

    // 4. Client
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "DPM235453_NguyenThanhNghi - Adapter Pattern Bai 01";
            Console.WriteLine("==================================================");
            Console.WriteLine("       THUC HANH ADAPTER PATTERN - BAI 01         ");
            Console.WriteLine("==================================================\n");

            // Tạo đối tượng thiết bị cũ (Adaptee)
            MicroUsbPhone oldPhone = new MicroUsbPhone();

            // Sử dụng Adapter để cắm dây sạc Type-C vào máy Micro USB
            ITypeC adapterCharger = new MicroUsbToTypeCAdapter(oldPhone);

            // Client thực hiện sạc theo chuẩn ITypeC
            Console.WriteLine("Client cam cap sac Type-C vao Adapter:");
            adapterCharger.ChargeWithTypeC();

            Console.WriteLine("\n==================================================");
            Console.WriteLine("Nhan pham bat ky de ket thuc...");
            Console.ReadKey();
        }
    }
}