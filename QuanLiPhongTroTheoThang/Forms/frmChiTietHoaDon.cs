using Microsoft.EntityFrameworkCore;
using QuanLyPhongTroTheoThang.Data;
using System;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLiPhongTroTheoThang.Forms
{
    public partial class frmChiTietHoaDon : Form
    {
        public frmChiTietHoaDon()
        {
            InitializeComponent();
        }

        QLPhongTroTheoThangDbContext context = new QLPhongTroTheoThangDbContext();
        int idHoaDon;
        BindingList<DanhSachChiTietHoaDon> listChiTiet = new BindingList<DanhSachChiTietHoaDon>();

        public frmChiTietHoaDon(int maHoaDon = 0)
        {
            InitializeComponent();
            idHoaDon = maHoaDon;
        }
        private void LoadDanhSachDichVu()
        {
            var details = context.ChiTietHoaDon
                .Include(ct => ct.DichVu) 
                .Where(ct => ct.HoaDonID == idHoaDon)
                .Select(ct => new
                {
                    TenDichVu = ct.DichVu.TenDichVu,
                    SoCu = ct.SoLuongCu,
                    SoMoi = ct.SoLuongMoi,
                    SuDung = ct.SoLuongSuDung,
                    DonGia = ct.DonGiaLucThue,
                    ThanhTien = ct.ThanhTien
                }).ToList();

            dgvChiTietHoaDon.DataSource = details;

        }
        private void frmChiTietHoaDon_Load(object sender, EventArgs e)
        {
            dgvChiTietHoaDon.AutoGenerateColumns = false;

            cboPhong.DataSource = context.Phong.Where(p => p.TrangThai == "Đã thuê").ToList();
            cboPhong.ValueMember = "ID";
            cboPhong.DisplayMember = "TenPhong";

            cboDichVu.DataSource = context.DichVu.ToList();
            cboDichVu.ValueMember = "ID";
            cboDichVu.DisplayMember = "TenDichVu";

            if (idHoaDon != 0)
            {
                var hd = context.HoaDon.Find(idHoaDon);
                if (hd != null)
                {
                    cboPhong.SelectedValue = hd.PhongID;
                    cboPhong.Enabled = false;
                    dtpNgayLap.Value = hd.NgayLap;
                    dtpHanDong.Value = hd.HanDong;
                    txtGhiChu.Text = hd.GhiChu;

                    var ct = context.ChiTietHoaDon.Where(c => c.HoaDonID == idHoaDon).Select(r => new DanhSachChiTietHoaDon
                    {
                        ID = r.ID,
                        HoaDonID = r.HoaDonID,
                        DichVuID = r.DichVuID,
                        TenDichVu = r.DichVu.TenDichVu,
                        SoLuongCu = r.SoLuongCu,
                        SoLuongMoi = r.SoLuongMoi,
                        SoLuongSuDung = r.SoLuongSuDung,
                        DonGiaLucThue = r.DonGiaLucThue,
                        ThanhTien = r.ThanhTien
                    }).ToList();

                    listChiTiet = new BindingList<DanhSachChiTietHoaDon>(ct);
                }
            }
            else
            {
                dtpNgayLap.Value = DateTime.Now;
                dtpHanDong.Value = DateTime.Now.AddDays(5);
                cboPhong.SelectedIndex = -1;
            }

            dgvChiTietHoaDon.DataSource = listChiTiet;
        }

        private bool IsDienNuoc(string tenDichVu)
        {
            if (string.IsNullOrEmpty(tenDichVu)) return false;
            string name = tenDichVu.ToLower();
            return name.Contains("điện") || name.Contains("nước");
        }

        private void cboDichVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDichVu.SelectedValue != null && cboDichVu.SelectedValue is int maDichVu)
            {
                var dv = context.DichVu.Find(maDichVu);
                if (dv != null)
                {
                    numDonGia.Value = dv.DonGia;

                    if (IsDienNuoc(dv.TenDichVu))
                    {
                        numSoLuongCu.Enabled = true;
                        numSoLuongMoi.Enabled = true;
                        numSoLuongCu.Value = 0;
                        numSoLuongMoi.Value = 0;
                        numSoLuongSuDung.Value = 0;
                    }
                    else
                    {
                        numSoLuongCu.Enabled = false;
                        numSoLuongMoi.Enabled = false;
                        numSoLuongCu.Value = 0;
                        numSoLuongMoi.Value = 0;
                        numSoLuongSuDung.Value = 1;
                    }
                }
            }
        }

        private void TinhSoLuongSuDung(object sender, EventArgs e)
        {
            if (numSoLuongMoi.Enabled)
            {
                if (numSoLuongMoi.Value >= numSoLuongCu.Value)
                {
                    numSoLuongSuDung.Value = numSoLuongMoi.Value - numSoLuongCu.Value;
                }
                else
                {
                    numSoLuongSuDung.Value = 0;
                }
            }
        }

        private void btnXacNhanDichVu_Click(object sender, EventArgs e)
        {
            if (cboDichVu.SelectedValue == null) return;

            string tenDichVu = cboDichVu.Text;
            bool laDienNuoc = IsDienNuoc(tenDichVu);

            if (laDienNuoc)
            {
                if (numSoLuongMoi.Value < numSoLuongCu.Value)
                {
                    MessageBox.Show($"Chỉ số mới của [{tenDichVu}] không được nhỏ hơn chỉ số cũ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            int maDichVu = Convert.ToInt32(cboDichVu.SelectedValue);
            int soSuDung = Convert.ToInt32(numSoLuongSuDung.Value);

            var itemTonTai = listChiTiet.FirstOrDefault(x => x.DichVuID == maDichVu);

            if (itemTonTai != null)
            {
                itemTonTai.SoLuongCu = Convert.ToInt32(numSoLuongCu.Value);
                itemTonTai.SoLuongMoi = Convert.ToInt32(numSoLuongMoi.Value);
                itemTonTai.SoLuongSuDung = soSuDung;
                itemTonTai.DonGiaLucThue = numDonGia.Value;
                itemTonTai.ThanhTien = soSuDung * numDonGia.Value;
                dgvChiTietHoaDon.Refresh();
            }
            else
            {
                listChiTiet.Add(new DanhSachChiTietHoaDon
                {
                    DichVuID = maDichVu,
                    TenDichVu = tenDichVu,
                    SoLuongCu = Convert.ToInt32(numSoLuongCu.Value),
                    SoLuongMoi = Convert.ToInt32(numSoLuongMoi.Value),
                    SoLuongSuDung = soSuDung,
                    DonGiaLucThue = numDonGia.Value,
                    ThanhTien = soSuDung * numDonGia.Value
                });
            }

            if (laDienNuoc)
            {
                numSoLuongCu.Value = 0;
                numSoLuongMoi.Value = 0;
            }
            numSoLuongSuDung.Value = 1;
        }

        private void btnXoaDichVu_Click(object sender, EventArgs e)
        {
            if (dgvChiTietHoaDon.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvChiTietHoaDon.CurrentRow.Cells["ID"].Value);
                var item = listChiTiet.FirstOrDefault(x => x.ID == id);
                if (item != null)
                {
                    listChiTiet.Remove(item);
                }
            }
        }

        private void btnLuuHoaDon_Click(object sender, EventArgs e)
        {
            if (cboPhong.SelectedValue == null || listChiTiet.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn phòng và thêm ít nhất 1 dịch vụ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int maPhongChon = Convert.ToInt32(cboPhong.SelectedValue);
            bool coNguoiThue = context.HopDong.Any(hd => hd.PhongID == maPhongChon && hd.DaKetThuc == false);

            if (!coNguoiThue)
            {
                MessageBox.Show("Phòng này hiện tại chưa có hợp đồng thuê hợp lệ!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (dtpHanDong.Value.Date < dtpNgayLap.Value.Date)
            {
                MessageBox.Show("Hạn đóng tiền không được trước Ngày lập!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal tongTienDichVu = listChiTiet.Sum(x => x.ThanhTien);
            var phong = context.Phong.Find(maPhongChon);
            decimal tienPhong = 0;
            if (phong != null)
            {
                var loaiPhong = context.LoaiPhong.Find(phong.LoaiPhongID);
                if (loaiPhong != null)
                {
                    tienPhong = loaiPhong.DonGia;
                }
            }
            decimal tongThanhTien = tongTienDichVu + tienPhong;

            try
            {
                if (idHoaDon != 0)
                {
                    HoaDon hd = context.HoaDon.Find(idHoaDon);
                    if (hd != null)
                    {
                        hd.NgayLap = dtpNgayLap.Value;
                        hd.HanDong = dtpHanDong.Value;
                        hd.TienPhong = tienPhong;
                        hd.TongTienDichVu = tongTienDichVu;
                        hd.TongThanhTien = tongThanhTien;
                        hd.GhiChu = txtGhiChu.Text;

                        context.HoaDon.Update(hd);

                        var oldDetails = context.ChiTietHoaDon.Where(c => c.HoaDonID == idHoaDon).ToList();
                        context.ChiTietHoaDon.RemoveRange(oldDetails);

                        foreach (var item in listChiTiet)
                        {
                            context.ChiTietHoaDon.Add(new ChiTietHoaDon
                            {
                                HoaDonID = hd.ID,
                                DichVuID = item.DichVuID,
                                SoLuongCu = item.SoLuongCu,
                                SoLuongMoi = item.SoLuongMoi,
                                SoLuongSuDung = item.SoLuongSuDung,
                                DonGiaLucThue = item.DonGiaLucThue,
                                ThanhTien = item.ThanhTien
                            });
                        }
                        context.SaveChanges();
                        MessageBox.Show("Cập nhật hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    HoaDon hd = new HoaDon
                    {
                        PhongID = maPhongChon,
                        NgayLap = dtpNgayLap.Value,
                        HanDong = dtpHanDong.Value,
                        TienPhong = tienPhong,
                        TongTienDichVu = tongTienDichVu,
                        TongThanhTien = tongThanhTien,
                        GhiChu = txtGhiChu.Text,
                        TrangThaiThanhToan = "Chưa thanh toán"
                    };
                    context.HoaDon.Add(hd);
                    context.SaveChanges();

                    foreach (var item in listChiTiet)
                    {
                        context.ChiTietHoaDon.Add(new ChiTietHoaDon
                        {
                            HoaDonID = hd.ID,
                            DichVuID = item.DichVuID,
                            SoLuongCu = item.SoLuongCu,
                            SoLuongMoi = item.SoLuongMoi,
                            SoLuongSuDung = item.SoLuongSuDung,
                            DonGiaLucThue = item.DonGiaLucThue,
                            ThanhTien = item.ThanhTien
                        });
                    }
                    context.SaveChanges();
                    MessageBox.Show("Lập hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}