// Bài 1 - Visitor: Tính diện tích và xuất JSON cho các hình mà không sửa lớp hình
using System.Globalization;
using System.Text;
Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var hinh = new List<IHinh> { new HinhTron(2), new HinhChuNhat(3, 4), new TamGiac(3, 4, 5) };

var dt = new TinhDienTich();
foreach (var h in hinh) h.ChapNhan(dt);
Console.WriteLine($"Tổng diện tích: {dt.Tong:F2}");

var json = new XuatJson();
foreach (var h in hinh) h.ChapNhan(json);
Console.WriteLine(json.KetQua());

interface IVisitor
{
    void Tham(HinhTron h);
    void Tham(HinhChuNhat h);
    void Tham(TamGiac h);
}
interface IHinh { void ChapNhan(IVisitor v); }

class HinhTron(double r) : IHinh { public double R => r; public void ChapNhan(IVisitor v) => v.Tham(this); }
class HinhChuNhat(double d, double r) : IHinh { public double Dai => d; public double Rong => r; public void ChapNhan(IVisitor v) => v.Tham(this); }
class TamGiac(double a, double b, double c) : IHinh { public double A => a; public double B => b; public double C => c; public void ChapNhan(IVisitor v) => v.Tham(this); }

class TinhDienTich : IVisitor
{
    public double Tong { get; private set; }
    void Cong(string ten, double s) { Tong += s; Console.WriteLine($"  {ten,-12}: {s:F2}"); }
    public void Tham(HinhTron h) => Cong("Hình tròn", Math.PI * h.R * h.R);
    public void Tham(HinhChuNhat h) => Cong("Chữ nhật", h.Dai * h.Rong);
    public void Tham(TamGiac h)
    {
        double p = (h.A + h.B + h.C) / 2;
        Cong("Tam giác", Math.Sqrt(p * (p - h.A) * (p - h.B) * (p - h.C)));
    }
}

class XuatJson : IVisitor
{
    private readonly List<string> _ds = new();
    public void Tham(HinhTron h) => _ds.Add($"{{\"loai\":\"tron\",\"r\":{h.R}}}");
    public void Tham(HinhChuNhat h) => _ds.Add($"{{\"loai\":\"chuNhat\",\"dai\":{h.Dai},\"rong\":{h.Rong}}}");
    public void Tham(TamGiac h) => _ds.Add($"{{\"loai\":\"tamGiac\",\"canh\":[{h.A},{h.B},{h.C}]}}");
    public string KetQua() => "[\n  " + string.Join(",\n  ", _ds) + "\n]";
}
