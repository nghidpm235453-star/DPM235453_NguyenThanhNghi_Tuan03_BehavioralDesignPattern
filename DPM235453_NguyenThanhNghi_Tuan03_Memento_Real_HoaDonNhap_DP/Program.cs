// Real - Memento | Đồ án Cửa hàng nông dược
// Hoá đơn bán hàng đang soạn: lưu bản nháp, khôi phục khi nhập sai
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

var hd = new HoaDon("Chú Tư");
var lichSu = new LichSuHoaDon();

hd.ThemDong("Phân NPK 20-20-15", 5, 720_000);
hd.ThemDong("Thuốc trừ sâu Regent", 2, 95_000);
lichSu.Luu(hd.TaoBanLuu());
hd.In();

Console.WriteLine("\nNhân viên lỡ nhập sai số lượng và áp giảm giá nhầm:");
hd.ThemDong("Phân Ure", 500, 480_000);
hd.GiamGia(30);
lichSu.Luu(hd.TaoBanLuu());
hd.In();

Console.WriteLine("\nKhôi phục bản nháp trước đó:");
hd.KhoiPhuc(lichSu.QuayLai()!);
hd.In();

class HoaDon(string khach) // Originator
{
    List<(string Ten, int SL, int Gia)> _dong = new();
    int _giamGia;

    public void ThemDong(string ten, int sl, int gia) => _dong.Add((ten, sl, gia));
    public void GiamGia(int phanTram) => _giamGia = phanTram;

    public BanLuu TaoBanLuu() => new(new List<(string, int, int)>(_dong), _giamGia, DateTime.Now);
    public void KhoiPhuc(BanLuu b) { _dong = new List<(string, int, int)>(b.Dong); _giamGia = b.GiamGia; }

    public void In()
    {
        Console.WriteLine($"  Hoá đơn - khách: {khach}");
        foreach (var d in _dong) Console.WriteLine($"    {d.Ten,-24} {d.SL,4} x {d.Gia,9:N0} = {d.SL * d.Gia,12:N0}");
        long tong = _dong.Sum(d => (long)d.SL * d.Gia);
        Console.WriteLine($"    Giảm {_giamGia}% | Thanh toán: {tong * (100 - _giamGia) / 100:N0} đ");
    }

    // Memento: bất biến
    public record BanLuu(IReadOnlyList<(string Ten, int SL, int Gia)> Dong, int GiamGia, DateTime ThoiDiem);
}

class LichSuHoaDon // Caretaker
{
    readonly Stack<HoaDon.BanLuu> _ds = new();
    public void Luu(HoaDon.BanLuu b) { _ds.Push(b); Console.WriteLine($"  [Lưu nháp #{_ds.Count} lúc {b.ThoiDiem:HH:mm:ss}]"); }
    public HoaDon.BanLuu? QuayLai()
    {
        if (_ds.Count > 1) _ds.Pop();   // bỏ bản hiện tại
        return _ds.Count > 0 ? _ds.Peek() : null;
    }
}
