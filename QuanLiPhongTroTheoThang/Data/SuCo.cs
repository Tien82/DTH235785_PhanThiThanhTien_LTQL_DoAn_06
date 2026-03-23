using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyPhongTroTheoThang.Data
{
    public class SuCo
    {
        public int ID { get; set; }
        public int PhongID { get; set; }
        public int NguoiThueID { get; set; }
        public string TieuDe { get; set; }
        public string MoTa { get; set; }
        public DateTime NgayBao { get; set; }
        public string TrangThai { get; set; }
        public decimal ChiPhiSuaChua { get; set; }

        public virtual Phong Phong { get; set; } = null!;
        public virtual NguoiThue NguoiThue { get; set; } = null!;
    }
}
