
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyPhongTroTheoThang.Data
{
    public class LoaiPhong
    {
        public int ID { get; set; }
        public string TenLoaiPhong { get; set; }
        public decimal DonGia { get; set; }
        public double DienTich { get; set; }
        public int SoNguoiToiDa { get; set; }
        public virtual ICollection<Phong> Phongs { get; set; } = new List<Phong>();
    }
}
