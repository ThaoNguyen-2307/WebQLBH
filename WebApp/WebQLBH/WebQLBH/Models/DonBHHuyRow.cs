namespace WebQLBH.Models
{
    // Một dòng của bảng DonBH_Huy (đơn do khách hủy)
    public class DonBHHuyRow
    {
        public string MaDBH { get; set; } = null!;
        public DateTime NgayHuy { get; set; }
    }
}
