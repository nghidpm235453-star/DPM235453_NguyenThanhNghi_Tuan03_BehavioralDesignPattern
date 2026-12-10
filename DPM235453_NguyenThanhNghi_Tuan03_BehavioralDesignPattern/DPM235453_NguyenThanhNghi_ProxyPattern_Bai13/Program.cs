using System;

namespace DPM235453_NguyenThanhNghi_ProxyPattern_Bai13
{
    // 1. Subject Interface
    public interface IDocument
    {
        void ReadDocument();
    }

    // 2. RealSubject: Tài liệu bảo mật chứa nội dung quan trọng
    public class ConfidentialDocument : IDocument
    {
        private readonly string _content;

        public ConfidentialDocument(string content)
        {
            _content = content;
        }

        public void ReadDocument()
        {
            Console.WriteLine($"[Tài Liệu Bao Mat]: Nội dung: '{_content}'");
        }
    }

    // 3. Protection Proxy: Kiểm tra quyền truy cập trước khi cho phép đọc
    public class DocumentProtectionProxy : IDocument
    {
        private ConfidentialDocument _realDocument;
        private readonly string _userRole;

        public DocumentProtectionProxy(string content, string userRole)
        {
            _realDocument = new ConfidentialDocument(content);
            _userRole = userRole;
        }

        public void ReadDocument()
        {
            Console.WriteLine($"[Proxy]: Kiem tra quyen truy cap cho User co Role: '{_userRole}'...");

            if (_userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
                _userRole.Equals("Manager", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("-> Access Granted: Quyen truy cap hop le!");
                _realDocument.ReadDocument();
            }
            else
            {
                Console.WriteLine("-> Access Denied: Ban khong co quyen xem tai lieu bao mat nay!");
            }
        }
    }

    // 4. Client
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "DPM235453_NguyenThanhNghi - Proxy Pattern Bai 13";
            Console.WriteLine("==================================================");
            Console.WriteLine("        THUC HANH PROXY PATTERN - BAI 13          ");
            Console.WriteLine("==================================================\n");

            string secretData = "Bao cao tai chinh quy 4 va Ke hoach phat trien 2027";

            // 1. Người dùng có vai trò "User" truy cập
            Console.WriteLine("--- Truong hop 1: Nguoi dung thuong (Role: User) ---");
            IDocument userDoc = new DocumentProtectionProxy(secretData, "User");
            userDoc.ReadDocument();

            // 2. Người dùng có vai trò "Admin" truy cập
            Console.WriteLine("\n--- Truong hop 2: Quan tri vien (Role: Admin) ---");
            IDocument adminDoc = new DocumentProtectionProxy(secretData, "Admin");
            adminDoc.ReadDocument();

            Console.WriteLine("\n==================================================");
            Console.WriteLine("Nhan pham bat ky de ket thuc...");
            Console.ReadKey();
        }
    }
}