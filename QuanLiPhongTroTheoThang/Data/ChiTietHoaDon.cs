using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyPhongTroTheoThang.Data
{
    public class ChiTietHoaDon
    {
        public int ID { get; set; }
        public int HoaDonID { get; set; }
        public int DichVuID { get; set; }
        public int SoLuongCu { get; set; }
        public int SoLuongMoi { get; set; }
        public int SoLuongSuDung { get; set; }
        public decimal DonGiaLucThue { get; set; }
        public decimal ThanhTien { get; set; }

        public virtual HoaDon HoaDon { get; set; } = null!;
        public virtual DichVu DichVu { get; set; } = null!;
    }

    [NotMapped]
    public class DanhSachChiTietHoaDon
    {
        public int ID { get; set; }
        public int HoaDonID { get; set; }
        public int DichVuID { get; set; }
        public string TenDichVu { get; set; }
        public int SoLuongCu { get; set; }
        public int SoLuongMoi { get; set; }
        public int SoLuongSuDung { get; set; }
        public decimal DonGiaLucThue { get; set; }
        public decimal ThanhTien { get; set; }
    }
}