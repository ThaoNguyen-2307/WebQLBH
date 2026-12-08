using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace WebQLBH.Models
{
    [PrimaryKey(nameof(MaDMH), nameof(MaSP))]  // khoa chinh gom 2 cot
    public class CTMH
    {
        [Display(Name = "Đơn mua hàng")]
        [StringLength(7)]
        public string MaDMH { get; set; } = null!;
        [ForeignKey("MaDMH")]
        [ValidateNever]
        public virtual DonMH? DonMH { get; set; }
        [Display(Name = "Sản phẩm")]
        [StringLength(9)]
        public string MaSP { get; set; } = null!;
        [ForeignKey("MaSP")]
        [ValidateNever]
        public virtual SP? SP { get; set; }
        [Display(Name = "Số lượng mua")]
        [Range(1, short.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public short SLM { get; set; }
        [Display(Name = "Đơn giá mua")]
        [Column(TypeName = "money")]
        [Range(0, double.MaxValue, ErrorMessage = "Đơn giá không được âm")]
        public decimal DGM { get; set; }

        // Thanh tien = SLM * DGM, chi dung de hien thi (khong luu CSDL)
        [NotMapped]
        [Display(Name = "Thành tiền")]
        public decimal ThanhTien => SLM * DGM;
    }
}
