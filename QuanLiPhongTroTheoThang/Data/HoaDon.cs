using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyPhongTroTheoThang.Data
{
    public class HoaDon
    {
        public int ID { get; set; }
        public int PhongID { get; set; }

        [NotMapped]
        public string ThangNam
        {
            get
            {
                return NgayLap.ToString("MM/yyyy");
            }
        }

        public int SoDienCu { get; set; }
        public int SoDienMoi { get; set; }
        public int SoNuocCu { get; set; }
        public int SoNuocMoi { get; set; }

        public decimal TienPhong { get; set; }
        public decimal TongTienDichVu { get; set; }
        public decimal TongThanhTien { get; set; }

        public string TrangThaiThanhToan { get; set; }

        public DateTime NgayLap { get; set; }
        public DateTime HanDong { get; set; }
        public string? GhiChu { get; set; }

        public virtual Phong Phong { get; set; } = null!;
        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
        public virtual ICollection<LichSuThanhToan> LichSuThanhToans { get; set; } = new List<LichSuThanhToan>();
    }

    [NotMapped]
    public class DanhSachHoaDon
    {
        public int ID { get; set; }
        public string TenPhong { get; set; }
        public string ThangNam { get; set; }
        public decimal TienPhong { get; set; }
        public decimal TongTienDichVu { get; set; }
        public decimal TongThanhTien { get; set; }
        public string TrangThaiThanhToan { get; set; }
        public DateTime NgayLap { get; set; }
        public DateTime HanDong { get; set; }
        public string? GhiChu { get; set; }
    }
}