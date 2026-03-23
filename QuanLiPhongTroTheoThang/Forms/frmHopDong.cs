using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyPhongTroTheoThang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuanLiPhongTroTheoThang.Forms
{
    public partial class frmHopDong : Form
    {
        public frmHopDong()
        {
            InitializeComponent();
        }

        QLPhongTroTheoThangDbContext context = new QLPhongTroTheoThangDbContext();
        int maNguoiThueTruyenSang = 0;
        bool xuLyThem = false;
        int id;

        public frmHopDong(int nguoiThueID = 0)
        {
            InitializeComponent();
            maNguoiThueTruyenSang = nguoiThueID;
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;

            cboNguoiThue.Enabled = giaTri;
            cboPhong.Enabled = giaTri;
            dtpNgayBatDau.Enabled = giaTri;
            dtpNgayKetThuc.Enabled = giaTri;
            numTienCoc.Enabled = giaTri;
            txtGhiChu.Enabled = giaTri;
            chkDaKetThuc.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void frmHopDong_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            cboNguoiThue.DataSource = context.NguoiThue.ToList();
            cboNguoiThue.ValueMember = "ID";
            cboNguoiThue.DisplayMember = "HoVaTen";

            cboPhong.DataSource = context.Phong.Where(p => p.TrangThai == "Trống").ToList();
            cboPhong.ValueMember = "ID";
            cboPhong.DisplayMember = "TenPhong";

            if (maNguoiThueTruyenSang != 0)
            {
                cboNguoiThue.SelectedValue = maNguoiThueTruyenSang;
                cboNguoiThue.Enabled = false;

                dgvHopDong.DataSource = null;
                dgvHopDong.DataSource = context.HopDong.Where(hd => hd.NguoiThueID == maNguoiThueTruyenSang).ToList();
            }
            else
            {
                cboNguoiThue.Enabled = false;

                dgvHopDong.DataSource = null;
                dgvHopDong.DataSource = context.HopDong.ToList();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            if (maNguoiThueTruyenSang == 0) cboNguoiThue.SelectedIndex = -1;
            cboPhong.SelectedIndex = -1;
            dtpNgayBatDau.Value = DateTime.Now;
            dtpNgayKetThuc.Value = DateTime.Now.AddMonths(6);
            numTienCoc.Value = 0;
            txtGhiChu.Clear();
            chkDaKetThuc.Checked = false;
            chkDaKetThuc.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvHopDong.CurrentRow == null) return;

            xuLyThem = false;
            BatTatChucNang(true);

            cboNguoiThue.Enabled = false;
            cboPhong.Enabled = false;

            id = Convert.ToInt32(dgvHopDong.CurrentRow.Cells["ID"].Value.ToString());
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvHopDong.CurrentRow == null) return;

            if (MessageBox.Show("Xác nhận xóa hợp đồng này?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvHopDong.CurrentRow.Cells["ID"].Value.ToString());
                HopDong hd = context.HopDong.Find(id);

                if (hd != null)
                {
                    Phong phongHienTai = context.Phong.Find(hd.PhongID);
                    if (phongHienTai != null)
                    {
                        phongHienTai.TrangThai = "Trống";
                        context.Phong.Update(phongHienTai);
                    }

                    context.HopDong.Remove(hd);
                    context.SaveChanges();

                    MessageBox.Show("Xóa hợp đồng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frmHopDong_Load(sender, e);
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboNguoiThue.SelectedValue == null || cboPhong.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ thông tin Người thuê và Phòng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dtpNgayKetThuc.Value.Date <= dtpNgayBatDau.Value.Date)
            {
                MessageBox.Show("Ngày kết thúc phải lớn hơn ngày bắt đầu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (xuLyThem)
            {
                HopDong hd = new HopDong();
                hd.NguoiThueID = Convert.ToInt32(cboNguoiThue.SelectedValue);
                hd.PhongID = Convert.ToInt32(cboPhong.SelectedValue);
                hd.NgayBatDau = dtpNgayBatDau.Value;
                hd.NgayKetThuc = dtpNgayKetThuc.Value;
                hd.TienCoc = Convert.ToInt32(numTienCoc.Value);
                hd.GhiChu = txtGhiChu.Text;
                hd.DaKetThuc = false;

                context.HopDong.Add(hd);

                Phong phongDuocThue = context.Phong.Find(hd.PhongID);
                if (phongDuocThue != null)
                {
                    phongDuocThue.TrangThai = "Đã thuê";
                    context.Phong.Update(phongDuocThue);
                }

                context.SaveChanges();
                MessageBox.Show("Thêm hợp đồng mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                HopDong hd = context.HopDong.Find(id);
                if (hd != null)
                {
                    hd.NgayBatDau = dtpNgayBatDau.Value;
                    hd.NgayKetThuc = dtpNgayKetThuc.Value;
                    hd.TienCoc = Convert.ToInt32(numTienCoc.Value);
                    hd.GhiChu = txtGhiChu.Text;
                    hd.DaKetThuc = chkDaKetThuc.Checked;

                    context.HopDong.Update(hd);
                    if (hd.DaKetThuc)
                    {
                        Phong phongHienTai = context.Phong.Find(hd.PhongID);
                        if (phongHienTai != null)
                        {
                            phongHienTai.TrangThai = "Trống";
                            context.Phong.Update(phongHienTai);
                        }
                    }
                    context.SaveChanges();
                    MessageBox.Show("Cập nhật hợp đồng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            frmHopDong_Load(sender, e);
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmHopDong_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvHopDong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !xuLyThem)
            {
                DataGridViewRow row = dgvHopDong.Rows[e.RowIndex];
                cboNguoiThue.SelectedValue = row.Cells["NguoiThueID"].Value;
                cboPhong.SelectedValue = row.Cells["PhongID"].Value;
                dtpNgayBatDau.Value = Convert.ToDateTime(row.Cells["NgayBatDau"].Value);
                dtpNgayKetThuc.Value = Convert.ToDateTime(row.Cells["NgayKetThuc"].Value);
                numTienCoc.Value = Convert.ToInt32(row.Cells["TienCoc"].Value);
                txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString();
                chkDaKetThuc.Checked = Convert.ToBoolean(row.Cells["DaKetThuc"].Value);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            bool coDieuKien = false;
            int maNguoiThue = -1;
            int maPhong = -1;
            string ghiChu = txtGhiChu.Text.Trim().ToLower();

            if (cboNguoiThue.SelectedValue != null && cboNguoiThue.SelectedIndex >= 0)
            {
                maNguoiThue = Convert.ToInt32(cboNguoiThue.SelectedValue);
                coDieuKien = true;
            }

            if (cboPhong.SelectedValue != null && cboPhong.SelectedIndex >= 0)
            {
                maPhong = Convert.ToInt32(cboPhong.SelectedValue);
                coDieuKien = true;
            }

            if (ghiChu != "")
            {
                coDieuKien = true;
            }

            if (!coDieuKien)
            {
                MessageBox.Show("Vui lòng chọn Người thuê, Phòng hoặc nhập Ghi chú để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<HopDong> ketQuaTimKiem = new List<HopDong>();

            foreach (HopDong hd in context.HopDong)
            {
                bool thoaMan = true;

                if (maNguoiThue != -1 && hd.NguoiThueID != maNguoiThue) thoaMan = false;
                if (maPhong != -1 && hd.PhongID != maPhong) thoaMan = false;
                if (ghiChu != "" && (hd.GhiChu == null || !hd.GhiChu.ToLower().Contains(ghiChu))) thoaMan = false;

                if (thoaMan)
                {
                    ketQuaTimKiem.Add(hd);
                }
            }

            dgvHopDong.DataSource = null;
            dgvHopDong.DataSource = ketQuaTimKiem;

            if (ketQuaTimKiem.Count == 0)
            {
                MessageBox.Show("Không tìm thấy hợp đồng nào khớp với thông tin!", "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void HienThiLogKetQua(string tieuDe, string noiDungLog)
        {
            Form frmLog = new Form
            {
                Text = tieuDe,
                Size = new System.Drawing.Size(700, 450),
                StartPosition = FormStartPosition.CenterParent,
                ShowIcon = false
            };
            TextBox txtLog = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                Dock = DockStyle.Fill,
                Text = noiDungLog,
                Font = new System.Drawing.Font("Consolas", 10),
                BackColor = System.Drawing.Color.Black,
                ForeColor = System.Drawing.Color.LimeGreen
            };
            frmLog.Controls.Add(txtLog);
            frmLog.ShowDialog();
        }
        
        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog { Filter = "Tập tin Excel *.xlsx|*.xlsx" };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                int dongBatDau = 2;
                int soDongThanhCong = 0, soDongThatBai = 0;
                StringBuilder logChiTiet = new StringBuilder();
                string titleGoc = this.Text;

                try
                {
                    using (XLWorkbook workbook = new XLWorkbook(openFileDialog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        int lastRow = worksheet.LastRowUsed().RowNumber();
                        int tongSoDong = lastRow - dongBatDau + 1;

                        logChiTiet.AppendLine($"--- BẮT ĐẦU NHẬP HỢP ĐỒNG ({tongSoDong} dòng) ---");
                        logChiTiet.AppendLine($"Thời gian: {DateTime.Now}\n");

                        for (int i = dongBatDau; i <= lastRow; i++)
                        {
                            IXLRow row = worksheet.Row(i);
                            if (row.IsEmpty()) continue;

                            this.Text = $"Đang xử lý dòng {i - dongBatDau + 1} / {tongSoDong}...";
                            Application.DoEvents();

                            using (var dbTransaction = context.Database.BeginTransaction())
                            {
                                try
                                {
                                    HopDong hdMoi = new HopDong();

                                    // Đọc dữ liệu từ các cột
                                    if (int.TryParse(row.Cell(2).Value.ToString(), out int ntID)) hdMoi.NguoiThueID = ntID;
                                    else throw new Exception("ID Người thuê không hợp lệ.");

                                    if (int.TryParse(row.Cell(3).Value.ToString(), out int pID)) hdMoi.PhongID = pID;
                                    else throw new Exception("ID Phòng không hợp lệ.");

                                    hdMoi.NgayBatDau = row.Cell(4).GetDateTime();
                                    hdMoi.NgayKetThuc = row.Cell(5).GetDateTime();
                                    hdMoi.TienCoc = row.Cell(6).GetValue<int>();
                                    hdMoi.GhiChu = row.Cell(7).Value.ToString();
                                    hdMoi.DaKetThuc = row.Cell(8).GetValue<bool>();

                                    // Logic nghiệp vụ: Cập nhật trạng thái phòng
                                    if (!hdMoi.DaKetThuc)
                                    {
                                        Phong p = context.Phong.Find(hdMoi.PhongID);
                                        if (p != null)
                                        {
                                            if (p.TrangThai == "Đã thuê")
                                                throw new Exception($"Phòng ID {p.ID} hiện đang có người ở, không thể lập thêm hợp đồng.");

                                            p.TrangThai = "Đã thuê";
                                            context.Phong.Update(p);
                                        }
                                    }

                                    context.HopDong.Add(hdMoi);
                                    context.SaveChanges();
                                    dbTransaction.Commit();

                                    soDongThanhCong++;
                                    logChiTiet.AppendLine($"[SUCCESS] Dòng {i}: Hợp đồng NT {hdMoi.NguoiThueID} - Phòng {hdMoi.PhongID} thành công.");
                                }
                                catch (Exception exRow)
                                {
                                    dbTransaction.Rollback();
                                    soDongThatBai++;
                                    logChiTiet.AppendLine($"[ERROR]   Dòng {i}: {exRow.Message}");

                                    var entries = context.ChangeTracker.Entries().Where(e => e.State != EntityState.Unchanged).ToList();
                                    foreach (var entry in entries) entry.State = EntityState.Detached;
                                }
                            }
                        }
                    }

                    this.Text = titleGoc;
                    logChiTiet.AppendLine($"\n--- KẾT THÚC ---");
                    logChiTiet.AppendLine($"Thành công: {soDongThanhCong} | Thất bại: {soDongThatBai}");

                    HienThiLogKetQua("BÁO CÁO NHẬP EXCEL HỢP ĐỒNG", logChiTiet.ToString());
                    frmHopDong_Load(sender, e);
                }
                catch (Exception ex)
                {
                    this.Text = titleGoc;
                    MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btnXuat_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem trên lưới có dữ liệu hay không
            if (dgvHopDong.Rows.Count == 0 || (dgvHopDong.Rows.Count == 1 && dgvHopDong.Rows[0].IsNewRow))
            {
                MessageBox.Show("Không có dữ liệu trên lưới để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                FileName = "DanhSachHopDong_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx",
                Title = "Chọn nơi lưu tập tin Excel"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                int soDongThanhCong = 0, soDongThatBai = 0;
                int tongSoDong = dgvHopDong.Rows.Count;
                StringBuilder logChiTiet = new StringBuilder();
                string titleGoc = this.Text;

                try
                {
                    logChiTiet.AppendLine($"--- BẮT ĐẦU XUẤT DỮ LIỆU HỢP ĐỒNG ({DateTime.Now}) ---");

                    DataTable table = new DataTable();
                    table.Columns.Add("ID", typeof(int));
                    table.Columns.Add("ID Người Thuê", typeof(int));
                    table.Columns.Add("ID Phòng", typeof(int));
                    table.Columns.Add("Ngày Bắt Đầu", typeof(DateTime));
                    table.Columns.Add("Ngày Kết Thúc", typeof(DateTime));
                    table.Columns.Add("Tiền Cọc", typeof(int));
                    table.Columns.Add("Ghi Chú", typeof(string));
                    table.Columns.Add("Đã Kết Thúc", typeof(string)); // Chuyển bool sang chuỗi để dễ đọc

                    // Xác định danh sách dòng cần xuất: Ưu tiên dòng bôi đen, nếu không chọn thì xuất tất cả
                    var rowsToExport = dgvHopDong.SelectedRows.Count > 0
                                       ? dgvHopDong.SelectedRows.Cast<DataGridViewRow>()
                                       : dgvHopDong.Rows.Cast<DataGridViewRow>();

                    int i = 1;
                    foreach (DataGridViewRow row in rowsToExport)
                    {
                        if (row.IsNewRow) continue;

                        this.Text = $"Đang xuất dữ liệu {i}...";
                        Application.DoEvents();

                        try
                        {
                            // Lấy ID để truy vấn lại DB đảm bảo dữ liệu mới nhất (hoặc lấy trực tiếp từ Grid)
                            table.Rows.Add(
                                row.Cells["ID"].Value,
                                row.Cells["NguoiThueID"].Value,
                                row.Cells["PhongID"].Value,
                                row.Cells["NgayBatDau"].Value,
                                row.Cells["NgayKetThuc"].Value,
                                row.Cells["TienCoc"].Value,
                                row.Cells["GhiChu"].Value,
                                Convert.ToBoolean(row.Cells["DaKetThuc"].Value) ? "Rồi" : "Chưa"
                            );
                            soDongThanhCong++;
                        }
                        catch (Exception exRow)
                        {
                            soDongThatBai++;
                            logChiTiet.AppendLine($"[ERROR] Dòng {i} (ID: {row.Cells["ID"].Value}): {exRow.Message}");
                        }
                        i++;
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "HopDong");

                        // Định dạng tiêu đề cho đẹp
                        var header = sheet.Row(1);
                        header.Style.Font.Bold = true;
                        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#4F81BD");
                        header.Style.Font.FontColor = XLColor.White;

                        // Căn chỉnh độ rộng cột tự động
                        sheet.Columns().AdjustToContents();

                        wb.SaveAs(saveFileDialog.FileName);
                    }

                    this.Text = titleGoc;
                    logChiTiet.AppendLine($"\n--- KẾT THÚC ---");
                    logChiTiet.AppendLine($"Đã lưu File tại: {saveFileDialog.FileName}");
                    logChiTiet.AppendLine($"Thành công: {soDongThanhCong} | Thất bại: {soDongThatBai}");

                    // Hiển thị kết quả qua cửa sổ Log màu đen
                    HienThiLogKetQua("BÁO CÁO XUẤT EXCEL HỢP ĐỒNG", logChiTiet.ToString());
                }
                catch (Exception ex)
                {
                    this.Text = titleGoc;
                    MessageBox.Show("Lỗi tạo file Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}