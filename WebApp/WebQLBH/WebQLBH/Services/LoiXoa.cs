using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace WebQLBH.Services
{
    // Đổi lỗi SQL khi xóa (vướng khóa ngoại) thành thông báo tiếng Việt dễ hiểu
    public static class LoiXoa
    {
        private static readonly Dictionary<string, string> TenBang = new(StringComparer.OrdinalIgnoreCase)
        {
            ["CTBH"] = "chi tiết đơn bán",
            ["CTMH"] = "chi tiết đơn mua",
            ["DonBH"] = "đơn bán hàng",
            ["DonMH"] = "đơn mua hàng",
            ["SP"] = "sản phẩm",
            ["LoaiSP"] = "loại sản phẩm",
            ["NhomSP"] = "nhóm sản phẩm",
            ["DonViTinh"] = "đơn vị tính",
            ["KhachHang"] = "khách hàng",
            ["NhanVien"] = "nhân viên",
            ["PhongBan"] = "phòng ban",
            ["Quyen"] = "quyền",
            ["PhanQuyen"] = "phân quyền",
            ["NhaCC"] = "nhà cung cấp",
            ["Tinh"] = "tỉnh",
            ["XaPhuong"] = "xã/phường",
        };

        // Thông báo khi xóa thành công
        public static string DaXoa(string bang)
            => TenBang.TryGetValue(bang, out var ten) ? $"Đã xóa {ten}." : "Đã xóa thành công.";

        public static string ThongBao(Exception ex)
        {
            for (Exception? e = ex; e != null; e = e.InnerException)
            {
                if (e is SqlException se && se.Number == 547)   // vi phạm khóa ngoại
                {
                    var m = Regex.Match(se.Message, "table \"dbo\\.(\\w+)\"");
                    if (m.Success && TenBang.TryGetValue(m.Groups[1].Value, out var ten))
                        return $"Không xóa được vì vẫn còn {ten} đang dùng mục này. Hãy xóa các {ten} đó trước.";
                    return "Không xóa được vì vẫn còn dữ liệu khác đang dùng mục này. Hãy xóa dữ liệu liên quan trước.";
                }
            }
            return "Không xóa được: " + (ex.InnerException?.Message ?? ex.Message);
        }
    }
}
