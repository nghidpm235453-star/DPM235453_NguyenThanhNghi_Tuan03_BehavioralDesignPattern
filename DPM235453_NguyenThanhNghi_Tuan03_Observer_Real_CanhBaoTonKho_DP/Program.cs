// Real - Observer | Đồ án Cửa hàng nông dược
// Kho phát sự kiện tồn thấp / sắp hết hạn; quản lý, nhà cung cấp, nhân viên được thông báo
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

var kho = new KhoHang();
kho.DangKy(new QuanLy("Chủ cửa hàng"));
kho.DangKy(new NhaCungCap("Đại lý Lộc Trời", "Thuốc rầy Chess"));
kho.DangKy(new NhanVienBanHang());

kho.Nhap(new SanPham("Thuốc rầy Chess", 12, DateTime.Today.AddMonths(8)));
kho.Nhap(new SanPham("Thuốc nấm Anvil", 30, DateTime.Today.AddDays(15)));
kho.Ban("Thuốc rầy Chess", 5);
kho.Ban("Thuốc rầy Chess", 4);
kho.KiemTraHanDung();

enum LoaiSuKien { TonThap, SapHetHan }
record SanPham(string Ten, int SoLuong, DateTime HanDung);
record SuKienKho(LoaiSuKien Loai, SanPham SanPham);

interface INguoiTheoDoi { void NhanThongBao(SuKienKho e); }

class KhoHang // Subject
{
    const int NguongTonThap = 5, NgayCanhBao = 30;
    readonly Dictionary<string, SanPham> _hang = new();
    readonly List<INguoiTheoDoi> _ds = new();

    public void DangKy(INguoiTheoDoi o) => _ds.Add(o);
    public void HuyDangKy(INguoiTheoDoi o) => _ds.Remove(o);
    void PhatThongBao(SuKienKho e) { foreach (var o in _ds) o.NhanThongBao(e); }

    public void Nhap(SanPham sp) { _hang[sp.Ten] = sp; Console.WriteLine($"Nhập kho: {sp.Ten} x{sp.SoLuong}"); }
    public void Ban(string ten, int sl)
    {
        var sp = _hang[ten] = _hang[ten] with { SoLuong = _hang[ten].SoLuong - sl };
        Console.WriteLine($"\nBán {sl} {ten}, còn {sp.SoLuong}");
        if (sp.SoLuong <= NguongTonThap) PhatThongBao(new SuKienKho(LoaiSuKien.TonThap, sp));
    }
    public void KiemTraHanDung()
    {
        Console.WriteLine("\nKiểm tra hạn dùng cuối ngày...");
        foreach (var sp in _hang.Values.Where(s => (s.HanDung - DateTime.Today).TotalDays <= NgayCanhBao))
            PhatThongBao(new SuKienKho(LoaiSuKien.SapHetHan, sp));
    }
}

class QuanLy(string ten) : INguoiTheoDoi
{
    public void NhanThongBao(SuKienKho e) => Console.WriteLine(e.Loai == LoaiSuKien.TonThap
        ? $"  [{ten}] Email: {e.SanPham.Ten} chỉ còn {e.SanPham.SoLuong}"
        : $"  [{ten}] Email: {e.SanPham.Ten} hết hạn ngày {e.SanPham.HanDung:dd/MM/yyyy}");
}
class NhaCungCap(string ten, string spPhuTrach) : INguoiTheoDoi
{
    public void NhanThongBao(SuKienKho e)
    {
        if (e.Loai == LoaiSuKien.TonThap && e.SanPham.Ten == spPhuTrach)
            Console.WriteLine($"  [{ten}] Nhận yêu cầu đặt thêm hàng: {spPhuTrach}");
    }
}
class NhanVienBanHang : INguoiTheoDoi
{
    public void NhanThongBao(SuKienKho e)
    {
        if (e.Loai == LoaiSuKien.SapHetHan)
            Console.WriteLine($"  [Nhân viên] Ưu tiên bán / xả hàng: {e.SanPham.Ten}");
    }
}
