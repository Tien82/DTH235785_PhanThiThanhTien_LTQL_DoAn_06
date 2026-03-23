using Microsoft.EntityFrameworkCore;
using QuanLyPhongTroTheoThang.Data;
using System;
using System.Configuration;

namespace QuanLyPhongTroTheoThang.Data
{
    public class QLPhongTroTheoThangDbContext : DbContext
    {
        public DbSet<KhuVuc> KhuVuc { get; set; }
        public DbSet<LoaiPhong> LoaiPhong { get; set; }
        public DbSet<Phong> Phong { get; set; }
        public DbSet<ThietBi> ThietBi { get; set; }
        public DbSet<TaiKhoan> TaiKhoan { get; set; }
        public DbSet<QuanLyTro> QuanLyTro { get; set; }
        public DbSet<NguoiThue> NguoiThue { get; set; }
        public DbSet<HopDong> HopDong { get; set; }
        public DbSet<HopDong_DichVu> HopDong_DichVu { get; set; }
        public DbSet<DichVu> DichVu { get; set; }
        public DbSet<HoaDon> HoaDon { get; set; }
        public DbSet<ChiTietHoaDon> ChiTietHoaDon { get; set; }
        public DbSet<LichSuThanhToan> LichSuThanhToan { get; set; }
        public DbSet<SuCo> SuCo { get; set; }
        public DbSet<CauHinh> CauHinh { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string connString = ConfigurationManager.ConnectionStrings["QLPhongTroTheoThangConnection"]?.ConnectionString;

                if (string.IsNullOrEmpty(connString))
                {
                    connString = "Server=.\\SQLEXPRESS;Database=QLPhongTroTheoThang;Integrated Security=True;TrustServerCertificate=True";
                }

                optionsBuilder.UseSqlServer(connString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<HopDong_DichVu>()
                .HasKey(hdv => new { hdv.HopDongID, hdv.DichVuID });

            modelBuilder.Ignore<DanhSachChiTietHoaDon>();
            modelBuilder.Ignore<DanhSachHoaDon>();
            modelBuilder.Ignore<NguoiThue.DanhSachNguoiThue>();
        }
    }
}