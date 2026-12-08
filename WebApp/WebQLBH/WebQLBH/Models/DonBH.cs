using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WebQLBH.Models
{
    public class DonBH
    {
        [Key]
        [Display(Name = "Mã đơn BH")]
        [StringLength(9)]
        public string MaDBH { get; set; } = null!;
        [Display(Name = "Ngày đặt")]
        [DataType(DataType.DateTime)]
        public DateTime NgayDat { get; set; }
        [Display(Name = "Ngày giao")]
        [DataType(DataType.DateTime)]
        public DateTime? NgayGiao { get; set; }
        [Display(Name = "Trạng thái đơn hàng")]
        [StringLength(20)]
        public string TrangThai { get; set; } = "Đang xử lý";
        [Display(Name = "Địa chỉ giao hàng")]
        [StringLength(50)]
        public string DCGH { get; set; } = null!;
        [Display(Name = "Xã/Phường")]
        [StringLength(5)]
        public string MaXP { get; set; } = null!;
        [ForeignKey("MaXP")]
        [ValidateNever]
        public virtual XaPhuong? XaPhuong { get; set; }
        [Display(Name = "Nhân viên lập")]
        public byte MaNV { get; set; }
        [ForeignKey("MaNV")]
        [ValidateNever]
        public virtual NhanVien? NhanVien { get; set; }
        [Display(Name = "Khách hàng")]
        public short MaKH { get; set; }
        [ForeignKey("MaKH")]
        [ValidateNever]
        public virtual KhachHang? KhachHang { get; set; }
    }
}
