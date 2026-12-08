using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WebQLBH.Models
{
    public class XaPhuong
    {
        [Key]
        [Display(Name = "Mã xã/phường")]
        [StringLength(5)]
        public string MaXP { get; set; } = null!;
        [Display(Name = "Tên xã/phường")]
        [StringLength(30)]
        public string TenXP { get; set; } = null!;
        [Display(Name = "Tỉnh")]
        [StringLength(2)]
        public string MaTinh { get; set; } = null!;
        [ForeignKey("MaTinh")]
        [ValidateNever]
        public virtual Tinh? Tinh { get; set; }
    }
}
