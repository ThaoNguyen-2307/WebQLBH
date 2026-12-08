namespace WebQLBH.Models
{
    public class HomeViewModel
    {
        public List<LoaiSP> DanhMuc { get; set; } = new();
        public List<SP> TatCa { get; set; } = new();     // toàn bộ SP (trang chủ)
        public List<SP> SanPham { get; set; } = new();   // SP của trang hiện tại (cửa hàng)
        public string? TuKhoa { get; set; }
        public short? MaLSP { get; set; }
        public byte? MaNSP { get; set; }
        public string? Gia { get; set; }
        public string? SapXep { get; set; }
        public int Trang { get; set; } = 1;
        public int TongTrang { get; set; } = 1;
        public int Tong { get; set; }
    }
}
