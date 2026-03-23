using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyPhongTroTheoThang.Data
{
    public class ThietBi
    {
        public int ID { get; set; }
        public string TenThietBi { get; set; }
        public string LoaiThietBi { get; set; }
        public string TinhTrang { get; set; }
        public decimal GiaTri { get; set; }
        public int PhongID { get; set; }
        public virtual Phong Phong { get; set; } = null!;
    }
}