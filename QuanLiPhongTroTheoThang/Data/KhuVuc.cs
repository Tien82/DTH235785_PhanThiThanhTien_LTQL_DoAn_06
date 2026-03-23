using System;
using System.Collections.Generic;
using System.Text;

using System.Collections.Generic;
namespace QuanLyPhongTroTheoThang.Data
{
    public class KhuVuc
    {
        public int ID { get; set; }
        public string TenKhuVuc { get; set; }
        public string MoTa { get; set; }
        public virtual ICollection<Phong> Phongs { get; set; } = new List<Phong>();
    }
}