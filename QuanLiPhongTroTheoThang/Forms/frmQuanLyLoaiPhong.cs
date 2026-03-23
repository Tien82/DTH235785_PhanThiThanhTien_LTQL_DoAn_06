using ClosedXML.Excel;
using QuanLyPhongTroTheoThang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLiPhongTroTheoThang.Forms
{
    public partial class frmQuanLyLoaiPhong : Form
    {
        public frmQuanLyLoaiPhong()
        {
            InitializeComponent();
        }
        QLPhongTroTheoThangDbContext context = new QLPhongTroTheoThangDbContext();
        bool xuLyThem = false;
        int id;

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;

            txtTenLoai.Enabled = giaTri;
            txtDonGia.Enabled = giaTri;
            txtDienTich.Enabled = giaTri;
            txtSoNguoi.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void frmQuanLyLoaiPhong_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            dgvLoaiPhong.AutoGenerateColumns = false;

            List<LoaiPhong> listLP = context.LoaiPhong.ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = listLP;

            txtTenLoai.DataBindings.Clear();
            txtTenLoai.DataBindings.Add("Text", bindingSource, "TenLoaiPhong", false, DataSourceUpdateMode.Never);

            txtDonGia.DataBindings.Clear();
            txtDonGia.DataBindings.Add("Text", bindingSource, "DonGia", false, DataSourceUpdateMode.Never);

            txtDienTich.DataBindings.Clear();
            txtDienTich.DataBindings.Add("Text", bindingSource, "DienTich", false, DataSourceUpdateMode.Never);

            txtSoNguoi.DataBindings.Clear();
            txtSoNguoi.DataBindings.Add("Text", bindingSource, "SoNguoiToiDa", false, DataSourceUpdateMode.Never);

            dgvLoaiPhong.DataSource = bindingSource;
            if (dgvLoaiPhong.Columns["DienTich"] != null)
            {
                dgvLoaiPhong.Columns["DienTich"].DefaultCellStyle.Format = "0.## 'm²'";
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtTenLoai.Clear();
            txtDonGia.Clear();
            txtDienTich.Clear();
            txtSoNguoi.Clear();
            txtTenLoai.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvLoaiPhong.CurrentRow == null) return;
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvLoaiPhong.CurrentRow.Cells["ID"].Value.ToString());
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvLoaiPhong.CurrentRow == null) return;
            string ten = txtTenLoai.Text;
            if (MessageBox.Show("Xác nhận xóa " + ten + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvLoaiPhong.CurrentRow.Cells["ID"].Value.ToString());
                LoaiPhong lp = context.LoaiPhong.Find(id);
                if (lp != null)
                {
                    context.LoaiPhong.Remove(lp);
                    context.SaveChanges();
                }
                frmQuanLyLoaiPhong_Load(sender, e);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenLoai.Text))
            {
                MessageBox.Show("Vui lòng nhập tên loại phòng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (xuLyThem)
            {
                LoaiPhong lp = new LoaiPhong();
                lp.TenLoaiPhong = txtTenLoai.Text;

                if (int.TryParse(txtDonGia.Text, out int gia)) lp.DonGia = gia;
                else lp.DonGia = 0;
                if (double.TryParse(txtDienTich.Text, out double dt)) lp.DienTich = dt;
                if (int.TryParse(txtSoNguoi.Text, out int sn)) lp.SoNguoiToiDa = sn;

                context.LoaiPhong.Add(lp);
                context.SaveChanges();
            }
            else
            {
                LoaiPhong lp = context.LoaiPhong.Find(id);
                if (lp != null)
                {
                    lp.TenLoaiPhong = txtTenLoai.Text;
                    if (int.TryParse(txtDonGia.Text, out int gia)) lp.DonGia = gia;
                    else lp.DonGia = 0;
                    if (double.TryParse(txtDienTich.Text, out double dt)) lp.DienTich = dt;
                    if (int.TryParse(txtSoNguoi.Text, out int sn)) lp.SoNguoiToiDa = sn;

                    context.LoaiPhong.Update(lp);
                    context.SaveChanges();
                }
            }
            frmQuanLyLoaiPhong_Load(sender, e);
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmQuanLyLoaiPhong_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult traloi = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (traloi == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (!txtTenLoai.Enabled)
            {
                txtTenLoai.Enabled = true;
                txtDonGia.Enabled = true;
                txtDienTich.Enabled = true;
                txtSoNguoi.Enabled = true;

                txtTenLoai.Clear();
                txtDonGia.Clear();
                txtDienTich.Clear();
                txtSoNguoi.Clear();

                MessageBox.Show("Các ô nhập liệu đã được mở khóa. Vui lòng nhập thông tin và nhấn Tìm kiếm lần nữa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool coDieuKien = false;
            string tenLoai = txtTenLoai.Text.Trim().ToLower();
            string donGiaStr = txtDonGia.Text.Trim();
            string dienTichStr = txtDienTich.Text.Trim();
            string soNguoiStr = txtSoNguoi.Text.Trim();

            int donGia = -1;
            double dienTich = -1;
            int soNguoi = -1;

            if (tenLoai != "") coDieuKien = true;
            if (donGiaStr != "" && int.TryParse(donGiaStr, out donGia)) coDieuKien = true;
            if (dienTichStr != "" && double.TryParse(dienTichStr, out dienTich)) coDieuKien = true;
            if (soNguoiStr != "" && int.TryParse(soNguoiStr, out soNguoi)) coDieuKien = true;

            if (!coDieuKien)
            {
                MessageBox.Show("Vui lòng nhập Tên loại, Đơn giá, Diện tích hoặc Số người tối đa để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<LoaiPhong> ketQuaTimKiem = new List<LoaiPhong>();

            foreach (LoaiPhong lp in context.LoaiPhong)
            {
                bool thoaMan = true;

                if (tenLoai != "" && (lp.TenLoaiPhong == null || !lp.TenLoaiPhong.ToLower().Contains(tenLoai))) thoaMan = false;
                if (donGia != -1 && lp.DonGia != donGia) thoaMan = false;
                if (dienTich != -1 && lp.DienTich != dienTich) thoaMan = false;
                if (soNguoi != -1 && lp.SoNguoiToiDa != soNguoi) thoaMan = false;

                if (thoaMan)
                {
                    ketQuaTimKiem.Add(lp);
                }
            }

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = ketQuaTimKiem;
            dgvLoaiPhong.DataSource = bindingSource;

            if (ketQuaTimKiem.Count == 0)
            {
                MessageBox.Show("Không tìm thấy loại phòng nào khớp với thông tin!", "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                        logChiTiet.AppendLine($"--- BẮT ĐẦU NHẬP LOẠI PHÒNG ({tongSoDong} dòng) ---");
                        logChiTiet.AppendLine($"Thời gian: {DateTime.Now}\n");

                        for (int i = dongBatDau; i <= lastRow; i++)
                        {
                            IXLRow row = worksheet.Row(i);
                            if (row.IsEmpty()) continue;

                            this.Text = $"Đang nhập dòng {i - dongBatDau + 1} / {tongSoDong} ...";
                            Application.DoEvents();

                            using (var dbTransaction = context.Database.BeginTransaction())
                            {
                                try
                                {
                                    LoaiPhong lpMoi = new LoaiPhong();

                                    string tenLP = row.Cell(2).Value.ToString().Trim();
                                    if (string.IsNullOrWhiteSpace(tenLP))
                                        throw new Exception("Tên loại phòng không được để trống.");

                                    lpMoi.TenLoaiPhong = tenLP;

                                    if (int.TryParse(row.Cell(3).Value.ToString(), out int donGia))
                                        lpMoi.DonGia = donGia;
                                    else
                                        throw new Exception("Đơn giá không hợp lệ (Phải là số nguyên).");

                                    if (double.TryParse(row.Cell(4).Value.ToString(), out double dienTich))
                                        lpMoi.DienTich = dienTich;
                                    else
                                        throw new Exception("Diện tích không hợp lệ (Phải là số).");

                                    if (int.TryParse(row.Cell(5).Value.ToString(), out int soNguoi))
                                        lpMoi.SoNguoiToiDa = soNguoi;
                                    else
                                        throw new Exception("Số người tối đa không hợp lệ (Phải là số nguyên).");

                                    context.LoaiPhong.Add(lpMoi);
                                    context.SaveChanges();
                                    dbTransaction.Commit();

                                    soDongThanhCong++;
                                    logChiTiet.AppendLine($"[SUCCESS] Dòng {i}: Nhập thành công loại phòng [{tenLP}]");
                                }
                                catch (Exception exRow)
                                {
                                    dbTransaction.Rollback();
                                    soDongThatBai++;
                                    logChiTiet.AppendLine($"[ERROR]   Dòng {i}: Thất bại! Lý do: {exRow.Message}");

                                    // Giải phóng các thay đổi lỗi khỏi context để tránh ảnh hưởng dòng sau
                                    var entries = context.ChangeTracker.Entries().Where(entry => entry.State != Microsoft.EntityFrameworkCore.EntityState.Unchanged).ToList();
                                    foreach (var entry in entries) entry.State = Microsoft.EntityFrameworkCore.EntityState.Detached;
                                }
                            }
                        }
                    }

                    this.Text = titleGoc;
                    logChiTiet.AppendLine($"\n--- KẾT THÚC ---");
                    logChiTiet.AppendLine($"Thành công: {soDongThanhCong} | Thất bại: {soDongThatBai}");

                    HienThiLogKetQua("BÁO CÁO NHẬP EXCEL LOẠI PHÒNG", logChiTiet.ToString());
                    frmQuanLyLoaiPhong_Load(sender, e);
                }
                catch (Exception ex)
                {
                    this.Text = titleGoc;
                    MessageBox.Show("Lỗi đọc file Excel: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            if (dgvLoaiPhong.Rows.Count == 0 || (dgvLoaiPhong.Rows.Count == 1 && dgvLoaiPhong.Rows[0].IsNewRow))
            {
                MessageBox.Show("Không có dữ liệu trên lưới để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                FileName = "DanhSachLoaiPhong_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                int soDongThanhCong = 0, soDongThatBai = 0;
                int tongSoDong = dgvLoaiPhong.Rows.Count;
                StringBuilder logChiTiet = new StringBuilder();
                string titleGoc = this.Text;

                try
                {
                    logChiTiet.AppendLine($"--- BẮT ĐẦU XUẤT DỮ LIỆU LOẠI PHÒNG ---");

                    DataTable table = new DataTable();
                    table.Columns.Add("ID", typeof(int));
                    table.Columns.Add("Tên loại phòng", typeof(string));
                    table.Columns.Add("Đơn giá", typeof(int));
                    table.Columns.Add("Diện tích", typeof(double));
                    table.Columns.Add("Số người tối đa", typeof(int));

                    // Ưu tiên xuất dòng bôi đen, nếu không chọn thì xuất tất cả
                    var rows = dgvLoaiPhong.SelectedRows.Count > 0
                               ? dgvLoaiPhong.SelectedRows.Cast<DataGridViewRow>()
                               : dgvLoaiPhong.Rows.Cast<DataGridViewRow>();

                    int i = 1;
                    foreach (DataGridViewRow row in rows)
                    {
                        if (row.IsNewRow) continue;

                        string ten = row.Cells["TenLoaiPhong"].Value?.ToString() ?? "Không xác định";

                        this.Text = $"Đang xuất dữ liệu {i} / {tongSoDong} ...";
                        Application.DoEvents();

                        try
                        {
                            table.Rows.Add(
                                row.Cells["ID"].Value,
                                row.Cells["TenLoaiPhong"].Value,
                                row.Cells["DonGia"].Value,
                                row.Cells["DienTich"].Value,
                                row.Cells["SoNguoiToiDa"].Value
                            );
                            soDongThanhCong++;
                            logChiTiet.AppendLine($"[SUCCESS] Dòng {i}: Xuất thành công loại phòng [{ten}]");
                        }
                        catch (Exception exRow)
                        {
                            soDongThatBai++;
                            logChiTiet.AppendLine($"[ERROR]   Dòng {i}: Lỗi xuất loại phòng [{ten}] - {exRow.Message}");
                        }
                        i++;
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "LoaiPhong");

                        // Định dạng tiêu đề cho đẹp
                        var header = sheet.Row(1);
                        header.Style.Font.Bold = true;
                        header.Style.Fill.BackgroundColor = XLColor.LightBlue;

                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                    }

                    this.Text = titleGoc;
                    logChiTiet.AppendLine($"\n--- KẾT THÚC ---");
                    logChiTiet.AppendLine($"Đã lưu File tại: {saveFileDialog.FileName}");
                    logChiTiet.AppendLine($"Thành công: {soDongThanhCong} | Thất bại: {soDongThatBai}");

                    HienThiLogKetQua("BÁO CÁO XUẤT EXCEL LOẠI PHÒNG", logChiTiet.ToString());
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
