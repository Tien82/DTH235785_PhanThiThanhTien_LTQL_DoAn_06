using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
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
    public partial class frmThietBi : Form
    {
        public frmThietBi()
        {
            InitializeComponent();
        }
        QLPhongTroTheoThangDbContext context = new QLPhongTroTheoThangDbContext();
        int idThietBi = 0;
        bool isAdding = false;

        private void LoadDanhSachThietBi()
        {
            var listThietBi = context.ThietBi.Select(tb => new
            {
                ID = tb.ID,
                TenThietBi = tb.TenThietBi,
                LoaiThietBi = tb.LoaiThietBi,
                GiaTri = tb.GiaTri,
                TinhTrang = tb.TinhTrang,
                PhongID = tb.PhongID,
                TenPhong = tb.Phong.TenPhong
            }).ToList();

            dgvThietBi.DataSource = listThietBi;
        }

        private void BatTatChucNang(bool isEditing)
        {
            txtTenThietBi.Enabled = isEditing;
            txtLoaiThietBi.Enabled = isEditing;
            numGiaTri.Enabled = isEditing;
            cboTinhTrang.Enabled = isEditing;
            cboPhong.Enabled = isEditing;

            btnThem.Enabled = !isEditing;
            btnSua.Enabled = !isEditing;
            btnXoa.Enabled = !isEditing;
            btnLuu.Enabled = isEditing;
            btnHuyBo.Enabled = isEditing;
            dgvThietBi.Enabled = !isEditing;
        }

        private void ClearInputs()
        {
            txtTenThietBi.Clear();
            txtLoaiThietBi.Clear();
            numGiaTri.Value = 0;
            cboTinhTrang.SelectedIndex = 0;
            cboPhong.SelectedIndex = -1;
            idThietBi = 0;
        }
        private void frmThietBi_Load(object sender, EventArgs e)
        {
            dgvThietBi.AutoGenerateColumns = false;
            cboPhong.DataSource = context.Phong.ToList();
            cboPhong.DisplayMember = "TenPhong";
            cboPhong.ValueMember = "ID";
            cboPhong.SelectedIndex = -1; // Mặc định không chọn phòng nào

            cboTinhTrang.SelectedIndex = 0; // Mặc định chọn dòng đầu tiên của tình trạng

            LoadDanhSachThietBi();
            BatTatChucNang(false);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isAdding = true;
            ClearInputs();
            BatTatChucNang(true);
            txtTenThietBi.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idThietBi == 0)
            {
                MessageBox.Show("Vui lòng chọn một thiết bị từ danh sách để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            isAdding = false;
            BatTatChucNang(true);
            txtTenThietBi.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idThietBi == 0)
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa thiết bị này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    ThietBi tbXoa = context.ThietBi.Find(idThietBi);
                    if (tbXoa != null)
                    {
                        context.ThietBi.Remove(tbXoa);
                        context.SaveChanges();
                        MessageBox.Show("Xóa thiết bị thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ClearInputs();
                        LoadDanhSachThietBi();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra ràng buộc
            if (string.IsNullOrWhiteSpace(txtTenThietBi.Text))
            {
                MessageBox.Show("Tên thiết bị không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenThietBi.Focus();
                return;
            }
            if (cboPhong.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn phòng đang chứa thiết bị này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboPhong.Focus();
                return;
            }

            try
            {
                if (isAdding)
                {
                    ThietBi tbMoi = new ThietBi
                    {
                        TenThietBi = txtTenThietBi.Text.Trim(),
                        LoaiThietBi = txtLoaiThietBi.Text.Trim(),
                        GiaTri = numGiaTri.Value, // Kiểu decimal
                        TinhTrang = cboTinhTrang.Text,
                        PhongID = Convert.ToInt32(cboPhong.SelectedValue)
                    };
                    context.ThietBi.Add(tbMoi);
                    MessageBox.Show("Thêm thiết bị thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    ThietBi tbSua = context.ThietBi.Find(idThietBi);
                    if (tbSua != null)
                    {
                        tbSua.TenThietBi = txtTenThietBi.Text.Trim();
                        tbSua.LoaiThietBi = txtLoaiThietBi.Text.Trim();
                        tbSua.GiaTri = numGiaTri.Value;
                        tbSua.TinhTrang = cboTinhTrang.Text;
                        tbSua.PhongID = Convert.ToInt32(cboPhong.SelectedValue);

                        context.ThietBi.Update(tbSua);
                        MessageBox.Show("Cập nhật thiết bị thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                context.SaveChanges();
                LoadDanhSachThietBi();
                BatTatChucNang(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            ClearInputs();
            BatTatChucNang(false);

            if (dgvThietBi.Rows.Count > 0)
            {
                dgvThietBi_CellClick(null, new DataGridViewCellEventArgs(0, 0));
            }
        }

        private void dgvThietBi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvThietBi.Rows[e.RowIndex].Cells["ID"].Value != null)
            {
                try
                {
                    idThietBi = Convert.ToInt32(dgvThietBi.Rows[e.RowIndex].Cells["ID"].Value);
                    txtTenThietBi.Text = dgvThietBi.Rows[e.RowIndex].Cells["TenThietBi"].Value?.ToString();
                    txtLoaiThietBi.Text = dgvThietBi.Rows[e.RowIndex].Cells["LoaiThietBi"].Value?.ToString();
                    numGiaTri.Value = Convert.ToDecimal(dgvThietBi.Rows[e.RowIndex].Cells["GiaTri"].Value);
                    cboTinhTrang.Text = dgvThietBi.Rows[e.RowIndex].Cells["TinhTrang"].Value?.ToString();

                    if (dgvThietBi.Rows[e.RowIndex].Cells["PhongID"].Value != null)
                    {
                        cboPhong.SelectedValue = Convert.ToInt32(dgvThietBi.Rows[e.RowIndex].Cells["PhongID"].Value);
                    }
                }
                catch { /* Bỏ qua lỗi null */ }
            }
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
            bool coDieuKien = false;
            string tenTB = txtTenThietBi.Text.Trim().ToLower();
            int phongID = -1;

            if (cboPhong.SelectedValue != null && cboPhong.SelectedIndex >= 0)
            {
                phongID = Convert.ToInt32(cboPhong.SelectedValue);
                coDieuKien = true;
            }

            if (tenTB != "") coDieuKien = true;

            if (!coDieuKien)
            {
                MessageBox.Show("Vui lòng nhập Tên thiết bị hoặc chọn Phòng để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("TenThietBi", typeof(string));
            dt.Columns.Add("LoaiThietBi", typeof(string));
            dt.Columns.Add("GiaTri", typeof(decimal));
            dt.Columns.Add("TinhTrang", typeof(string));
            dt.Columns.Add("PhongID", typeof(int));
            dt.Columns.Add("TenPhong", typeof(string));

            foreach (ThietBi tb in context.ThietBi)
            {
                bool thoaMan = true;

                if (tenTB != "" && (tb.TenThietBi == null || !tb.TenThietBi.ToLower().Contains(tenTB))) thoaMan = false;
                if (phongID != -1 && tb.PhongID != phongID) thoaMan = false;

                if (thoaMan)
                {
                    string tenPhong = "";
                    foreach (Phong p in context.Phong)
                    {
                        if (p.ID == tb.PhongID)
                        {
                            tenPhong = p.TenPhong;
                            break;
                        }
                    }
                    dt.Rows.Add(tb.ID, tb.TenThietBi, tb.LoaiThietBi, tb.GiaTri, tb.TinhTrang, tb.PhongID, tenPhong);
                }
            }

            dgvThietBi.DataSource = dt;

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy thiết bị nào khớp với thông tin!", "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                        logChiTiet.AppendLine($"--- BẮT ĐẦU NHẬP DỮ LIỆU THIẾT BỊ ({tongSoDong} dòng) ---");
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
                                    ThietBi tbMoi = new ThietBi();

                                    string tenTB = row.Cell(2).Value.ToString().Trim();
                                    if (string.IsNullOrWhiteSpace(tenTB))
                                        throw new Exception("Tên thiết bị không được để trống.");

                                    tbMoi.TenThietBi = tenTB;
                                    tbMoi.LoaiThietBi = row.Cell(3).Value.ToString().Trim();

                                    if (decimal.TryParse(row.Cell(4).Value.ToString(), out decimal giaTri))
                                        tbMoi.GiaTri = giaTri;
                                    else
                                        throw new Exception("Giá trị không hợp lệ (Phải là số).");

                                    tbMoi.TinhTrang = row.Cell(5).Value.ToString().Trim();
                                    if (string.IsNullOrEmpty(tbMoi.TinhTrang)) tbMoi.TinhTrang = "Mới";

                                    if (int.TryParse(row.Cell(6).Value.ToString(), out int pID))
                                        tbMoi.PhongID = pID;
                                    else
                                        throw new Exception("ID Phòng không hợp lệ.");

                                    context.ThietBi.Add(tbMoi);
                                    context.SaveChanges();
                                    dbTransaction.Commit();

                                    soDongThanhCong++;
                                    logChiTiet.AppendLine($"[SUCCESS] Dòng {i}: Nhập thành công thiết bị [{tenTB}]");
                                }
                                catch (Exception exRow)
                                {
                                    dbTransaction.Rollback();
                                    soDongThatBai++;
                                    logChiTiet.AppendLine($"[ERROR]   Dòng {i}: Thất bại! Lý do: {exRow.Message}");

                                    // Giải phóng các thực thể lỗi khỏi context để tránh ảnh hưởng dòng sau
                                    var entries = context.ChangeTracker.Entries().Where(entry => entry.State != EntityState.Unchanged).ToList();
                                    foreach (var entry in entries) entry.State = EntityState.Detached;
                                }
                            }
                        }
                    }

                    this.Text = titleGoc;
                    logChiTiet.AppendLine($"\n--- KẾT THÚC ---");
                    logChiTiet.AppendLine($"Thành công: {soDongThanhCong} | Thất bại: {soDongThatBai}");

                    HienThiLogKetQua("BÁO CÁO NHẬP EXCEL THIẾT BỊ", logChiTiet.ToString());
                    LoadDanhSachThietBi();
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
            if (dgvThietBi.Rows.Count == 0 || (dgvThietBi.Rows.Count == 1 && dgvThietBi.Rows[0].IsNewRow))
            {
                MessageBox.Show("Không có dữ liệu trên lưới để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                FileName = "DanhSachThietBi_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                int soDongThanhCong = 0, soDongThatBai = 0;
                int tongSoDong = dgvThietBi.Rows.Count;
                StringBuilder logChiTiet = new StringBuilder();
                string titleGoc = this.Text;

                try
                {
                    logChiTiet.AppendLine($"--- BẮT ĐẦU XUẤT DỮ LIỆU THIẾT BỊ ---");

                    DataTable table = new DataTable();
                    table.Columns.Add("ID", typeof(int));
                    table.Columns.Add("Tên thiết bị", typeof(string));
                    table.Columns.Add("Loại thiết bị", typeof(string));
                    table.Columns.Add("Giá trị", typeof(decimal));
                    table.Columns.Add("Tình trạng", typeof(string));
                    table.Columns.Add("Phòng", typeof(string));

                    var rows = dgvThietBi.SelectedRows.Count > 0
                               ? dgvThietBi.SelectedRows.Cast<DataGridViewRow>()
                               : dgvThietBi.Rows.Cast<DataGridViewRow>();

                    int i = 1;
                    foreach (DataGridViewRow row in rows)
                    {
                        if (row.IsNewRow) continue;

                        string ten = row.Cells["TenThietBi"].Value?.ToString() ?? "Không xác định";
                        this.Text = $"Đang xuất dữ liệu {i}...";
                        Application.DoEvents();

                        try
                        {
                            // Lấy ID từ Grid và truy vấn lại DB để lấy tên phòng chính xác
                            int idTB = Convert.ToInt32(row.Cells["ID"].Value);
                            var tb = context.ThietBi.Find(idTB);

                            if (tb != null)
                            {
                                table.Rows.Add(
                                    tb.ID,
                                    tb.TenThietBi,
                                    tb.LoaiThietBi,
                                    tb.GiaTri,
                                    tb.TinhTrang,
                                    tb.Phong?.TenPhong ?? "N/A"
                                );
                                soDongThanhCong++;
                            }
                        }
                        catch (Exception exRow)
                        {
                            soDongThatBai++;
                            logChiTiet.AppendLine($"[ERROR] Dòng {i}: Lỗi xuất dữ liệu [{ten}] - {exRow.Message}");
                        }
                        i++;
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "ThietBi");

                        var header = sheet.Row(1);
                        header.Style.Font.Bold = true;
                        header.Style.Fill.BackgroundColor = XLColor.DarkCyan;
                        header.Style.Font.FontColor = XLColor.White;
                        sheet.Column(4).Style.NumberFormat.Format = "#,##0";

                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                    }

                    this.Text = titleGoc;
                    logChiTiet.AppendLine($"\n--- KẾT THÚC ---");
                    logChiTiet.AppendLine($"Thành công: {soDongThanhCong} | Thất bại: {soDongThatBai}");

                    HienThiLogKetQua("BÁO CÁO XUẤT EXCEL THIẾT BỊ", logChiTiet.ToString());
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
