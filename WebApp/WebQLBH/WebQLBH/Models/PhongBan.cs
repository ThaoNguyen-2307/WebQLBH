using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WebQLBH.Models
{
    public class PhongBan
    {
        [Key]
        [Display(Name = "Mã phòng ban")]
        public byte MaPB { get; set; }
        [Display(Name = "Tên phòng ban")]
        [StringLength(40)]
        public string TenPB { get; set; } = null!;
    }
}
