// Real - Iterator | Đồ án Cửa hàng nông dược
// Duyệt danh mục sản phẩm theo nhiều cách mà không lộ cấu trúc lưu trữ bên trong
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

var dm = new DanhMucSanPham();
dm.Them(new SanPham("SP01", "Phân NPK 16-16-8", "Phân bón", 120, DateTime.Today.AddYears(2)));
dm.Them(new SanPham("SP02", "Thuốc trừ sâu Virtako", "Thuốc trừ sâu", 8, DateTime.Today.AddDays(20)));
dm.Them(new SanPham("SP03", "Thuốc nấm Tilt Super", "Thuốc trừ bệnh", 40, DateTime.Today.AddMonths(10)));
dm.Them(new SanPham("SP04", "Phân Ure", "Phân bón", 5, DateTime.Today.AddYears(1)));
dm.Them(new SanPham("SP05", "Thuốc rầy Chess", "Thuốc trừ sâu", 25, DateTime.Today.AddDays(45)));

In("Tất cả sản phẩm", dm.TaoIterator());
In("Nhóm: Phân bón", dm.TaoIteratorTheoNhom("Phân bón"));
In("Sắp hết hạn (≤ 60 ngày)", dm.TaoIteratorSapHetHan(60));
In("Tồn kho thấp (< 10)", dm.TaoIteratorTonThap(10));

static void In(string tieuDe, IIterator<SanPham> it)
{
    Console.WriteLine($"\n== {tieuDe} ==");
    while (it.CoTiep()) Console.WriteLine("  " + it.Tiep());
}

record SanPham(string Ma, string Ten, string Nhom, int TonKho, DateTime HanDung)
{
    public override string ToString() => $"{Ma} {Ten,-24} {Nhom,-15} tồn {TonKho,4}  HSD {HanDung:dd/MM/yyyy}";
}

interface IIterator<T> { bool CoTiep(); T Tiep(); }

class DanhMucSanPham
{
    private readonly List<SanPham> _ds = new();
    public void Them(SanPham sp) => _ds.Add(sp);

    public IIterator<SanPham> TaoIterator() => new IteratorLoc(_ds, _ => true);
    public IIterator<SanPham> TaoIteratorTheoNhom(string nhom) => new IteratorLoc(_ds, s => s.Nhom == nhom);
    public IIterator<SanPham> TaoIteratorSapHetHan(int soNgay) =>
        new IteratorLoc(_ds.OrderBy(s => s.HanDung).ToList(), s => (s.HanDung - DateTime.Today).TotalDays <= soNgay);
    public IIterator<SanPham> TaoIteratorTonThap(int nguong) => new IteratorLoc(_ds, s => s.TonKho < nguong);

    private class IteratorLoc(List<SanPham> ds, Func<SanPham, bool> dieuKien) : IIterator<SanPham>
    {
        int _i = -1;
        public bool CoTiep()
        {
            for (int j = _i + 1; j < ds.Count; j++) if (dieuKien(ds[j])) return true;
            return false;
        }
        public SanPham Tiep()
        {
            while (++_i < ds.Count) if (dieuKien(ds[_i])) return ds[_i];
            throw new InvalidOperationException("Hết phần tử");
        }
    }
}
