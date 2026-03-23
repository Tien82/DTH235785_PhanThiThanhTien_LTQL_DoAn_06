using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyPhongTroTheoThang.Data
{
    public class NguoiThue
    {
        public int ID { get; set; }
        public string HoVaTen { get; set; }
        public string CCCD { get; set; }
        public string SoDienThoai { get; set; }
        public string QueQuan { get; set; }
        public string NgheNghiep { get; set; } // Thuộc tính nghề nghiệp mới thêm
        public int? PhongID { get; set; }
        public int? TaiKhoanID { get; set; }
        public string GioiTinh { get; set; }

        public virtual Phong Phong { get; set; }
        public virtual TaiKhoan TaiKhoan { get; set; }
        public virtual ICollection<HopDong> HopDongs { get; set; } = new List<HopDong>();
        public virtual ICollection<SuCo> SuCos { get; set; } = new List<SuCo>();

        [NotMapped]
        public class DanhSachNguoiThue
        {
            public int ID { get; set; }
            public string HoVaTen { get; set; }
            public string CCCD { get; set; }
            public string SoDienThoai { get; set; }
            public string QueQuan { get; set; }
            public string NgheNghiep { get; set; }
            public string GioiTinh { get; set; } 

            public int? PhongID { get; set; }
            public string TenPhong { get; set; }
            public int? TaiKhoanID { get; set; }
            public string TenTaiKhoan { get; set; }
        }
    }
}