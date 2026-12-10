// Bài 1 - Template Method: Pha đồ uống (trà, cà phê)
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

new CaPhe(themSua: true).Pha();
Console.WriteLine();
new Tra().Pha();

abstract class DoUong
{
    // Template method: cố định thứ tự các bước
    public void Pha()
    {
        Console.WriteLine($"=== Pha {Ten} ===");
        DunNuoc();
        Ngam();
        RotRaCoc();
        if (MuonThemGiaVi()) ThemGiaVi();
    }
    protected abstract string Ten { get; }
    void DunNuoc() => Console.WriteLine("1. Đun sôi nước");
    void RotRaCoc() => Console.WriteLine("3. Rót ra cốc");
    protected abstract void Ngam();
    protected abstract void ThemGiaVi();
    protected virtual bool MuonThemGiaVi() => true; // hook
}

class CaPhe(bool themSua) : DoUong
{
    protected override string Ten => "Cà phê";
    protected override void Ngam() => Console.WriteLine("2. Pha cà phê qua phin");
    protected override void ThemGiaVi() => Console.WriteLine("4. Thêm sữa đặc");
    protected override bool MuonThemGiaVi() => themSua;
}

class Tra : DoUong
{
    protected override string Ten => "Trà";
    protected override void Ngam() => Console.WriteLine("2. Ngâm túi trà 3 phút");
    protected override void ThemGiaVi() => Console.WriteLine("4. Thêm chanh");
}
