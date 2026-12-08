using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using WebQLBH.Data;

// [SessionAuthorize]                  : nhân viên hoặc quản trị đã đăng nhập
// [SessionAuthorize(QuanTri = true)]  : chỉ quản trị
//
// Khác bản cơ bản: KHÔNG tin vào dữ liệu cũ trong session. Mỗi lần mở trang đều hỏi lại CSDL
//  - nhân viên bị xóa           -> bị đăng xuất ngay
//  - quản trị bị thu hồi quyền  -> mất quyền ngay ở trang kế tiếp
//  - đổi tên                    -> tên hiển thị cập nhật ngay
public class SessionAuthorizeAttribute : ActionFilterAttribute
{
    public bool QuanTri { get; set; }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var http = context.HttpContext;
        var cuaDangNhap = QuanTri ? "QuanTri" : "Login";

        var maNV = http.Session.GetInt32("MaNV");
        if (maNV == null || maNV < 1 || maNV > 255)
        {
            context.Result = ChuyenDenDangNhap(context, cuaDangNhap, null);
            return;
        }

        var db = http.RequestServices.GetRequiredService<AppDbContext>();
        var p = db.NhanVien_PhienLamViec((byte)maNV.Value);
        if (p == null)
        {
            XoaPhien(http);
            context.Result = ChuyenDenDangNhap(context, cuaDangNhap,
                "Tài khoản không còn tồn tại. Vui lòng đăng nhập lại.");
            return;
        }

        // Dữ liệu tươi cho controller và view của lần mở trang này
        http.Items["MaNV"] = p.MaNV;
        http.Items["HoTen"] = p.HoTen;
        http.Items["QuanTri"] = p.LaQuanTri;
        http.Session.SetString("Username", p.TenDN);
        http.Session.SetString("DisplayName", p.HoTen);

        if (QuanTri && !p.LaQuanTri)
        {
            context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
            return;
        }

        // Không cho trình duyệt lưu cache: bấm Back sau khi đăng xuất không còn thấy dữ liệu cũ
        http.Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
        http.Response.Headers["Pragma"] = "no-cache";
        http.Response.Headers["Expires"] = "0";

        base.OnActionExecuting(context);
    }

    public static void XoaPhien(HttpContext http)
    {
        http.Session.Remove("MaNV");
        http.Session.Remove("Username");
        http.Session.Remove("DisplayName");
        http.Session.Remove("VaiTro");
    }

    private static IActionResult ChuyenDenDangNhap(ActionExecutingContext ctx, string action, string? loi)
    {
        var http = ctx.HttpContext;
        if (loi != null)
        {
            var f = http.RequestServices.GetRequiredService<ITempDataDictionaryFactory>();
            f.GetTempData(http)["Loi"] = loi;
        }
        var req = http.Request;
        object? route = req.Method == "GET" ? new { returnUrl = req.Path.ToString() + req.QueryString.ToString() } : null;
        return new RedirectToActionResult(action, "Account", route);
    }
}
