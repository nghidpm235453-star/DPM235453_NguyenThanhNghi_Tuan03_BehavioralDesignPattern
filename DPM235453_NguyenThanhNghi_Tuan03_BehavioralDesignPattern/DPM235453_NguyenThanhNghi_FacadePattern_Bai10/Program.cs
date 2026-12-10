using System;

namespace DPM235453_NguyenThanhNghi_FacadePattern_Bai10
{
    // Subsystem 1: Kho hàng
    public class InventoryService
    {
        public bool CheckStock(string productId)
        {
            Console.WriteLine($"[InventoryService]: Kiem tra kho cho san pham '{productId}' -> Con hang.");
            return true;
        }
    }

    // Subsystem 2: Thanh toán
    public class PaymentService
    {
        public bool ProcessPayment(string cardHolder, double amount)
        {
            Console.WriteLine($"[PaymentService]: Tru so tien {amount:N0} VNĐ tu tai khoan '{cardHolder}' thành cong.");
            return true;
        }
    }

    // Subsystem 3: Vận chuyển
    public class ShippingService
    {
        public void ShipProduct(string productId, string address)
        {
            Console.WriteLine($"[ShippingService]: Tao don giao san pham '{productId}' toi dia chi: {address}.");
        }
    }

    // Facade Class: Quy trình Đặt hàng E-Commerce
    public class OrderFacade
    {
        private readonly InventoryService _inventory;
        private readonly PaymentService _payment;
        private readonly ShippingService _shipping;

        public OrderFacade()
        {
            _inventory = new InventoryService();
            _payment = new PaymentService();
            _shipping = new ShippingService();
        }

        public void PlaceOrder(string productId, double amount, string customerName, string address)
        {
            Console.WriteLine($"=== BAT DAU XU LY DON HANG CHO: {customerName} ===");

            if (_inventory.CheckStock(productId))
            {
                if (_payment.ProcessPayment(customerName, amount))
                {
                    _shipping.ShipProduct(productId, address);
                    Console.WriteLine("==> DON HANG DA DUOC DAT THANH CONG!\n");
                    return;
                }
            }

            Console.WriteLine("==> DAT HANG THAT BAI.\n");
        }
    }

    // Client Program
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "DPM235453_NguyenThanhNghi - Facade Pattern Bai 10";
            Console.WriteLine("==================================================");
            Console.WriteLine("         THUC HANH FACADE PATTERN - BAI 10        ");
            Console.WriteLine("==================================================\n");

            OrderFacade orderFacade = new OrderFacade();

            // Đặt hàng đơn giản chỉ bằng 1 câu lệnh qua Facade
            orderFacade.PlaceOrder("LAPTOP_GAMING", 25000000, "NguyenThanhNghi", "Long Xuyen, An Giang");

            Console.WriteLine("==================================================");
            Console.WriteLine("Nhan pham bat ky de ket thuc...");
            Console.ReadKey();
        }
    }
}