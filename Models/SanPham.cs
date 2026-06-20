namespace BaiThi.Models
{
    public class SanPham
    {
        public int Id { get; set; }
        public string MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public int MaNCC { get; set; }
        public NhaCungCap NhaCungCap { get; set; }
    }
}