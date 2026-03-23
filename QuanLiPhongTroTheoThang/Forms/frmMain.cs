using QuanLyPhongTroTheoThang.Data;
using System;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;
using BC = BCrypt.Net.BCrypt;

namespace QuanLiPhongTroTheoThang.Forms
{
    public partial class frmMain : Form
    {
        QLPhongTroTheoThangDbContext context;
        frmDangNhap dangNhap = null;
        string hoVaTenNhanVien = "";

        public frmMain()
        {
            InitializeComponent();
            context = new QLPhongTroTheoThangDbContext();
            this.IsMdiContainer = true;
            this.WindowState = FormWindowState.Maximized;
        }

        private void MoFormCon(Form f)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child.Name == f.Name)
                {
                    child.Activate();
                    return;
                }
            }
            f.MdiParent = this;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.Show();
        }

        public void ChuaDangNhap()
        {
            mnuDangNhap.Enabled = true;

            mnuDangXuat.Enabled = false;
            mnuDoiMatKhau.Enabled = false;

            mnuNguoiQuanLy.Enabled = false;
            mnuKhuVuc.Enabled = false;
            mnuLoaiPhong.Enabled = false;
            mnuPhong.Enabled = false;
            mnuDichVu.Enabled = false;
            mnuThietBi.Enabled = false;
            mnuNguoiThue.Enabled = false;
            mnuHopDong.Enabled = false;
            mnuHoaDon.Enabled = false;
            mnuSuCo.Enabled = false;

            mnuThongKeDoanhThu.Enabled = false;
            mnuThongKePhong.Enabled = false;

            lblTrangThai.Text = "Chưa đăng nhập.";
        }

        public void QuyenQuanLy()
        {
            mnuDangNhap.Enabled = false;

            mnuDangXuat.Enabled = true;
            mnuDoiMatKhau.Enabled = true;

            mnuNguoiQuanLy.Enabled = true;
            mnuKhuVuc.Enabled = true;
            mnuLoaiPhong.Enabled = true;
            mnuPhong.Enabled = true;
            mnuDichVu.Enabled = true;
            mnuThietBi.Enabled = true;
            mnuNguoiThue.Enabled = true;
            mnuHopDong.Enabled = true;
            mnuHoaDon.Enabled = true;
            mnuSuCo.Enabled = true;

            mnuThongKeDoanhThu.Enabled = true;
            mnuThongKePhong.Enabled = true;

            lblTrangThai.Text = "Quản lý: " + hoVaTenNhanVien;
        }

        public void QuyenNhanVien()
        {
            mnuDangNhap.Enabled = false;

            mnuDangXuat.Enabled = true;
            mnuDoiMatKhau.Enabled = true;

            // Nhân viên bị giới hạn một số tính năng danh mục gốc và nhân sự
            mnuNguoiQuanLy.Enabled = false;
            mnuKhuVuc.Enabled = false;
            mnuLoaiPhong.Enabled = false;

            // Nhân viên được phép thao tác nghiệp vụ
            mnuPhong.Enabled = true;
            mnuDichVu.Enabled = true;
            mnuThietBi.Enabled = true;
            mnuNguoiThue.Enabled = true;
            mnuHopDong.Enabled = true;
            mnuHoaDon.Enabled = true;
            mnuSuCo.Enabled = true;

            mnuThongKeDoanhThu.Enabled = true;
            mnuThongKePhong.Enabled = true;

            lblTrangThai.Text = "Nhân viên: " + hoVaTenNhanVien;
        }

        private void DangNhap()
        {
        LamLai:
            if (dangNhap == null || dangNhap.IsDisposed)
                dangNhap = new frmDangNhap();

            if (dangNhap.ShowDialog() == DialogResult.OK)
            {
                string tenDangNhap = dangNhap.txtTenDangNhap.Text.Trim();
                string matKhau = dangNhap.txtMatKhau.Text.Trim();

                if (tenDangNhap == "")
                {
                    MessageBox.Show("Tên đăng nhập không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtTenDangNhap.Focus();
                    goto LamLai;
                }
                else if (matKhau == "")
                {
                    MessageBox.Show("Mật khẩu không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtMatKhau.Focus();
                    goto LamLai;
                }
                else
                {
                    var taiKhoan = context.TaiKhoan.SingleOrDefault(t => t.TenDangNhap == tenDangNhap);

                    if (taiKhoan == null)
                    {
                        MessageBox.Show("Tên đăng nhập không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        dangNhap.txtTenDangNhap.Focus();
                        goto LamLai;
                    }
                    else
                    {
                        if (matKhau == taiKhoan.MatKhau)
                        {
                            if (taiKhoan.TrangThaiHoatDong == false)
                            {
                                MessageBox.Show("Tài khoản này đã bị khóa!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                goto LamLai;
                            }

                            var thongTinNhanSu = context.QuanLyTro.FirstOrDefault(q => q.TaiKhoanID == taiKhoan.ID);
                            hoVaTenNhanVien = thongTinNhanSu != null ? thongTinNhanSu.HoVaTen : "Không xác định";

                            if (taiKhoan.VaiTro == "Admin")
                            {
                                QuyenQuanLy();
                            }
                            else
                            {
                                QuyenNhanVien();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Mật khẩu không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            dangNhap.txtMatKhau.Focus();
                            goto LamLai;
                        }
                    }
                }
            }
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            this.Text = "HỆ THỐNG QUẢN LÝ PHÒNG TRỌ THEO THÁNG";
            ChuaDangNhap();
            DangNhap();
        }

        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            DangNhap();
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            foreach (Form child in MdiChildren)
            {
                child.Close();
            }
            ChuaDangNhap();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblLienKet_Click(object sender, EventArgs e)
        {
            ProcessStartInfo info = new ProcessStartInfo();
            info.FileName = "explorer.exe";
            info.Arguments = "https://fit.agu.edu.vn";
            Process.Start(info);
        }

        private void mnuNguoiQuanLy_Click(object sender, EventArgs e) { MoFormCon(new frmQuanLyTro()); }
        private void mnuKhuVuc_Click(object sender, EventArgs e) { MoFormCon(new frmKhuVuc()); }
        private void mnuLoaiPhong_Click(object sender, EventArgs e) { MoFormCon(new frmQuanLyLoaiPhong()); }
        private void mnuPhong_Click(object sender, EventArgs e) { MoFormCon(new frmQuanLyPhong()); }
        private void mnuDichVu_Click(object sender, EventArgs e) { MoFormCon(new frmDichVu()); }
        private void mnuThietBi_Click(object sender, EventArgs e) { MoFormCon(new frmThietBi()); }
        private void mnuNguoiThue_Click(object sender, EventArgs e) { MoFormCon(new frmNguoiThue()); }
        private void mnuHopDong_Click(object sender, EventArgs e) { MoFormCon(new frmHopDong()); }
        private void mnuHoaDon_Click(object sender, EventArgs e) { MoFormCon(new frmHoaDon()); }
        private void mnuSuCo_Click(object sender, EventArgs e) { MoFormCon(new frmSuCo()); }
        //private void mnuThongKeDoanhThu_Click(object sender, EventArgs e) { MoFormCon(new frmThongKeDoanhThu()); }
        //private void mnuThongKePhong_Click(object sender, EventArgs e) { MoFormCon(new frmThongKePhong()); }
    }
}