// Bài 1 - State: Máy bán nước tự động
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

var may = new MayBanNuoc(soLon: 2, gia: 10_000);
may.NhanChonNuoc();
may.BoTien(5_000);
may.BoTien(5_000);
may.NhanChonNuoc();
may.BoTien(20_000);
may.NhanChonNuoc();
may.BoTien(10_000);

interface ITrangThai
{
    void BoTien(MayBanNuoc m, int tien);
    void ChonNuoc(MayBanNuoc m);
}

class MayBanNuoc
{
    public ITrangThai TrangThai { get; set; }
    public int SoLon { get; set; }
    public int Gia { get; }
    public int TienDaBo { get; set; }
    public MayBanNuoc(int soLon, int gia) { SoLon = soLon; Gia = gia; TrangThai = soLon > 0 ? new ChoTien() : new HetHang(); }
    public void BoTien(int t) { Console.Write($"Bỏ {t:N0} đ -> "); TrangThai.BoTien(this, t); }
    public void NhanChonNuoc() { Console.Write("Chọn nước -> "); TrangThai.ChonNuoc(this); }
}

class ChoTien : ITrangThai
{
    public void BoTien(MayBanNuoc m, int t)
    {
        m.TienDaBo += t;
        Console.WriteLine($"đã nhận {m.TienDaBo:N0} đ");
        if (m.TienDaBo >= m.Gia) m.TrangThai = new DuTien();
    }
    public void ChonNuoc(MayBanNuoc m) => Console.WriteLine($"chưa đủ tiền (cần {m.Gia:N0} đ)");
}

class DuTien : ITrangThai
{
    public void BoTien(MayBanNuoc m, int t) => Console.WriteLine($"đã đủ tiền, trả lại {t:N0} đ");
    public void ChonNuoc(MayBanNuoc m)
    {
        m.SoLon--;
        int thua = m.TienDaBo - m.Gia;
        Console.WriteLine($"rơi 1 lon nước" + (thua > 0 ? $", thối {thua:N0} đ" : ""));
        m.TienDaBo = 0;
        m.TrangThai = m.SoLon > 0 ? new ChoTien() : new HetHang();
    }
}

class HetHang : ITrangThai
{
    public void BoTien(MayBanNuoc m, int t) => Console.WriteLine($"máy hết hàng, trả lại {t:N0} đ");
    public void ChonNuoc(MayBanNuoc m) => Console.WriteLine("máy hết hàng");
}
