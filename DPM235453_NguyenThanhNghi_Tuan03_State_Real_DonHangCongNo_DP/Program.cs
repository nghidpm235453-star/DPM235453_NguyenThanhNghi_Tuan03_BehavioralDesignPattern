// Real - State | Đồ án Cửa hàng nông dược
// Đơn hàng có thể bán chịu (ghi nợ đến cuối vụ) - đặc thù của cửa hàng vật tư nông nghiệp
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

var d1 = new DonHang("DH001", "Chú Tư", 3_000_000);
d1.ThanhToan(3_000_000); d1.GiaoHang();

var d2 = new DonHang("DH002", "Anh Ba", 8_500_000);
d2.GhiNo(); d2.GiaoHang(); d2.ThanhToan(5_000_000); d2.ThanhToan(3_500_000); d2.Huy();

var d3 = new DonHang("DH003", "Cô Năm", 1_200_000);
d3.GiaoHang(); d3.Huy();

abstract class TrangThai
{
    public abstract string Ten { get; }
    public virtual void ThanhToan(DonHang d, int tien) => Loi(d, "thanh toán");
    public virtual void GhiNo(DonHang d) => Loi(d, "ghi nợ");
    public virtual void GiaoHang(DonHang d) => Loi(d, "giao hàng");
    public virtual void Huy(DonHang d) => Loi(d, "huỷ");
    static void Loi(DonHang d, string hd) => Console.WriteLine($"  ✗ Không thể {hd} khi đơn \"{d.TrangThai.Ten}\"");
}

class ChoThanhToan : TrangThai
{
    public override string Ten => "Chờ thanh toán";
    public override void ThanhToan(DonHang d, int tien) { d.ConNo -= tien; d.Doi(d.ConNo <= 0 ? new DaThanhToan() : new DangNo()); }
    public override void GhiNo(DonHang d) => d.Doi(new DangNo());
    public override void Huy(DonHang d) => d.Doi(new DaHuy());
}
class DangNo : TrangThai
{
    public override string Ten => "Đang nợ (trả cuối vụ)";
    public override void ThanhToan(DonHang d, int tien)
    {
        d.ConNo -= tien;
        Console.WriteLine($"  Trả nợ {tien:N0} đ, còn nợ {Math.Max(0, d.ConNo):N0} đ");
        if (d.ConNo <= 0) d.Doi(d.DaGiao ? new HoanTat() : new DaThanhToan());
    }
    public override void GiaoHang(DonHang d) { d.DaGiao = true; Console.WriteLine("  Đã giao hàng (khách mua chịu)"); }
}
class DaThanhToan : TrangThai
{
    public override string Ten => "Đã thanh toán";
    public override void GiaoHang(DonHang d) { d.DaGiao = true; d.Doi(new HoanTat()); }
}
class HoanTat : TrangThai { public override string Ten => "Hoàn tất"; }
class DaHuy : TrangThai { public override string Ten => "Đã huỷ"; }

class DonHang
{
    public string Ma { get; }
    public TrangThai TrangThai { get; private set; } = new ChoThanhToan();
    public int ConNo { get; set; }
    public bool DaGiao { get; set; }
    public DonHang(string ma, string khach, int tongTien)
    {
        Ma = ma; ConNo = tongTien;
        Console.WriteLine($"\n[{ma}] {khach} - {tongTien:N0} đ -> {TrangThai.Ten}");
    }
    public void Doi(TrangThai moi) { Console.WriteLine($"  {TrangThai.Ten} -> {moi.Ten}"); TrangThai = moi; }
    public void ThanhToan(int tien) => TrangThai.ThanhToan(this, tien);
    public void GhiNo() => TrangThai.GhiNo(this);
    public void GiaoHang() => TrangThai.GiaoHang(this);
    public void Huy() => TrangThai.Huy(this);
}
