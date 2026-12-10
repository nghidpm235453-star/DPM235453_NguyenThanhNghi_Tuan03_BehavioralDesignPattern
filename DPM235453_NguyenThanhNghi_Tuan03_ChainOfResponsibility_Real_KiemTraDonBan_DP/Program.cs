// Real - Chain of Responsibility | Đồ án Cửa hàng nông dược
// Kiểm tra đơn bán qua chuỗi: Tồn kho -> Hạn dùng -> Thuốc hạn chế -> Công nợ
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

var chuoi = new KiemTraTonKho();
chuoi.Noi(new KiemTraHanDung()).Noi(new KiemTraThuocHanChe()).Noi(new KiemTraCongNo());

var dsDon = new[]
{
    new DonBan("Ông Sáu", new SanPham("Phân NPK 20-20-15", 50, DateTime.Today.AddYears(1), false), 10, 0, false),
    new DonBan("Chú Tư", new SanPham("Thuốc trừ sâu Regent", 5, DateTime.Today.AddMonths(6), false), 8, 0, false),
    new DonBan("Anh Ba", new SanPham("Thuốc cỏ Paraquat", 20, DateTime.Today.AddMonths(8), true), 2, 0, false),
    new DonBan("Cô Năm", new SanPham("Thuốc nấm Anvil", 30, DateTime.Today.AddDays(-3), false), 1, 0, true),
    new DonBan("Bác Hai", new SanPham("Phân Ure Phú Mỹ", 100, DateTime.Today.AddYears(2), false), 5, 6_000_000, false),
};

foreach (var don in dsDon)
{
    Console.WriteLine($"\nĐơn của {don.KhachHang}: {don.SoLuong} x {don.SanPham.Ten}");
    if (chuoi.XuLy(don)) Console.WriteLine("  => ĐƠN HỢP LỆ, cho phép lập hoá đơn");
}

record SanPham(string Ten, int TonKho, DateTime HanDung, bool HanChe);
record DonBan(string KhachHang, SanPham SanPham, int SoLuong, int NoCu, bool CoChungChi);

abstract class BuocKiemTra
{
    private BuocKiemTra? _tiep;
    public BuocKiemTra Noi(BuocKiemTra b) { _tiep = b; return b; }
    public bool XuLy(DonBan don)
    {
        var loi = KiemTra(don);
        if (loi != null) { Console.WriteLine($"  [X] {GetType().Name}: {loi}"); return false; }
        Console.WriteLine($"  [✓] {GetType().Name}");
        return _tiep?.XuLy(don) ?? true;
    }
    protected abstract string? KiemTra(DonBan don);
}

class KiemTraTonKho : BuocKiemTra
{
    protected override string? KiemTra(DonBan d) =>
        d.SoLuong > d.SanPham.TonKho ? $"chỉ còn {d.SanPham.TonKho} trong kho" : null;
}
class KiemTraHanDung : BuocKiemTra
{
    protected override string? KiemTra(DonBan d) =>
        d.SanPham.HanDung < DateTime.Today ? $"sản phẩm đã hết hạn ({d.SanPham.HanDung:dd/MM/yyyy})" : null;
}
class KiemTraThuocHanChe : BuocKiemTra
{
    protected override string? KiemTra(DonBan d) =>
        d.SanPham.HanChe && !d.CoChungChi ? "thuốc hạn chế, khách cần chứng chỉ/giấy phép" : null;
}
class KiemTraCongNo : BuocKiemTra
{
    const int HanMucNo = 5_000_000;
    protected override string? KiemTra(DonBan d) =>
        d.NoCu > HanMucNo ? $"nợ cũ {d.NoCu:N0} đ vượt hạn mức {HanMucNo:N0} đ" : null;
}
