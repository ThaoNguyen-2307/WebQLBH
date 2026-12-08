using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // Thêm dòng này

namespace WebQLBH.Models
{
    [Table("DonViTinh")] // Chỉ định rõ tên bảng trong SQL là DonViTinh
    public class DonViTinh
    {
        [Key]
        public byte MaDVT { get; set; }

        public string? TenDVT { get; set; }
    }
}