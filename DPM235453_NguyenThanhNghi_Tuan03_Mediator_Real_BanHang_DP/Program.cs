// Real - Mediator | Đồ án Cửa hàng nông dược
// Màn hình bán hàng điều phối Kho, Khách hàng (tích điểm/công nợ), Hoá đơn
// Các bộ phận không gọi trực tiếp nhau mà chỉ báo cho Mediator
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

var kho = new BoPhanKho();
var kh = new BoPhanKhachHang();
var hd = new BoPhanHoaDon();
var banHang = new ManHinhBanHang(kho, kh, hd);

banHang.BanHang("Chú Tư", "Phân DAP", 4, 650_000, ghiNo: false);
banHang.BanHang("Anh Ba", "Thuốc rầy Chess", 3, 185_000, ghiNo: true);
banHang.BanHang("Chú Tư", "Phân DAP", 50, 650_000, ghiNo: false);

interface IMediator { void ThongBao(object nguoiGui, string suKien, object duLieu); }

record GiaoDich(string Khach, string SanPham, int SoLuong, int DonGia, bool GhiNo) { public int Tien => SoLuong * DonGia; }

abstract class BoPhan { public IMediator? Mediator { get; set; } }

class BoPhanKho : BoPhan
{
    readonly Dictionary<string, int> _ton = new() { ["Phân DAP"] = 20, ["Thuốc rầy Chess"] = 10 };
    public void XuatHang(GiaoDich g)
    {
        if (_ton[g.SanPham] < g.SoLuong)
        {
            Console.WriteLine($"  Kho: không đủ {g.SanPham} (còn {_ton[g.SanPham]})");
            Mediator!.ThongBao(this, "HetHang", g); return;
        }
        _ton[g.SanPham] -= g.SoLuong;
        Console.WriteLine($"  Kho: xuất {g.SoLuong} {g.SanPham}, còn {_ton[g.SanPham]}");
        Mediator!.ThongBao(this, "DaXuat", g);
    }
}

class BoPhanKhachHang : BoPhan
{
    readonly Dictionary<string, (int Diem, int No)> _kh = new();
    public void CapNhat(GiaoDich g)
    {
        var c = _kh.GetValueOrDefault(g.Khach);
        c.Diem += g.Tien / 100_000;
        if (g.GhiNo) c.No += g.Tien;
        _kh[g.Khach] = c;
        Console.WriteLine($"  Khách {g.Khach}: điểm {c.Diem}, công nợ {c.No:N0} đ");
    }
}

class BoPhanHoaDon : BoPhan
{
    int _so = 1;
    public void Lap(GiaoDich g) =>
        Console.WriteLine($"  Hoá đơn HD{_so++:000}: {g.Khach} - {g.SoLuong} x {g.SanPham} = {g.Tien:N0} đ" + (g.GhiNo ? " (GHI NỢ)" : ""));
}

class ManHinhBanHang : IMediator
{
    readonly BoPhanKho _kho; readonly BoPhanKhachHang _kh; readonly BoPhanHoaDon _hd;
    public ManHinhBanHang(BoPhanKho kho, BoPhanKhachHang kh, BoPhanHoaDon hd)
    {
        (_kho, _kh, _hd) = (kho, kh, hd);
        kho.Mediator = kh.Mediator = hd.Mediator = this;
    }
    public void BanHang(string khach, string sp, int sl, int gia, bool ghiNo)
    {
        Console.WriteLine($"\n>> Bán {sl} {sp} cho {khach}");
        _kho.XuatHang(new GiaoDich(khach, sp, sl, gia, ghiNo));
    }
    public void ThongBao(object gui, string suKien, object duLieu)
    {
        var g = (GiaoDich)duLieu;
        switch (suKien)
        {
            case "DaXuat": _hd.Lap(g); _kh.CapNhat(g); break;
            case "HetHang": Console.WriteLine("  => Huỷ giao dịch, đề nghị đặt hàng nhà cung cấp"); break;
        }
    }
}
