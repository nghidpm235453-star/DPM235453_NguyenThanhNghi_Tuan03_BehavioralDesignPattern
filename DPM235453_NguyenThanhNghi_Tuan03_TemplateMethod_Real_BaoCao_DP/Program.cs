// Real - Template Method | Đồ án Cửa hàng nông dược
// Các báo cáo dùng chung quy trình: lấy dữ liệu -> lọc -> tính tổng -> in
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

var duLieu = new List<SanPham>
{
    new("Phân DAP", "Phân bón", 35, 650_000, 120, DateTime.Today.AddYears(2)),
    new("Thuốc rầy Chess", "Thuốc BVTV", 4, 185_000, 60, DateTime.Today.AddMonths(9)),
    new("Thuốc nấm Anvil", "Thuốc BVTV", 18, 140_000, 45, DateTime.Today.AddDays(20)),
    new("Phân Ure", "Phân bón", 3, 480_000, 200, DateTime.Today.AddYears(1)),
};

new BaoCaoDoanhThu().Xuat(duLieu);
new BaoCaoTonKhoThap().Xuat(duLieu);
new BaoCaoSapHetHan().Xuat(duLieu);

record SanPham(string Ten, string Nhom, int TonKho, int GiaBan, int DaBanTrongThang, DateTime HanDung);

abstract class BaoCao
{
    // Template method
    public void Xuat(List<SanPham> ds)
    {
        Console.WriteLine($"\n===== {TieuDe} - {DateTime.Today:MM/yyyy} =====");
        var loc = ds.Where(Loc).ToList();
        if (loc.Count == 0) { Console.WriteLine("  (không có dữ liệu)"); return; }
        foreach (var sp in loc) Console.WriteLine("  " + Dong(sp));
        InTongKet(loc);
    }
    protected abstract string TieuDe { get; }
    protected virtual bool Loc(SanPham sp) => true;   // hook
    protected abstract string Dong(SanPham sp);
    protected virtual void InTongKet(List<SanPham> ds) => Console.WriteLine($"  Tổng: {ds.Count} sản phẩm");
}

class BaoCaoDoanhThu : BaoCao
{
    protected override string TieuDe => "BÁO CÁO DOANH THU";
    protected override string Dong(SanPham s) => $"{s.Ten,-18} {s.DaBanTrongThang,4} x {s.GiaBan,9:N0} = {(long)s.DaBanTrongThang * s.GiaBan,14:N0}";
    protected override void InTongKet(List<SanPham> ds)
    {
        foreach (var n in ds.GroupBy(s => s.Nhom))
            Console.WriteLine($"  Nhóm {n.Key,-12}: {n.Sum(s => (long)s.DaBanTrongThang * s.GiaBan),14:N0} đ");
        Console.WriteLine($"  TỔNG DOANH THU     : {ds.Sum(s => (long)s.DaBanTrongThang * s.GiaBan),14:N0} đ");
    }
}
class BaoCaoTonKhoThap : BaoCao
{
    protected override string TieuDe => "SẢN PHẨM CẦN NHẬP THÊM (tồn < 10)";
    protected override bool Loc(SanPham s) => s.TonKho < 10;
    protected override string Dong(SanPham s) => $"{s.Ten,-18} còn {s.TonKho,3} | đề xuất nhập {Math.Max(10, s.DaBanTrongThang / 2)}";
}
class BaoCaoSapHetHan : BaoCao
{
    protected override string TieuDe => "THUỐC/PHÂN SẮP HẾT HẠN (≤ 30 ngày)";
    protected override bool Loc(SanPham s) => (s.HanDung - DateTime.Today).TotalDays <= 30;
    protected override string Dong(SanPham s) => $"{s.Ten,-18} HSD {s.HanDung:dd/MM/yyyy} | tồn {s.TonKho}";
}
