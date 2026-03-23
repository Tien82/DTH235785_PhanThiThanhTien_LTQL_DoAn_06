using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyPhongTroTheoThang.Data
{
    public class LichSuThanhToan
    {
        public int ID { get; set; }
        public int HoaDonID { get; set; }
        public DateTime NgayGiaoDich { get; set; }
        public decimal SoTien { get; set; }
        public string HinhThuc { get; set; }
        public string GhiChu { get; set; }

        public virtual HoaDon HoaDon { get; set; } = null!;
    }
}