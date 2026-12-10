// Bài 1 - Mediator: Phòng chat nhóm
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

var phong = new PhongChat("Lớp DPM");
var an = new ThanhVien("An"); var binh = new ThanhVien("Bình"); var chi = new ThanhVien("Chi");
phong.ThamGia(an); phong.ThamGia(binh); phong.ThamGia(chi);

an.Gui("Chào cả lớp!");
binh.GuiRieng("Chi", "Tối nay học nhóm nhé?");
chi.Gui("Ok mọi người");

interface IMediator
{
    void GuiTatCa(ThanhVien nguoiGui, string tin);
    void GuiRieng(ThanhVien nguoiGui, string nguoiNhan, string tin);
}

class PhongChat(string ten) : IMediator
{
    private readonly Dictionary<string, ThanhVien> _tv = new();
    public void ThamGia(ThanhVien t)
    {
        _tv[t.Ten] = t; t.Phong = this;
        Console.WriteLine($"[{ten}] {t.Ten} đã tham gia");
    }
    public void GuiTatCa(ThanhVien gui, string tin)
    {
        foreach (var t in _tv.Values) if (t != gui) t.Nhan(gui.Ten, tin);
    }
    public void GuiRieng(ThanhVien gui, string nhan, string tin)
    {
        if (_tv.TryGetValue(nhan, out var t)) t.Nhan(gui.Ten + " (riêng)", tin);
    }
}

class ThanhVien(string ten)
{
    public string Ten => ten;
    public IMediator? Phong { get; set; }
    public void Gui(string tin) => Phong?.GuiTatCa(this, tin);
    public void GuiRieng(string nguoiNhan, string tin) => Phong?.GuiRieng(this, nguoiNhan, tin);
    public void Nhan(string tu, string tin) => Console.WriteLine($"  {Ten} nhận từ {tu}: {tin}");
}
