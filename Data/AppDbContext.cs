using Microsoft.EntityFrameworkCore;
using BaiThi.Models;

namespace BaiThi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<NhaCungCap> NhaCungCaps { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SanPham>()
                .HasOne(s => s.NhaCungCap)
                .WithMany(n => n.SanPhams)
                .HasForeignKey(s => s.MaNCC)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
