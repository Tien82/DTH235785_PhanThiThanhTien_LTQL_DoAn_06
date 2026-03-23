using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyPhongTroTheoThang.Data
{
    public class TaiKhoan
    {
        public int ID { get; set; }
        public string TenDangNhap { get; set; } 
        public string MatKhau { get; set; }
        public string VaiTro { get; set; }
        public bool TrangThaiHoatDong { get; set; }

        public virtual QuanLyTro QuanLyTro { get; set; }
        public virtual NguoiThue NguoiThue { get; set; }
        public virtual ICollection<CauHinh> CauHinhs { get; set; } = new List<CauHinh>();

        [NotMapped]
        public class DanhSachTaiKhoan
        {
            public int ID { get; set; }
            public string TenDangNhap { get; set; }
            public string VaiTro { get; set; }
            public string TrangThaiText => TrangThaiHoatDong ? "Đang hoạt động" : "Bị khóa";
            public bool TrangThaiHoatDong { get; set; }
            public string TenNguoiSoHuu { get; set; }
        }
    }
}