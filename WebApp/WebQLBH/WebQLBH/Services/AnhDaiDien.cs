using System.Text;

namespace WebQLBH.Services
{
    // Ảnh đại diện lưu thành file trong App_Data/avatars (không nằm trong wwwroot nên chỉ xem được qua CaNhan/Anh).
    // Tên file: kh_{MaKH}.ext hoặc nv_{MaNV}.ext  =>  khách hàng không cần thêm cột nào vào CSDL.
    public static class AnhDaiDien
    {
        private static string Thu(IWebHostEnvironment env) => Path.Combine(env.ContentRootPath, "App_Data", "avatars");

        public static string? Tim(IWebHostEnvironment env, string loai, int ma)
        {
            var d = Thu(env);
            return Directory.Exists(d) ? Directory.GetFiles(d, $"{loai}_{ma}.*").FirstOrDefault() : null;
        }

        public static string Mime(string file) => Path.GetExtension(file).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "image/jpeg"
        };

        public static void Xoa(IWebHostEnvironment env, string loai, int ma)
        {
            var d = Thu(env);
            if (!Directory.Exists(d)) return;
            foreach (var f in Directory.GetFiles(d, $"{loai}_{ma}.*")) File.Delete(f);
        }

        // Kiểm tra bằng nội dung file (không tin đuôi file): chỉ nhận JPG, PNG, WEBP, tối đa 2MB
        public static (bool Ok, string Msg, string? Ten) Luu(IWebHostEnvironment env, string loai, int ma, IFormFile f)
        {
            if (f.Length > 2 * 1024 * 1024) return (false, "Ảnh tối đa 2MB.", null);
            var h = new byte[12];
            int n;
            using (var s = f.OpenReadStream()) n = s.Read(h, 0, 12);
            string? ext = null;
            if (n >= 3 && h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF) ext = ".jpg";
            else if (n >= 8 && h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47) ext = ".png";
            else if (n >= 12 && Encoding.ASCII.GetString(h, 0, 4) == "RIFF" && Encoding.ASCII.GetString(h, 8, 4) == "WEBP") ext = ".webp";
            if (ext == null) return (false, "Chỉ nhận ảnh JPG, PNG hoặc WEBP.", null);

            Directory.CreateDirectory(Thu(env));
            Xoa(env, loai, ma);
            var ten = $"{loai}_{ma}{ext}";
            using (var o = File.Create(Path.Combine(Thu(env), ten))) f.CopyTo(o);
            return (true, "", ten);
        }
    }
}
