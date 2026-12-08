using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace WebQLBH.Models
{
    [PrimaryKey(nameof(MaDBH), nameof(MaSP))]  // khoa chinh gom 2 cot
    public class CTBH
    {
        [Display(Name = "Đơn bán hàng")]
        [StringLength(9)]
        public string MaDBH { get; set; } = null!;
        [ForeignKey("MaDBH")]
        [ValidateNever]
        public virtual DonBH? DonBH { get; set; }
        [Display(Name = "Sản phẩm")]
        [StringLength(9)]
        public string MaSP { get; set; } = null!;
        [ForeignKey("MaSP")]
        [ValidateNever]
        public virtual SP? SP { get; set; }
        [Display(Name = "Số lượng bán")]
        [Range(1, byte.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public byte SLB { get; set; }
        [Display(Name = "Đơn giá bán")]
        [Column(TypeName = "money")]
        [Range(0, double.MaxValue, ErrorMessage = "Đơn giá không được âm")]
        public decimal DGB { get; set; }

        // Thanh tien = SLB * DGB, chi dung de hien thi (khong luu CSDL)
        [NotMapped]
        [Display(Name = "Thành tiền")]
        public decimal ThanhTien => SLB * DGB;
    }
}
