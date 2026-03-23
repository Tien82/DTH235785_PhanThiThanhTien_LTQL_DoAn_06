using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyPhongTroTheoThang.Data
{
    public class Phong
    {
        public int ID { get; set; }
        public string TenPhong { get; set; }
        public int KhuVucID { get; set; }
        public int LoaiPhongID { get; set; }
        public string TrangThai { get; set; }
        public int ChiSoDienCu { get; set; }
        public int ChiSoNuocCu { get; set; }
        public string HinhAnh { get; set; }

        public virtual KhuVuc KhuVuc { get; set; } = null!;
        public virtual LoaiPhong LoaiPhong { get; set; } = null!;
        public virtual ICollection<ThietBi> ThietBis { get; set; } = new List<ThietBi>();
        public virtual ICollection<NguoiThue> NguoiThues { get; set; } = new List<NguoiThue>();
        public virtual ICollection<HopDong> HopDongs { get; set; } = new List<HopDong>();
        public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
        public virtual ICollection<SuCo> SuCos { get; set; } = new List<SuCo>();
    }
}