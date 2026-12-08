using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebQLBH.Models;

namespace WebQLBH.Models
{
    public class SP
    {
        [Key]
        public string MaSP { get; set; } = string.Empty;

        [Column("TenSP")]
        public string TenSanPham { get; set; } = string.Empty;

        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = true)]
        public decimal DonGia { get; set; }

        public string? AnhSP { get; set; }
        public string? MoTaTT { get; set; }
        public string? ThongTinCT { get; set; }
        public short MaLSP { get; set; }
        public byte MaDVT { get; set; }

        // Thuộc tính điều hướng (nếu có)
        [ForeignKey("MaLSP")]
        public LoaiSP? LoaiSP { get; set; }

        [ForeignKey("MaDVT")]
        public DonViTinh? DonViTinh { get; set; }
    }
}