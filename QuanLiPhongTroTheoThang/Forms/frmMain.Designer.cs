namespace QuanLiPhongTroTheoThang.Forms
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuDangNhap = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mnuThoat = new ToolStripMenuItem();
            mnuQuanLy = new ToolStripMenuItem();
            mnuKhuVuc = new ToolStripMenuItem();
            mnuLoaiPhong = new ToolStripMenuItem();
            mnuPhong = new ToolStripMenuItem();
            mnuDichVu = new ToolStripMenuItem();
            mnuLichSuThanhToan = new ToolStripMenuItem();
            mnuThietBi = new ToolStripMenuItem();
            mnuSuCo = new ToolStripMenuItem();
            mnuHopDong = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            mnuNguoiThue = new ToolStripMenuItem();
            mnuNguoiQuanLy = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            mnuHoaDon = new ToolStripMenuItem();
            mnuBaoCaoThongKe = new ToolStripMenuItem();
            mnuThongKeDoanhThu = new ToolStripMenuItem();
            mnuThongKePhong = new ToolStripMenuItem();
            mnuTroGiup = new ToolStripMenuItem();
            mnuHuongDanSuDung = new ToolStripMenuItem();
            mnuThongTinPhanMem = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            lblLienKet = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanLy, mnuBaoCaoThongKe, mnuTroGiup });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuHeThong
            // 
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDangNhap, mnuDangXuat, mnuDoiMatKhau, toolStripSeparator1, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(85, 24);
            mnuHeThong.Text = "Hệ thống";
            // 
            // mnuDangNhap
            // 
            mnuDangNhap.Name = "mnuDangNhap";
            mnuDangNhap.Size = new Size(224, 26);
            mnuDangNhap.Text = "Đăng nhập";
            mnuDangNhap.Click += mnuDangNhap_Click;
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(224, 26);
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            // 
            // mnuDoiMatKhau
            // 
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Size = new Size(224, 26);
            mnuDoiMatKhau.Text = "Đổi mật khẩu";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(221, 6);
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(224, 26);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // mnuQuanLy
            // 
            mnuQuanLy.DropDownItems.AddRange(new ToolStripItem[] { mnuKhuVuc, mnuLoaiPhong, mnuPhong, mnuDichVu, mnuLichSuThanhToan, mnuThietBi, mnuSuCo, mnuHopDong, toolStripSeparator2, mnuNguoiThue, mnuNguoiQuanLy, toolStripSeparator3, mnuHoaDon });
            mnuQuanLy.Name = "mnuQuanLy";
            mnuQuanLy.Size = new Size(73, 24);
            mnuQuanLy.Text = "Quản lý";
            // 
            // mnuKhuVuc
            // 
            mnuKhuVuc.Name = "mnuKhuVuc";
            mnuKhuVuc.Size = new Size(224, 26);
            mnuKhuVuc.Text = "Khu vực";
            mnuKhuVuc.Click += mnuKhuVuc_Click;
            // 
            // mnuLoaiPhong
            // 
            mnuLoaiPhong.Name = "mnuLoaiPhong";
            mnuLoaiPhong.Size = new Size(224, 26);
            mnuLoaiPhong.Text = "Loại phòng";
            mnuLoaiPhong.Click += mnuLoaiPhong_Click;
            // 
            // mnuPhong
            // 
            mnuPhong.Name = "mnuPhong";
            mnuPhong.Size = new Size(224, 26);
            mnuPhong.Text = "Phòng";
            mnuPhong.Click += mnuPhong_Click;
            // 
            // mnuDichVu
            // 
            mnuDichVu.Name = "mnuDichVu";
            mnuDichVu.Size = new Size(224, 26);
            mnuDichVu.Text = "Dịch vụ";
            mnuDichVu.Click += mnuDichVu_Click;
            // 
            // mnuLichSuThanhToan
            // 
            mnuLichSuThanhToan.Name = "mnuLichSuThanhToan";
            mnuLichSuThanhToan.Size = new Size(224, 26);
            mnuLichSuThanhToan.Text = "Lịch sử thanh toán";
            // 
            // mnuThietBi
            // 
            mnuThietBi.Name = "mnuThietBi";
            mnuThietBi.Size = new Size(212, 26);
            mnuThietBi.Text = "Thiết bị";
            mnuThietBi.Click += mnuThietBi_Click;
            // 
            // mnuSuCo
            // 
            mnuSuCo.Name = "mnuSuCo";
            mnuSuCo.Size = new Size(212, 26);
            mnuSuCo.Text = "Sự cố";
            mnuSuCo.Click += mnuSuCo_Click;
            // 
            // mnuHopDong
            // 
            mnuHopDong.Name = "mnuHopDong";
            mnuHopDong.Size = new Size(212, 26);
            mnuHopDong.Text = "Hợp đồng";
            mnuHopDong.Click += mnuHopDong_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(221, 6);
            // 
            // mnuNguoiThue
            // 
            mnuNguoiThue.Name = "mnuNguoiThue";
            mnuNguoiThue.Size = new Size(212, 26);
            mnuNguoiThue.Text = "Người thuê";
            mnuNguoiThue.Click += mnuNguoiThue_Click;
            // 
            // mnuNguoiQuanLy
            // 
            mnuNguoiQuanLy.Name = "mnuNguoiQuanLy";
            mnuNguoiQuanLy.Size = new Size(212, 26);
            mnuNguoiQuanLy.Text = "Người quản lý";
            mnuNguoiQuanLy.Click += mnuNguoiQuanLy_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(221, 6);
            // 
            // mnuHoaDon
            // 
            mnuHoaDon.Name = "mnuHoaDon";
            mnuHoaDon.Size = new Size(212, 26);
            mnuHoaDon.Text = "Hóa đơn ";
            mnuHoaDon.Click += mnuHoaDon_Click;
            // 
            // mnuBaoCaoThongKe
            // 
            mnuBaoCaoThongKe.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKeDoanhThu, mnuThongKePhong });
            mnuBaoCaoThongKe.Name = "mnuBaoCaoThongKe";
            mnuBaoCaoThongKe.Size = new Size(152, 24);
            mnuBaoCaoThongKe.Text = "Báo cáo - Thống kê";
            // 
            // mnuThongKeDoanhThu
            // 
            mnuThongKeDoanhThu.Name = "mnuThongKeDoanhThu";
            mnuThongKeDoanhThu.Size = new Size(224, 26);
            mnuThongKeDoanhThu.Text = "Thống kê doanh thu";
            // 
            // mnuThongKePhong
            // 
            mnuThongKePhong.Name = "mnuThongKePhong";
            mnuThongKePhong.Size = new Size(224, 26);
            mnuThongKePhong.Text = "Thống kê phòng";
            // 
            // mnuTroGiup
            // 
            mnuTroGiup.DropDownItems.AddRange(new ToolStripItem[] { mnuHuongDanSuDung, mnuThongTinPhanMem });
            mnuTroGiup.Name = "mnuTroGiup";
            mnuTroGiup.Size = new Size(78, 24);
            mnuTroGiup.Text = "Trợ giúp";
            // 
            // mnuHuongDanSuDung
            // 
            mnuHuongDanSuDung.Name = "mnuHuongDanSuDung";
            mnuHuongDanSuDung.Size = new Size(230, 26);
            mnuHuongDanSuDung.Text = "Hướng dẫn sử dụng";
            // 
            // mnuThongTinPhanMem
            // 
            mnuThongTinPhanMem.Name = "mnuThongTinPhanMem";
            mnuThongTinPhanMem.Size = new Size(230, 26);
            mnuThongTinPhanMem.Text = "Thông tin phần mềm";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblTrangThai, toolStripStatusLabel1, lblLienKet });
            statusStrip1.Location = new Point(0, 424);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 26);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(118, 20);
            lblTrangThai.Text = "Chưa đăng nhập";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(591, 20);
            toolStripStatusLabel1.Spring = true;
            // 
            // lblLienKet
            // 
            lblLienKet.IsLink = true;
            lblLienKet.Name = "lblLienKet";
            lblLienKet.Size = new Size(76, 20);
            lblLienKet.Text = "@2026Tro";
            lblLienKet.Click += lblLienKet_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản  lý phòng trọ theo tháng";
            WindowState = FormWindowState.Maximized;
            Click += frmMain_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuQuanLy;
        private ToolStripMenuItem mnuBaoCaoThongKe;
        private ToolStripMenuItem mnuTroGiup;
        private StatusStrip statusStrip1;
        private ToolStripMenuItem mnuDangNhap;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuDoiMatKhau;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuKhuVuc;
        private ToolStripMenuItem mnuLoaiPhong;
        private ToolStripMenuItem mnuPhong;
        private ToolStripMenuItem mnuDichVu;
        private ToolStripMenuItem mnuLichSuThanhToan;
        private ToolStripMenuItem mnuThietBi;
        private ToolStripMenuItem mnuSuCo;
        private ToolStripMenuItem mnuHopDong;
        private ToolStripMenuItem mnuNguoiThue;
        private ToolStripMenuItem mnuNguoiQuanLy;
        private ToolStripMenuItem mnuHoaDon;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripMenuItem mnuHuongDanSuDung;
        private ToolStripMenuItem mnuThongTinPhanMem;
        private ToolStripStatusLabel lblTrangThai;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel lblLienKet;
        private ToolStripMenuItem mnuThongKeDoanhThu;
        private ToolStripMenuItem mnuThongKePhong;
    }
}