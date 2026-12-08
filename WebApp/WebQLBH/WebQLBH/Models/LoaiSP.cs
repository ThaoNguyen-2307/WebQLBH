using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    public class LoaiSP
    {
        [Key]
        [Display(Name = "Mã loại sản phẩm")]
        public short MaLSP { get; set; }

        [Required(ErrorMessage = "Tên loại sản phẩm không được để trống")]
        [StringLength(50)]
        [Display(Name = "Tên loại sản phẩm")]
        public string TenLSP { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn nhóm sản phẩm")]
        [Display(Name = "Mã nhóm sản phẩm")]
        public byte MaNSP { get; set; }

        // Khai báo thuộc tính khóa ngoại liên kết sang bảng NhomSP[cite: 2]
        [ForeignKey("MaNSP")]
        [Display(Name = "Nhóm sản phẩm")]
        public virtual NhomSP? NhomSP { get; set; }
    }
}