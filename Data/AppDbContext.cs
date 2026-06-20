using Microsoft.EntityFrameworkCore;

namespace BaiThi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<BaiThi.Models.NhaCungCap> NhaCungCaps { get; set; }
    }
}
