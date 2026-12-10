// Real - Command | Đồ án Cửa hàng nông dược
// Nhập kho / xuất kho / điều chỉnh giá dưới dạng lệnh, hỗ trợ hoàn tác và nhật ký
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

var kho = new Kho();
kho.ThemSanPham("Phân DAP", 20, 650_000);
kho.ThemSanPham("Thuốc rầy Chess", 15, 185_000);
var ql = new QuanLyLenh(kho);

ql.Chay(new NhapKho(kho, "Phân DAP", 30));
ql.Chay(new XuatKho(kho, "Thuốc rầy Chess", 5));
ql.Chay(new DoiGia(kho, "Phân DAP", 680_000));
ql.Chay(new XuatKho(kho, "Thuốc rầy Chess", 50)); // không đủ hàng
ql.HoanTac();
ql.HoanTac();
ql.InNhatKy();

class Kho
{
    public Dictionary<string, (int SoLuong, int Gia)> Hang { get; } = new();
    public void ThemSanPham(string ten, int sl, int gia) => Hang[ten] = (sl, gia);
    public void In() => Console.WriteLine("    Kho: " + string.Join(" | ", Hang.Select(h => $"{h.Key}: {h.Value.SoLuong} ({h.Value.Gia:N0} đ)")));
}

interface ILenh { string MoTa { get; } bool ThucHien(); void HoanTac(); }

class NhapKho(Kho k, string sp, int sl) : ILenh
{
    public string MoTa => $"Nhập {sl} {sp}";
    public bool ThucHien() { var h = k.Hang[sp]; k.Hang[sp] = (h.SoLuong + sl, h.Gia); return true; }
    public void HoanTac() { var h = k.Hang[sp]; k.Hang[sp] = (h.SoLuong - sl, h.Gia); }
}
class XuatKho(Kho k, string sp, int sl) : ILenh
{
    public string MoTa => $"Xuất {sl} {sp}";
    public bool ThucHien()
    {
        var h = k.Hang[sp];
        if (h.SoLuong < sl) return false;
        k.Hang[sp] = (h.SoLuong - sl, h.Gia); return true;
    }
    public void HoanTac() { var h = k.Hang[sp]; k.Hang[sp] = (h.SoLuong + sl, h.Gia); }
}
class DoiGia(Kho k, string sp, int giaMoi) : ILenh
{
    int _giaCu;
    public string MoTa => $"Đổi giá {sp} -> {giaMoi:N0} đ";
    public bool ThucHien() { var h = k.Hang[sp]; _giaCu = h.Gia; k.Hang[sp] = (h.SoLuong, giaMoi); return true; }
    public void HoanTac() { var h = k.Hang[sp]; k.Hang[sp] = (h.SoLuong, _giaCu); }
}

class QuanLyLenh(Kho kho)
{
    readonly Stack<ILenh> _daLam = new();
    readonly List<string> _nhatKy = new();
    public void Chay(ILenh l)
    {
        bool ok = l.ThucHien();
        Console.WriteLine($"{(ok ? "✓" : "✗")} {l.MoTa}" + (ok ? "" : " (không đủ hàng)"));
        if (ok) { _daLam.Push(l); _nhatKy.Add($"{DateTime.Now:HH:mm:ss} {l.MoTa}"); }
        kho.In();
    }
    public void HoanTac()
    {
        if (!_daLam.TryPop(out var l)) return;
        l.HoanTac();
        _nhatKy.Add($"{DateTime.Now:HH:mm:ss} Hoàn tác: {l.MoTa}");
        Console.WriteLine($"↶ Hoàn tác: {l.MoTa}");
        kho.In();
    }
    public void InNhatKy() { Console.WriteLine("\nNhật ký kho:"); _nhatKy.ForEach(x => Console.WriteLine("  " + x)); }
}
