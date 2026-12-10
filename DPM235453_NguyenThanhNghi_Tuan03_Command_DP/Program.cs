// Bài 1 - Command: Điều khiển từ xa (đèn, quạt) có hoàn tác
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

var den = new Den("phòng khách");
var quat = new Quat();
var remote = new DieuKhien();
remote.GanNut(0, new BatDen(den), new TatDen(den));
remote.GanNut(1, new TangQuat(quat), new GiamQuat(quat));

remote.NhanBat(0);
remote.NhanBat(1);
remote.NhanBat(1);
remote.NhanTat(0);
remote.HoanTac();
remote.HoanTac();

interface ILenh { void ThucHien(); void HoanTac(); }

class Den(string ten)
{
    public void Bat() => Console.WriteLine($"Đèn {ten}: BẬT");
    public void Tat() => Console.WriteLine($"Đèn {ten}: TẮT");
}
class Quat
{
    public int Muc { get; private set; }
    public void DatMuc(int m) { Muc = Math.Clamp(m, 0, 3); Console.WriteLine($"Quạt: mức {Muc}"); }
}

class BatDen(Den d) : ILenh { public void ThucHien() => d.Bat(); public void HoanTac() => d.Tat(); }
class TatDen(Den d) : ILenh { public void ThucHien() => d.Tat(); public void HoanTac() => d.Bat(); }
class TangQuat(Quat q) : ILenh
{
    int _truoc;
    public void ThucHien() { _truoc = q.Muc; q.DatMuc(q.Muc + 1); }
    public void HoanTac() => q.DatMuc(_truoc);
}
class GiamQuat(Quat q) : ILenh
{
    int _truoc;
    public void ThucHien() { _truoc = q.Muc; q.DatMuc(q.Muc - 1); }
    public void HoanTac() => q.DatMuc(_truoc);
}

class DieuKhien // Invoker
{
    readonly ILenh[] _bat = new ILenh[2], _tat = new ILenh[2];
    readonly Stack<ILenh> _lichSu = new();
    public void GanNut(int i, ILenh bat, ILenh tat) { _bat[i] = bat; _tat[i] = tat; }
    public void NhanBat(int i) => Chay(_bat[i]);
    public void NhanTat(int i) => Chay(_tat[i]);
    void Chay(ILenh l) { l.ThucHien(); _lichSu.Push(l); }
    public void HoanTac()
    {
        if (_lichSu.Count == 0) return;
        Console.Write("[Hoàn tác] ");
        _lichSu.Pop().HoanTac();
    }
}
