using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyPhongTroTheoThang.Data
{
    public class QuanLyTro
    {
        public int ID { get; set; }
        public string HoVaTen { get; set; } 
        public string SoDienThoai { get; set; }
        public string? DiaChi { get; set; }
        public string ChucVu { get; set; }

        public int TaiKhoanID { get; set; }
        public virtual TaiKhoan TaiKhoan { get; set; } = null!;

        [NotMapped]
        public class DanhSachQuanLy
        {
            public int ID { get; set; }
            public string HoVaTen { get; set; }
            public string SoDienThoai { get; set; }
            public string ChucVu { get; set; }

            public string TenDangNhap { get; set; }
            public string VaiTro { get; set; }
            public string TrangThai { get; set; }
        }
    }
}