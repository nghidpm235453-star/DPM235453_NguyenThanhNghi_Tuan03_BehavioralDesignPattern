using System;
using System.Collections.Generic;

namespace DPM235453_NguyenThanhNghi_CompositePattern_Bai05
{
    // 1. Component
    public abstract class FileSystemComponent
    {
        protected string Name;

        protected FileSystemComponent(string name)
        {
            Name = name;
        }

        public abstract void Display(int indent = 0);
    }

    // 2. Leaf (Tệp tin đơn lẻ)
    public class FileItem : FileSystemComponent
    {
        private readonly int _size;

        public FileItem(string name, int size) : base(name)
        {
            _size = size;
        }

        public override void Display(int indent = 0)
        {
            Console.WriteLine($"{new string(' ', indent)}- File: {Name} ({_size} KB)");
        }
    }

    // 3. Composite (Thư mục chứa tệp tin hoặc thư mục con)
    public class FolderItem : FileSystemComponent
    {
        private readonly List<FileSystemComponent> _children = new List<FileSystemComponent>();

        public FolderItem(string name) : base(name) { }

        public void Add(FileSystemComponent component)
        {
            _children.Add(component);
        }

        public void Remove(FileSystemComponent component)
        {
            _children.Remove(component);
        }

        public override void Display(int indent = 0)
        {
            Console.WriteLine($"{new string(' ', indent)}+ Folder: [{Name}]");
            foreach (var item in _children)
            {
                item.Display(indent + 4);
            }
        }
    }

    // 4. Client
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "DPM235453_NguyenThanhNghi - Composite Pattern Bai 05";
            Console.WriteLine("==================================================");
            Console.WriteLine("       THUC HANH COMPOSITE PATTERN - BAI 05       ");
            Console.WriteLine("==================================================\n");

            // Tạo các file đơn vị (Leaf)
            FileItem file1 = new FileItem("Document.docx", 120);
            FileItem file2 = new FileItem("Picture.png", 2048);
            FileItem file3 = new FileItem("Program.cs", 15);

            // Tạo các thư mục (Composite)
            FolderItem subFolder = new FolderItem("SourceCode");
            subFolder.Add(file3);

            FolderItem rootFolder = new FolderItem("MyDocuments");
            rootFolder.Add(file1);
            rootFolder.Add(file2);
            rootFolder.Add(subFolder);

            // Hiển thị cấu trúc cây
            Console.WriteLine("Cau truc cay thu muc he thong:");
            rootFolder.Display();

            Console.WriteLine("\n==================================================");
            Console.WriteLine("Nhan pham bat ky de ket thuc...");
            Console.ReadKey();
        }
    }
}