// Bài 1 - Chain of Responsibility: Phê duyệt đơn xin nghỉ phép
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

var truongNhom = new TruongNhom();
truongNhom.DatTiepTheo(new TruongPhong()).DatTiepTheo(new GiamDoc());

foreach (var n in new[] { 1, 4, 8, 15 })
    truongNhom.XuLy(new DonNghiPhep("Nguyễn Văn A", n));

record DonNghiPhep(string NhanVien, int SoNgay);

abstract class NguoiDuyet
{
    private NguoiDuyet? _tiepTheo;
    public NguoiDuyet DatTiepTheo(NguoiDuyet n) { _tiepTheo = n; return n; }

    public void XuLy(DonNghiPhep don)
    {
        if (CoTheDuyet(don))
            Console.WriteLine($"{GetType().Name} duyệt đơn {don.SoNgay} ngày của {don.NhanVien}");
        else if (_tiepTheo != null)
        {
            Console.WriteLine($"{GetType().Name} không đủ quyền -> chuyển tiếp");
            _tiepTheo.XuLy(don);
        }
        else
            Console.WriteLine($"Đơn {don.SoNgay} ngày bị TỪ CHỐI: vượt quá thẩm quyền");
    }
    protected abstract bool CoTheDuyet(DonNghiPhep don);
}

class TruongNhom : NguoiDuyet { protected override bool CoTheDuyet(DonNghiPhep d) => d.SoNgay <= 2; }
class TruongPhong : NguoiDuyet { protected override bool CoTheDuyet(DonNghiPhep d) => d.SoNgay <= 5; }
class GiamDoc : NguoiDuyet { protected override bool CoTheDuyet(DonNghiPhep d) => d.SoNgay <= 10; }
