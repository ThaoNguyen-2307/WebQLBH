using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace WebQLBH.Models
{
    [PrimaryKey(nameof(MaQuyen), nameof(MaNV))]  // khoa chinh gom 2 cot
    public class PhanQuyen
    {
        [Display(Name = "Quyền")]
        public byte MaQuyen { get; set; }
        [ForeignKey("MaQuyen")]
        [ValidateNever]
        public virtual Quyen? Quyen { get; set; }
        [Display(Name = "Nhân viên")]
        public byte MaNV { get; set; }
        [ForeignKey("MaNV")]
        [ValidateNever]
        public virtual NhanVien? NhanVien { get; set; }
    }
}
