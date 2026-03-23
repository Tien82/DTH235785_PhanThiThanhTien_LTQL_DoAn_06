using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyPhongTroTheoThang.Data
{
    public class CauHinh
    {
        public int ID { get; set; }
        public int TaiKhoanID { get; set; }
        public string MauChuDao { get; set; }
        public string MauNen { get; set; }
        public string MauChu { get; set; }
        public int CoChu { get; set; }
        public string NgonNgu { get; set; }

        public virtual TaiKhoan TaiKhoan { get; set; } = null!;
    }
}
