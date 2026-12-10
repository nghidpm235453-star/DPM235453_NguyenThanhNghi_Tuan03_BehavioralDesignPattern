using System;
using System.Collections.Generic;

namespace DPM235453_NguyenThanhNghi_FlyweightPattern_Bai11
{
    // 1. Flyweight: Chứa trạng thái dùng chung (Intrinsic State)
    public class TreeType
    {
        public string Name { get; }
        public string Color { get; }
        public string Texture { get; }

        public TreeType(string name, string color, string texture)
        {
            Name = name;
            Color = color;
            Texture = texture;
        }

        public void Draw(int x, int y)
        {
            Console.WriteLine($"-> Ve cay [{Name}] (Mau: {Color}, Texture: {Texture}) tai vi tri ({x}, {y})");
        }
    }

    // 2. Flyweight Factory: Quản lý và tái sử dụng các đối tượng Flyweight
    public class TreeFactory
    {
        private static readonly Dictionary<string, TreeType> _treeTypes = new Dictionary<string, TreeType>();

        public static TreeType GetTreeType(string name, string color, string texture)
        {
            string key = $"{name}_{color}_{texture}";

            if (!_treeTypes.ContainsKey(key))
            {
                _treeTypes[key] = new TreeType(name, color, texture);
                Console.WriteLine($"[Factory]: Tao moi loai cay Flyweight -> Key: '{key}'");
            }
            else
            {
                Console.WriteLine($"[Factory]: Tai su dung loai cay Flyweight da co -> Key: '{key}'");
            }

            return _treeTypes[key];
        }

        public static int GetTotalFlyweightsCreated() => _treeTypes.Count;
    }

    // 3. Context: Chứa trạng thái riêng biệt (Extrinsic State: tọa độ x, y)
    public class Tree
    {
        public int X { get; }
        public int Y { get; }
        public TreeType Type { get; }

        public Tree(int x, int y, TreeType type)
        {
            X = x;
            Y = y;
            Type = type;
        }

        public void Draw()
        {
            Type.Draw(X, Y);
        }
    }

    // 4. Client
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "DPM235453_NguyenThanhNghi - Flyweight Pattern Bai 11";
            Console.WriteLine("==================================================");
            Console.WriteLine("       THUC HANH FLYWEIGHT PATTERN - BAI 11       ");
            Console.WriteLine("==================================================\n");

            List<Tree> forest = new List<Tree>();

            // Trồng nhiều cây thuộc loại "Cây Thông"
            Console.WriteLine("--- TRONG RUNG CAY THONG ---");
            TreeType pineType = TreeFactory.GetTreeType("Cay Thong", "Xanh La", "PineTexture.png");
            forest.Add(new Tree(10, 20, pineType));
            forest.Add(new Tree(15, 25, pineType));

            // Trồng loại "Cây Sồi"
            Console.WriteLine("\n--- TRONG RUNG CAY SOI ---");
            TreeType oakType1 = TreeFactory.GetTreeType("Cay Soi", "Vang Thu", "OakTexture.png");
            forest.Add(new Tree(50, 80, oakType1));

            // Trồng thêm "Cây Thông" (Sẽ tái sử dụng Flyweight cũ)
            Console.WriteLine("\n--- TRONG THEM CAY THONG ---");
            TreeType pineType2 = TreeFactory.GetTreeType("Cay Thong", "Xanh La", "PineTexture.png");
            forest.Add(new Tree(30, 40, pineType2));

            // Vẽ toàn bộ rừng cây
            Console.WriteLine("\n=== VE TOAN BO RUNG CAY TRÊN MAN HINH ===");
            foreach (var tree in forest)
            {
                tree.Draw();
            }

            Console.WriteLine($"\n-> Tong so doi tuong Tree duoc tao: {forest.Count}");
            Console.WriteLine($"-> Tong so loai cay Flyweight thuc su luu trong RAM: {TreeFactory.GetTotalFlyweightsCreated()}");

            Console.WriteLine("\n==================================================");
            Console.WriteLine("Nhan pham bat ky de ket thuc...");
            Console.ReadKey();
        }
    }
}