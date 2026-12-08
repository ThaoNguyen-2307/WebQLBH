using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WebQLBH.Models
{
    public class Tinh
    {
        [Key]
        [Display(Name = "Mã tỉnh")]
        [StringLength(2)]
        public string MaTinh { get; set; } = null!;
        [Display(Name = "Tên tỉnh")]
        [StringLength(15)]
        public string TenTinh { get; set; } = null!;
    }
}
