using Microsoft.EntityFrameworkCore;
using WebQLBH.Data;
using WebQLBH.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddMemoryCache();              // dùng để đếm số lần đăng nhập sai
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o =>
{
    o.IdleTimeout = TimeSpan.FromHours(2);                       // 2 giờ không thao tác thì hết phiên
    o.Cookie.HttpOnly = true;                                    // JavaScript không đọc được cookie phiên
    o.Cookie.IsEssential = true;
    o.Cookie.SameSite = SameSiteMode.Lax;                        // hạn chế gửi cookie từ trang web khác
    o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});
builder.Services.AddDbContext<AppDbContext>(opt
=> opt.UseSqlServer(builder.Configuration.GetConnectionString("DbQLBHConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// Tiêu đề bảo mật cơ bản cho mọi trang
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
    ctx.Response.Headers["X-Frame-Options"] = "DENY";
    ctx.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    await next();
});

app.UseRouting();
app.UseSession();

// Khách hàng đang đăng nhập: hỏi lại CSDL ở mỗi lần mở trang.
//  - tài khoản bị quản trị xóa  -> đăng xuất ngay
//  - tên, địa chỉ bị sửa         -> cập nhật ngay (không phải đăng nhập lại)
app.Use(async (ctx, next) =>
{
    if (!Path.HasExtension(ctx.Request.Path.Value) && ctx.Session.GetInt32("MaKH") is int ma && ma >= short.MinValue && ma <= short.MaxValue)
    {
        KhachHang? kh = null;
        var loiCSDL = false;
        try { kh = ctx.RequestServices.GetRequiredService<AppDbContext>().KhachHang_CT((short)ma); }
        catch { loiCSDL = true; }   // lỗi kết nối tạm thời thì giữ nguyên phiên, không đăng xuất oan
        if (!loiCSDL)
        {
            if (kh == null)
            {
                foreach (var k in new[] { "MaKH", "HoTen", "TenKH", "DiaChi", "MaXP" }) ctx.Session.Remove(k);
            }
            else
            {
                ctx.Session.SetString("HoTen", (kh.HoKH.Trim() + " " + kh.TenKH.Trim()).Trim());
                ctx.Session.SetString("TenKH", kh.TenKH.Trim());
                ctx.Session.SetString("DiaChi", kh.DiaChi?.Trim() ?? "");
                ctx.Session.SetString("MaXP", kh.MaXP?.Trim() ?? "");
            }
        }
    }
    await next();
});

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
