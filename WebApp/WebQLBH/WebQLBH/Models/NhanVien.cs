using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WebQLBH.Models
{
    public class NhanVien
    {
        [Key]
        [Display(Name = "Mã NV")]
        public byte MaNV { get; set; }
        [Display(Name = "Họ NV")]
        [StringLength(30)]
        public string HoNV { get; set; } = null!;
        [Display(Name = "Tên NV")]
        [StringLength(20)]
        public string TenNV { get; set; } = null!;
        [Display(Name = "Điện thoại")]
        [StringLength(11)]
        public string DienThoai { get; set; } = null!;
        [Display(Name = "Email")]
        [StringLength(40)]
        [EmailAddress]
        public string Email { get; set; } = null!;
        [Display(Name = "Tên đăng nhập")]
        [StringLength(50)]
        public string TenDN { get; set; } = null!;
        [Display(Name = "Mật khẩu")]
        // Cot MatKhau trong CSDL la varbinary(MAX) (ma bam SHA2_256) -> khong doc len web,
        // thuoc tinh nay chi dung de nhan mat khau nhap tren form va truyen vao thu tuc.
        [NotMapped]
        [DataType(DataType.Password)]
        public string? MatKhau { get; set; }
        [Display(Name = "Ảnh NV")]
        [StringLength(250)]
        public string? AnhNV { get; set; }
        [Display(Name = "Phòng ban")]
        public byte MaPB { get; set; }
        [ForeignKey("MaPB")]
        [ValidateNever]
        public virtual PhongBan? PhongBan { get; set; }

        // Ho ten day du, dung de hien thi trong danh sach chon (khong luu CSDL)
        [NotMapped]
        [Display(Name = "Họ tên")]
        public string HoTen => HoNV + " " + TenNV;
    }
}
