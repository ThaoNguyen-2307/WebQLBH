using Microsoft.AspNetCore.Http;

// Thông tin nhân viên đang đăng nhập, lấy MỚI từ CSDL ở mỗi lần mở trang (xem SessionAuthorizeAttribute)
public class PhienNV
{
    public byte MaNV { get; set; }
    public string HoTen { get; set; } = "";
    public string TenDN { get; set; } = "";
    public bool LaQuanTri { get; set; }
}

public static class PhienLamViec
{
    public const string TenQuyenQuanTri = "Quản trị";   // phải trùng tên quyền trong bảng Quyen

    public static bool DaDangNhap(HttpContext c) => c.Items["MaNV"] is byte;
    public static byte MaNV(HttpContext c) => c.Items["MaNV"] is byte b ? b : (byte)0;
    public static bool LaQuanTri(HttpContext c) => c.Items["QuanTri"] is true;
    public static string HoTen(HttpContext c) => c.Items["HoTen"] as string ?? "";
}
