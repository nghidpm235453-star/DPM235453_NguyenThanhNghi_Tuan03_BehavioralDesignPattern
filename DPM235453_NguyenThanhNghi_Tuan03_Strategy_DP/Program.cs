// Bài 1 - Strategy: Chọn phương thức thanh toán lúc chạy
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

var gio = new GioHang();
gio.Them("Bàn phím", 450_000);
gio.Them("Chuột", 250_000);

gio.ThanhToan(new TienMat());
gio.ThanhToan(new TheNganHang("1234567812345678"));
gio.ThanhToan(new ViDienTu("MoMo", 0.02));

interface IThanhToan { void Tra(int soTien); }

class TienMat : IThanhToan
{
    public void Tra(int s) => Console.WriteLine($"  Thanh toán tiền mặt khi nhận hàng: {s:N0} đ");
}
class TheNganHang(string soThe) : IThanhToan
{
    public void Tra(int s) => Console.WriteLine($"  Quẹt thẻ ****{soThe[^4..]}: {s:N0} đ");
}
class ViDienTu(string ten, double hoanTien) : IThanhToan
{
    public void Tra(int s) => Console.WriteLine($"  Ví {ten}: {s:N0} đ, hoàn {s * hoanTien:N0} đ");
}

class GioHang // Context
{
    private readonly List<(string Ten, int Gia)> _sp = new();
    public void Them(string ten, int gia) => _sp.Add((ten, gia));
    public void ThanhToan(IThanhToan cachTra)
    {
        int tong = _sp.Sum(x => x.Gia);
        Console.WriteLine($"Giỏ hàng {_sp.Count} sản phẩm, tổng {tong:N0} đ");
        cachTra.Tra(tong);
    }
}
