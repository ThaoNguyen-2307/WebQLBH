using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WebQLBH.Models
{
    public class DonMH
    {
        [Key]
        [Display(Name = "Mã đơn MH")]
        [StringLength(7)]
        public string MaDMH { get; set; } = null!;
        [Display(Name = "Ngày đặt")]
        [DataType(DataType.DateTime)]
        public DateTime NgayDat { get; set; }
        [Display(Name = "Ngày giao")]
        [DataType(DataType.DateTime)]
        public DateTime? NgayGiao { get; set; }
        [Display(Name = "Nhân viên lập")]
        public byte MaNV { get; set; }
        [ForeignKey("MaNV")]
        [ValidateNever]
        public virtual NhanVien? NhanVien { get; set; }
        [Display(Name = "Nhà cung cấp")]
        public short MaNCC { get; set; }
        [ForeignKey("MaNCC")]
        [ValidateNever]
        public virtual NhaCC? NhaCC { get; set; }
    }
}
