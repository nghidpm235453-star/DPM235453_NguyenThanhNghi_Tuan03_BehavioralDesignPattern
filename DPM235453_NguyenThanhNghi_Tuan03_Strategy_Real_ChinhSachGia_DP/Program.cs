// Real - Strategy | Đồ án Cửa hàng nông dược
// Tính giá bán theo loại khách: lẻ, khách quen, đại lý cấp 2, khuyến mãi mùa vụ
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

var gio = new List<DongHang>
{
    new("Phân NPK 20-20-15 (bao 50kg)", 10, 720_000),
    new("Thuốc trừ sâu Regent (chai)", 6, 95_000),
};

var banHang = new TinhTienBanHang(new GiaBanLe());
foreach (var cs in new IChinhSachGia[] { new GiaBanLe(), new GiaKhachQuen(5), new GiaDaiLy(), new KhuyenMaiMuaVu("Đông Xuân", 8) })
{
    banHang.DatChinhSach(cs);
    banHang.TinhTien(gio);
}

record DongHang(string Ten, int SoLuong, int DonGia) { public long ThanhTien => (long)SoLuong * DonGia; }

interface IChinhSachGia { string Ten { get; } long TinhTong(List<DongHang> gio); }

class GiaBanLe : IChinhSachGia
{
    public string Ten => "Giá bán lẻ";
    public long TinhTong(List<DongHang> g) => g.Sum(x => x.ThanhTien);
}
class GiaKhachQuen(int phanTram) : IChinhSachGia
{
    public string Ten => $"Khách quen (-{phanTram}%)";
    public long TinhTong(List<DongHang> g) => g.Sum(x => x.ThanhTien) * (100 - phanTram) / 100;
}
class GiaDaiLy : IChinhSachGia
{
    // Đại lý cấp 2: chiết khấu theo số lượng từng dòng
    public string Ten => "Đại lý cấp 2 (chiết khấu theo SL)";
    public long TinhTong(List<DongHang> g) =>
        g.Sum(x => x.ThanhTien * (x.SoLuong >= 10 ? 88 : x.SoLuong >= 5 ? 93 : 100) / 100);
}
class KhuyenMaiMuaVu(string vu, int phanTram) : IChinhSachGia
{
    public string Ten => $"KM vụ {vu} (-{phanTram}% phân bón)";
    public long TinhTong(List<DongHang> g) =>
        g.Sum(x => x.Ten.StartsWith("Phân") ? x.ThanhTien * (100 - phanTram) / 100 : x.ThanhTien);
}

class TinhTienBanHang(IChinhSachGia chinhSach) // Context
{
    IChinhSachGia _cs = chinhSach;
    public void DatChinhSach(IChinhSachGia cs) => _cs = cs;
    public void TinhTien(List<DongHang> gio) => Console.WriteLine($"{_cs.Ten,-36}: {_cs.TinhTong(gio),12:N0} đ");
}
