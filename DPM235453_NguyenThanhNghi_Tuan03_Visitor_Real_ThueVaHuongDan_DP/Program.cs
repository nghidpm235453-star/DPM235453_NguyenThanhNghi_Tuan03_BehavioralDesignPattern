// Real - Visitor | Đồ án Cửa hàng nông dược
// Thêm thao tác mới (tính thuế, in hướng dẫn an toàn) cho các loại sản phẩm mà không sửa lớp sản phẩm
// Lưu ý: thuế suất trong bài là số giả định để minh hoạ
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

var hoaDon = new List<ISanPham>
{
    new PhanBon("Phân NPK 20-20-15", 720_000, 5),
    new ThuocBVTV("Thuốc trừ sâu Regent", 95_000, 4, "Fipronil", nhomDoc: 2),
    new GiongCayTrong("Lúa giống OM5451", 18_000, 100),
};

var thue = new TinhThue();
foreach (var sp in hoaDon) sp.ChapNhan(thue);
Console.WriteLine($"Tổng thuế: {thue.Tong:N0} đ\n");

var hd = new InHuongDanAnToan();
foreach (var sp in hoaDon) sp.ChapNhan(hd);

interface IVisitor { void Tham(PhanBon sp); void Tham(ThuocBVTV sp); void Tham(GiongCayTrong sp); }
interface ISanPham { string Ten { get; } void ChapNhan(IVisitor v); }

class PhanBon(string ten, int gia, int soBao) : ISanPham
{
    public string Ten => ten; public int Gia => gia; public int SoLuong => soBao;
    public void ChapNhan(IVisitor v) => v.Tham(this);
}
class ThuocBVTV(string ten, int gia, int soChai, string hoatChat, int nhomDoc) : ISanPham
{
    public string Ten => ten; public int Gia => gia; public int SoLuong => soChai;
    public string HoatChat => hoatChat; public int NhomDoc => nhomDoc;
    public void ChapNhan(IVisitor v) => v.Tham(this);
}
class GiongCayTrong(string ten, int giaKg, int soKg) : ISanPham
{
    public string Ten => ten; public int Gia => giaKg; public int SoLuong => soKg;
    public void ChapNhan(IVisitor v) => v.Tham(this);
}

class TinhThue : IVisitor
{
    public long Tong { get; private set; }
    void Cong(string ten, long thanhTien, int tl)
    {
        long t = thanhTien * tl / 100; Tong += t;
        Console.WriteLine($"  {ten,-22} {thanhTien,12:N0} đ  thuế {tl,2}% = {t,10:N0} đ");
    }
    public void Tham(PhanBon s) => Cong(s.Ten, (long)s.Gia * s.SoLuong, 5);
    public void Tham(ThuocBVTV s) => Cong(s.Ten, (long)s.Gia * s.SoLuong, 5);
    public void Tham(GiongCayTrong s) => Cong(s.Ten, (long)s.Gia * s.SoLuong, 0);
}

class InHuongDanAnToan : IVisitor
{
    public void Tham(PhanBon s) =>
        Console.WriteLine($"[{s.Ten}] Bảo quản nơi khô ráo, tránh mưa nắng; bón đúng liều theo bao bì.");
    public void Tham(ThuocBVTV s) =>
        Console.WriteLine($"[{s.Ten}] Hoạt chất {s.HoatChat}, nhóm độc {s.NhomDoc}: mang bảo hộ khi phun, " +
                          "tuân thủ thời gian cách ly, để xa trẻ em, không phun ngược gió.");
    public void Tham(GiongCayTrong s) =>
        Console.WriteLine($"[{s.Ten}] Ngâm ủ đúng kỹ thuật, kiểm tra tỷ lệ nảy mầm trước khi sạ.");
}
