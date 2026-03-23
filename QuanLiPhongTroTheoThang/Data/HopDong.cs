using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyPhongTroTheoThang.Data
{
    public class HopDong
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public int PhongID { get; set; }

        [Required]
        public int NguoiThueID { get; set; }

        [Required]
        public DateTime NgayBatDau { get; set; }

        [Required]
        public DateTime NgayKetThuc { get; set; }

        public int TienCoc { get; set; }

        public bool DaKetThuc { get; set; }

        [StringLength(500)]
        public string? GhiChu { get; set; }

        [ForeignKey("PhongID")]
        public virtual Phong Phong { get; set; } = null!;

        [ForeignKey("NguoiThueID")]
        public virtual NguoiThue NguoiThue { get; set; } = null!;

        public virtual ICollection<HopDong_DichVu> HopDong_DichVus { get; set; } = new List<HopDong_DichVu>();
    }
}