using System.Globalization;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebQLBH.Data;

namespace WebQLBH.Services
{
    // Danh sách chọn Xã/Phường cho các form quản lý: gom theo tỉnh/thành (optgroup) để dễ tìm trong hơn 3.000 xã/phường
    public static class DanhSachChon
    {
        public static List<SelectListItem> XaPhuong(AppDbContext c)
        {
            var vn = StringComparer.Create(new CultureInfo("vi-VN"), true);
            var nhom = c.Tinh_DS().ToDictionary(t => t.MaTinh.Trim(), t => new SelectListGroup { Name = t.TenTinh.Trim() });
            return c.XaPhuong_DS()
                .Where(x => nhom.ContainsKey(x.MaTinh.Trim()))
                .OrderBy(x => nhom[x.MaTinh.Trim()].Name, vn).ThenBy(x => x.TenXP.Trim(), vn)
                .Select(x => new SelectListItem { Value = x.MaXP, Text = x.TenXP.Trim(), Group = nhom[x.MaTinh.Trim()] })
                .ToList();
        }
    }
}
