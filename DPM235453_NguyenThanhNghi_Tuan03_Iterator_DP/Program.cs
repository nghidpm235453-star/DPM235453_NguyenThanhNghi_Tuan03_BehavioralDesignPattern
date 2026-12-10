// Bài 1 - Iterator: Playlist duyệt tuần tự và ngẫu nhiên
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

var pl = new Playlist();
pl.Them(new BaiHat("Lạc Trôi", "Sơn Tùng"));
pl.Them(new BaiHat("Hãy Trao Cho Anh", "Sơn Tùng"));
pl.Them(new BaiHat("Nơi Này Có Anh", "Sơn Tùng"));
pl.Them(new BaiHat("See Tình", "Hoàng Thuỳ Linh"));

Console.WriteLine("== Phát tuần tự ==");
Phat(pl.TaoIteratorTuanTu());
Console.WriteLine("== Phát ngẫu nhiên ==");
Phat(pl.TaoIteratorNgauNhien());

static void Phat(IIterator<BaiHat> it)
{
    while (it.CoTiep()) Console.WriteLine("  ♪ " + it.Tiep());
}

record BaiHat(string Ten, string CaSi) { public override string ToString() => $"{Ten} - {CaSi}"; }

interface IIterator<T> { bool CoTiep(); T Tiep(); }

class Playlist
{
    private readonly List<BaiHat> _ds = new();
    public void Them(BaiHat b) => _ds.Add(b);
    public IIterator<BaiHat> TaoIteratorTuanTu() => new IteratorTuanTu(_ds);
    public IIterator<BaiHat> TaoIteratorNgauNhien() => new IteratorNgauNhien(_ds);

    class IteratorTuanTu(List<BaiHat> ds) : IIterator<BaiHat>
    {
        int _i;
        public bool CoTiep() => _i < ds.Count;
        public BaiHat Tiep() => ds[_i++];
    }
    class IteratorNgauNhien : IIterator<BaiHat>
    {
        readonly List<BaiHat> _ds; readonly int[] _thuTu; int _i;
        public IteratorNgauNhien(List<BaiHat> ds)
        {
            _ds = ds;
            _thuTu = Enumerable.Range(0, ds.Count).OrderBy(_ => Random.Shared.Next()).ToArray();
        }
        public bool CoTiep() => _i < _thuTu.Length;
        public BaiHat Tiep() => _ds[_thuTu[_i++]];
    }
}
