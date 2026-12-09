using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WebQLBH.Models
{
    public class DonBH
    {
        [Key]
        [Display(Name = "Mã đơn BH")]
        [StringLength(9)]
        public string MaDBH { get; set; } = null!;
        [Display(Name = "Ngày đặt")]
        [DataType(DataType.DateTime)]
        public DateTime NgayDat { get; set; }
        [Display(Name = "Ngày giao")]
        [DataType(DataType.DateTime)]
        public DateTime? NgayGiao { get; set; }
        // Không phải cột trong CSDL, suy ra từ NgayGiao (ngày giao dự kiến / đã giao):
        //   0 = chưa có ngày giao        -> Đang xử lý
        //   1 = ngày giao còn ở tương lai -> Đang vận chuyển (đã xử lý)
        //   2 = ngày giao đã tới          -> Đã giao
        [NotMapped]
        public int GiaiDoan => !NgayGiao.HasValue ? 0 : (NgayGiao.Value > DateTime.Now ? 1 : 2);
        [Display(Name = "Trạng thái đơn hàng")]
        [NotMapped]
        public string TrangThai => GiaiDoan switch { 0 => "Đang xử lý", 1 => "Đang vận chuyển", _ => "Đã giao" };
        [Display(Name = "Địa chỉ giao hàng")]
        [StringLength(50)]
        public string DCGH { get; set; } = null!;
        [Display(Name = "Xã/Phường")]
        [StringLength(5)]
        public string MaXP { get; set; } = null!;
        [ForeignKey("MaXP")]
        [ValidateNever]
        public virtual XaPhuong? XaPhuong { get; set; }
        [Display(Name = "Nhân viên lập")]
        public byte MaNV { get; set; }
        [ForeignKey("MaNV")]
        [ValidateNever]
        public virtual NhanVien? NhanVien { get; set; }
        [Display(Name = "Khách hàng")]
        public short MaKH { get; set; }
        [ForeignKey("MaKH")]
        [ValidateNever]
        public virtual KhachHang? KhachHang { get; set; }
    }
}
