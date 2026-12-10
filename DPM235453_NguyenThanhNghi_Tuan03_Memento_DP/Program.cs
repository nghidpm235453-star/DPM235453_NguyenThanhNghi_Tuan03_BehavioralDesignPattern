// Bài 1 - Memento: Lưu / tải trạng thái nhân vật game
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

var nv = new NhanVat("Hiệp Sĩ");
var kho = new KhoLuu();

nv.DanhQuai(30);
kho.Luu("Trước boss", nv.TaoMemento());
nv.In();

nv.BiDanh(90);
nv.In();

Console.WriteLine("Thua boss! Tải lại bản lưu...");
nv.KhoiPhuc(kho.Lay("Trước boss"));
nv.In();

// Memento: bất biến, chỉ chứa dữ liệu
record TrangThaiGame(int Mau, int Cap, int KinhNghiem, DateTime ThoiDiem);

class NhanVat(string ten) // Originator
{
    int _mau = 100, _cap = 1, _kn;
    public void DanhQuai(int kn) { _kn += kn; if (_kn >= 20) { _cap++; _kn -= 20; } Console.WriteLine($"{ten} đánh quái +{kn} KN"); }
    public void BiDanh(int st) { _mau = Math.Max(0, _mau - st); Console.WriteLine($"{ten} mất {st} máu"); }
    public TrangThaiGame TaoMemento() => new(_mau, _cap, _kn, DateTime.Now);
    public void KhoiPhuc(TrangThaiGame m) { _mau = m.Mau; _cap = m.Cap; _kn = m.KinhNghiem; }
    public void In() => Console.WriteLine($"  [{ten}] Máu: {_mau} | Cấp: {_cap} | KN: {_kn}");
}

class KhoLuu // Caretaker
{
    private readonly Dictionary<string, TrangThaiGame> _ds = new();
    public void Luu(string ten, TrangThaiGame m) { _ds[ten] = m; Console.WriteLine($"Đã lưu \"{ten}\" lúc {m.ThoiDiem:HH:mm:ss}"); }
    public TrangThaiGame Lay(string ten) => _ds[ten];
}
