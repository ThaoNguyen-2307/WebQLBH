using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    [Table("NhomSP")]
    public class NhomSP
    {
        [Key]
        public byte MaNSP { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên nhóm sản phẩm!")]
        [StringLength(45)]
        public string? TenNSP { get; set; }
    }
}