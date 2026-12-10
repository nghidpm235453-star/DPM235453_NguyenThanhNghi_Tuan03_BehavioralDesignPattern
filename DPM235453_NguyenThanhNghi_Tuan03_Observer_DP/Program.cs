// Bài 1 - Observer: Trạm thời tiết thông báo cho các màn hình hiển thị
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

var tram = new TramThoiTiet();
var hienTai = new ManHinhHienTai();
var thongKe = new ManHinhThongKe();
var canhBao = new CanhBaoNangNong();
tram.DangKy(hienTai); tram.DangKy(thongKe); tram.DangKy(canhBao);

tram.CapNhat(30, 70);
tram.CapNhat(37, 55);
tram.HuyDangKy(canhBao);
Console.WriteLine("(Đã huỷ đăng ký cảnh báo)");
tram.CapNhat(39, 50);

interface IObserver { void NhanDuLieu(double nhietDo, double doAm); }

class TramThoiTiet // Subject
{
    private readonly List<IObserver> _ds = new();
    public void DangKy(IObserver o) => _ds.Add(o);
    public void HuyDangKy(IObserver o) => _ds.Remove(o);
    public void CapNhat(double t, double h)
    {
        Console.WriteLine($"\nTrạm đo: {t}°C, {h}%");
        foreach (var o in _ds) o.NhanDuLieu(t, h);
    }
}

class ManHinhHienTai : IObserver
{
    public void NhanDuLieu(double t, double h) => Console.WriteLine($"  [Hiện tại] {t}°C - độ ẩm {h}%");
}
class ManHinhThongKe : IObserver
{
    private readonly List<double> _ls = new();
    public void NhanDuLieu(double t, double h)
    {
        _ls.Add(t);
        Console.WriteLine($"  [Thống kê] TB {_ls.Average():F1}°C | Max {_ls.Max()} | Min {_ls.Min()}");
    }
}
class CanhBaoNangNong : IObserver
{
    public void NhanDuLieu(double t, double h)
    {
        if (t >= 35) Console.WriteLine("  [Cảnh báo] Nắng nóng! Hạn chế ra ngoài.");
    }
}
