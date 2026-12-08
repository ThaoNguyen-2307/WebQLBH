using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WebQLBH.Models
{
    public class NhaCC
    {
        [Key]
        [Display(Name = "Mã NCC")]
        public short MaNCC { get; set; }
        [Display(Name = "Tên nhà cung cấp")]
        [StringLength(50)]
        public string TenNCC { get; set; } = null!;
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
    }
}
