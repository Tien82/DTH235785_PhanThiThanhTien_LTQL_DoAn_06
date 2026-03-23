using QuanLyPhongTroTheoThang.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyPhongTroTheoThang.Data
{
    public class HopDong_DichVu
    {
        public int HopDongID { get; set; }
        public int DichVuID { get; set; }

        public virtual HopDong HopDong { get; set; } = null!;
        public virtual DichVu DichVu { get; set; } = null!;
    }
}
