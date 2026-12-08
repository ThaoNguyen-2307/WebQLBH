using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WebQLBH.Models
{
    public class KhachHang
    {
        [Key]
        [Display(Name = "Mã KH")]
        public short MaKH { get; set; }
        [Display(Name = "Họ KH")]
        [StringLength(30)]
        public string HoKH { get; set; } = null!;
        [Display(Name = "Tên KH")]
        [StringLength(20)]
        public string TenKH { get; set; } = null!;
        [Display(Name = "Điện thoại")]
        [StringLength(11)]
        public string? DienThoai { get; set; }
        [Display(Name = "Email")]
        [StringLength(40)]
        [EmailAddress]
        public string? Email { get; set; }
        [Display(Name = "Địa chỉ")]
        [StringLength(50)]
        public string DiaChi { get; set; } = null!;
        [Display(Name = "Xã/Phường")]
        [StringLength(5)]
        public string MaXP { get; set; } = null!;
        [ForeignKey("MaXP")]
        [ValidateNever]
        public virtual XaPhuong? XaPhuong { get; set; }
        [Display(Name = "Tên đăng nhập")]
        [StringLength(50)]
        public string TenDN { get; set; } = null!;
        [Display(Name = "Mật khẩu")]
        // Cot MatKhau trong CSDL la varbinary(MAX) (ma bam SHA2_256) -> khong doc len web,
        // thuoc tinh nay chi dung de nhan mat khau nhap tren form va truyen vao thu tuc.
        [NotMapped]
        [DataType(DataType.Password)]
        public string? MatKhau { get; set; }

        // Ho ten day du, dung de hien thi trong danh sach chon (khong luu CSDL)
        [NotMapped]
        [Display(Name = "Họ tên")]
        public string HoTen => HoKH + " " + TenKH;
    }
}
