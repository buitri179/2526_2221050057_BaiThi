namespace BaiThi.Models
{
    public class NhaCungCap
    {
        public int Id { get; set; }
        public string MaNCC { get; set; }
        public string TenNCC { get; set; }
        public ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
    }
}