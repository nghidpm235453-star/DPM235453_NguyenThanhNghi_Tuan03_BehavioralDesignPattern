using System;

namespace DPM235453_NguyenThanhNghi_AdapterPattern_Bai02
{
    // 1. Target: Giao diện chuẩn mà Client mong muốn (Chỉ nhận dữ liệu JSON)
    public interface IJsonTarget
    {
        string GetJsonData();
    }

    // 2. Adaptee: Thư viện/Hệ thống phân tích cũ chỉ cung cấp dữ liệu định dạng XML
    public class XmlAnalyticsSupplier
    {
        public string GetXmlData()
        {
            return "<analytics><user>NguyenThanhNghi</user><status>Active</status></analytics>";
        }
    }

    // 3. Adapter: Lớp chuyển đổi dữ liệu XML sang JSON theo đúng giao diện IJsonTarget
    public class XmlToJsonAdapter : IJsonTarget
    {
        private readonly XmlAnalyticsSupplier _xmlSupplier;

        public XmlToJsonAdapter(XmlAnalyticsSupplier xmlSupplier)
        {
            _xmlSupplier = xmlSupplier;
        }

        public string GetJsonData()
        {
            // Lấy chuỗi XML từ hệ thống cũ
            string xmlData = _xmlSupplier.GetXmlData();

            // Giả lập xử lý chuyển đổi cấu trúc từ XML sang JSON
            string jsonData = "{\n" +
                              "  \"analytics\": {\n" +
                              "    \"user\": \"NguyenThanhNghi\",\n" +
                              "    \"status\": \"Active\"\n" +
                              "  }\n" +
                              "}";

            return $"[Adapter da chuyen doi du lieu tu XML sang JSON]:\n{jsonData}";
        }
    }

    // 4. Client
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "DPM235453_NguyenThanhNghi - Adapter Pattern Bai 02";
            Console.WriteLine("==================================================");
            Console.WriteLine("       THUC HANH ADAPTER PATTERN - BAI 02         ");
            Console.WriteLine("==================================================\n");

            // Khởi tạo hệ thống cung cấp XML (Adaptee)
            XmlAnalyticsSupplier xmlService = new XmlAnalyticsSupplier();

            // Sử dụng Adapter để làm việc với chuẩn IJsonTarget
            IJsonTarget jsonAdapter = new XmlToJsonAdapter(xmlService);

            // Client gọi hàm theo chuẩn JSON
            Console.WriteLine("Client truy xuat du lieu tu giao dien IJsonTarget:");
            string result = jsonAdapter.GetJsonData();
            Console.WriteLine(result);

            Console.WriteLine("\n==================================================");
            Console.WriteLine("Nhan pham bat ky de ket thuc...");
            Console.ReadKey();
        }
    }
}