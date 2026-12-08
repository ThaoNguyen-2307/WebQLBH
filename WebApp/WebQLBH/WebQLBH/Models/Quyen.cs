using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WebQLBH.Models
{
    public class Quyen
    {
        [Key]
        [Display(Name = "Mã quyền")]
        public byte MaQuyen { get; set; }
        [Display(Name = "Tên quyền")]
        [StringLength(50)]
        public string TenQuyen { get; set; } = null!;
        [Display(Name = "Mô tả")]
        public string? MoTa { get; set; }
    }
}
