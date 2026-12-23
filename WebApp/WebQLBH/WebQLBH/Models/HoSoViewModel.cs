using WebQLBH.Services;

namespace WebQLBH.Models
{
    public class HoSoViewModel
    {
        public string Loai { get; set; } = "kh";          // kh = khách hàng, nv = nhân viên / quản trị
        public string Muc { get; set; } = "ho-so";        // ho-so | mat-khau | don-mua
        public string Tab { get; set; } = "tat-ca";       // tat-ca | dang-xu-ly | van-chuyen | da-giao
        public string VaiTro { get; set; } = "";
        public bool CoKH { get; set; }
        public bool CoNV { get; set; }
        public bool CoAnh { get; set; }
        public long AnhV { get; set; }                    // chống trình duyệt giữ ảnh cũ
        public string Ho { get; set; } = "";
        public string Ten { get; set; } = "";
        public string TenDN { get; set; } = "";
        public string MaXP { get; set; } = "";
        public string MaTinh { get; set; } = "";
        public string? DienThoai { get; set; }
        public string? Email { get; set; }
        public string? DiaChi { get; set; }
        public string? PhongBan { get; set; }
        public List<DonView> Don { get; set; } = new();
        public int[] Dem { get; set; } = new int[5];      // [0] tất cả, [1] đang xử lý, [2] vận chuyển, [3] đã giao, [4] đã hủy
        public string HoTen => (Ho + " " + Ten).Trim();
    }
}
