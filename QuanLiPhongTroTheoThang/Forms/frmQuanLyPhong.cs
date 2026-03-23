using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyPhongTroTheoThang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace QuanLiPhongTroTheoThang.Forms
{
    public partial class frmQuanLyPhong : Form
    {
        public frmQuanLyPhong()
        {
            InitializeComponent();
        }
        string imagesFolder = Path.Combine(Application.StartupPath, "Images");
        string tenFileAnh = "";
        QLPhongTroTheoThangDbContext context = new QLPhongTroTheoThangDbContext();
        bool xuLyThem = false;
        int id = 0;
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;

            txtTenPhong.Enabled = giaTri;
            cboLoaiPhong.Enabled = giaTri;
            cboKhuVuc.Enabled = giaTri;
            txtTrangThai.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void frmQuanLyPhong_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LoadData();
        }
        private void LoadData()
        {
            cboKhuVuc.DataSource = context.KhuVuc.ToList();
            cboKhuVuc.DisplayMember = "TenKhuVuc";
            cboKhuVuc.ValueMember = "ID";

            cboLoaiPhong.DataSource = context.LoaiPhong.ToList();
            cboLoaiPhong.DisplayMember = "TenLoaiPhong";
            cboLoaiPhong.ValueMember = "ID";

            var listPhong = context.Phong.Select(p => new
            {
                ID = p.ID,
                TenPhong = p.TenPhong,
                KhuVucID = p.KhuVucID,
                TenKhuVuc = p.KhuVuc.TenKhuVuc,
                LoaiPhongID = p.LoaiPhongID,
                TenLoaiPhong = p.LoaiPhong.TenLoaiPhong,
                TrangThai = p.TrangThai,
                HinhAnh = p.HinhAnh
            }).ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = listPhong;

            txtTenPhong.DataBindings.Clear();
            txtTenPhong.DataBindings.Add("Text", bindingSource, "TenPhong", true, DataSourceUpdateMode.Never);

            txtTrangThai.DataBindings.Clear();
            txtTrangThai.DataBindings.Add("Text", bindingSource, "TrangThai", true, DataSourceUpdateMode.Never);

            cboKhuVuc.DataBindings.Clear();
            cboKhuVuc.DataBindings.Add("SelectedValue", bindingSource, "KhuVucID", true, DataSourceUpdateMode.Never);

            cboLoaiPhong.DataBindings.Clear();
            cboLoaiPhong.DataBindings.Add("SelectedValue", bindingSource, "LoaiPhongID", true, DataSourceUpdateMode.Never);

            picHinhAnh.DataBindings.Clear();
            Binding hinhAnhBind = new Binding("ImageLocation", bindingSource, "HinhAnh", true, DataSourceUpdateMode.Never);
            hinhAnhBind.Format += (s, ev) =>
            {
                if (ev.Value != null && !string.IsNullOrWhiteSpace(ev.Value.ToString()))
                {
                    string imgPath = Path.Combine(imagesFolder, ev.Value.ToString());
                    ev.Value = File.Exists(imgPath) ? imgPath : null;
                }
            };
            picHinhAnh.DataBindings.Add(hinhAnhBind);

            dgvPhong.Columns.Clear();
            dgvPhong.AutoGenerateColumns = false;

            dgvPhong.Columns.Add(new DataGridViewTextBoxColumn { Name = "colID", DataPropertyName = "ID", HeaderText = "ID" });
            dgvPhong.Columns.Add(new DataGridViewImageColumn { Name = "colHinhAnh", HeaderText = "Hình Ảnh", ImageLayout = DataGridViewImageCellLayout.Zoom });
            dgvPhong.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTenPhong", DataPropertyName = "TenPhong", HeaderText = "Tên Phòng" });
            dgvPhong.Columns.Add(new DataGridViewTextBoxColumn { Name = "colKhuVuc", DataPropertyName = "TenKhuVuc", HeaderText = "Khu Vực" });
            dgvPhong.Columns.Add(new DataGridViewTextBoxColumn { Name = "colLoaiPhong", DataPropertyName = "TenLoaiPhong", HeaderText = "Loại Phòng" });
            dgvPhong.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTrangThai", DataPropertyName = "TrangThai", HeaderText = "Trạng Thái" });

            dgvPhong.DataSource = null;
            dgvPhong.DataSource = bindingSource;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtTenPhong.Clear();
            txtTrangThai.Text = "Trống";
            txtTenPhong.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvPhong.CurrentRow == null) return;
            xuLyThem = false;
            BatTatChucNang(true);

            if (dgvPhong.CurrentRow.Cells["colID"].Value != null)
            {
                id = Convert.ToInt32(dgvPhong.CurrentRow.Cells["colID"].Value.ToString());
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvPhong.CurrentRow == null) return;

            string ten = txtTenPhong.Text;
            if (MessageBox.Show("Xác nhận xóa " + ten + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int idXoa = Convert.ToInt32(dgvPhong.CurrentRow.Cells["colID"].Value.ToString());
                var ph = context.Phong.Find(idXoa);
                if (ph != null)
                {
                    context.Phong.Remove(ph);
                    context.SaveChanges();
                    LoadData();
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenPhong.Text))
            {
                MessageBox.Show("Vui lòng nhập tên phòng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (xuLyThem)
            {
                Phong p = new Phong();
                p.TenPhong = txtTenPhong.Text;
                p.TrangThai = txtTrangThai.Text;

                p.KhuVucID = (int)cboKhuVuc.SelectedValue;
                p.LoaiPhongID = (int)cboLoaiPhong.SelectedValue;

                if (!string.IsNullOrEmpty(tenFileAnh))
                {
                    p.HinhAnh = tenFileAnh;
                }

                context.Phong.Add(p);
                context.SaveChanges();
            }
            else
            {
                var p = context.Phong.Find(id);
                if (p != null)
                {
                    p.TenPhong = txtTenPhong.Text;
                    p.TrangThai = txtTrangThai.Text;

                    p.KhuVucID = (int)cboKhuVuc.SelectedValue;
                    p.LoaiPhongID = (int)cboLoaiPhong.SelectedValue;

                    if (!string.IsNullOrEmpty(tenFileAnh))
                    {
                        p.HinhAnh = tenFileAnh;
                    }

                    context.Phong.Update(p);
                    context.SaveChanges();
                }
            }

            BatTatChucNang(false);
            LoadData();
            tenFileAnh = "";
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LoadData();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult traloi = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (traloi == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Hình ảnh|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                if (!Directory.Exists(imagesFolder)) Directory.CreateDirectory(imagesFolder);

                string ext = Path.GetExtension(openFile.FileName);
                tenFileAnh = "Phong_" + DateTime.Now.Ticks.ToString() + ext;
                string fileSavePath = Path.Combine(imagesFolder, tenFileAnh);

                File.Copy(openFile.FileName, fileSavePath, true);

                using (FileStream fs = new FileStream(fileSavePath, FileMode.Open, FileAccess.Read))
                {
                    if (picHinhAnh.Image != null) picHinhAnh.Image.Dispose();
                    picHinhAnh.Image = Image.FromStream(fs);
                }
                DongBoAnhXuongGrid();
            }
        }

        private void btnXoaAnh_Click(object sender, EventArgs e)
        {
            if (picHinhAnh.Image != null)
            {
                picHinhAnh.Image.Dispose();
                picHinhAnh.Image = null;
            }
            tenFileAnh = "";
        }

        private void btnXoayAnh_Click(object sender, EventArgs e)
        {
            if (picHinhAnh.Image != null && !string.IsNullOrEmpty(tenFileAnh))
            {
                picHinhAnh.Image.RotateFlip(RotateFlipType.Rotate90FlipNone);
                picHinhAnh.Refresh();

                string fileSavePath = Path.Combine(imagesFolder, tenFileAnh);
                picHinhAnh.Image.Save(fileSavePath);

                DongBoAnhXuongGrid();
            }
        }

        private void dgvPhong_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvPhong.Columns[e.ColumnIndex].Name == "colHinhAnh" && e.RowIndex >= 0)
            {
                var rowData = dgvPhong.Rows[e.RowIndex].DataBoundItem as DanhSachPhong;
                if (rowData != null && !string.IsNullOrWhiteSpace(rowData.HinhAnh))
                {
                    string imgPath = Path.Combine(imagesFolder, rowData.HinhAnh);

                    if (File.Exists(imgPath))
                    {
                        using (FileStream fs = new FileStream(imgPath, FileMode.Open, FileAccess.Read))
                        {
                            Image img = Image.FromStream(fs);
                            e.Value = new Bitmap(img, 40, 40);
                            e.FormattingApplied = true;
                        }
                    }
                }
            }
        }

        private void dgvPhong_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }
        public class DanhSachPhong
        {
            public int ID { get; set; }
            public string TenPhong { get; set; }
            public int KhuVucID { get; set; }
            public string TenKhuVuc { get; set; }
            public int LoaiPhongID { get; set; }
            public string TenLoaiPhong { get; set; }
            public string TrangThai { get; set; }
            public string HinhAnh { get; set; }
        }
        private void DongBoAnhXuongGrid()
        {
            if (!xuLyThem && dgvPhong.CurrentRow != null)
            {
                var rowData = dgvPhong.CurrentRow.DataBoundItem as Phong;
                if (rowData != null)
                {
                    rowData.HinhAnh = tenFileAnh;
                    dgvPhong.InvalidateRow(dgvPhong.CurrentRow.Index);
                }
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            if (dgvPhong.Rows.Count == 0 || (dgvPhong.Rows.Count == 1 && dgvPhong.Rows[0].IsNewRow))
            {
                MessageBox.Show("Không có dữ liệu trên lưới để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                FileName = "DanhSachPhong_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                int soDongThanhCong = 0, soDongThatBai = 0;
                int tongSoDong = dgvPhong.Rows.Count;
                StringBuilder logChiTiet = new StringBuilder();
                string titleGoc = this.Text;

                try
                {
                    logChiTiet.AppendLine($"--- BẮT ĐẦU XUẤT DỮ LIỆU PHÒNG ---");

                    DataTable table = new DataTable();
                    table.Columns.Add("ID", typeof(int));
                    table.Columns.Add("TenPhong", typeof(string));
                    table.Columns.Add("KhuVucID", typeof(int));
                    table.Columns.Add("LoaiPhongID", typeof(int));
                    table.Columns.Add("TrangThai", typeof(string));
                    table.Columns.Add("HinhAnh", typeof(string));

                    // Ưu tiên các dòng được chọn, nếu không chọn thì xuất toàn bộ
                    var rows = dgvPhong.SelectedRows.Count > 0
                               ? dgvPhong.SelectedRows.Cast<DataGridViewRow>()
                               : dgvPhong.Rows.Cast<DataGridViewRow>();

                    int i = 1;
                    foreach (DataGridViewRow row in rows)
                    {
                        if (row.IsNewRow) continue;

                        this.Text = $"Đang xuất dữ liệu {i} / {tongSoDong} ...";
                        Application.DoEvents();

                        try
                        {
                            // Lấy ID từ cột "colID" (phải khớp với Name bạn đặt trong Designer)
                            int idPhong = Convert.ToInt32(row.Cells["colID"].Value);
                            var p = context.Phong.Find(idPhong);

                            if (p != null)
                            {
                                table.Rows.Add(p.ID, p.TenPhong, p.KhuVucID, p.LoaiPhongID, p.TrangThai, p.HinhAnh);
                                soDongThanhCong++;
                            }
                        }
                        catch (Exception exRow)
                        {
                            soDongThatBai++;
                            logChiTiet.AppendLine($"[ERROR] Dòng {i}: Lỗi xuất dữ liệu - {exRow.Message}");
                        }
                        i++;
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "Phong");

                        // Định dạng tiêu đề
                        var header = sheet.Row(1);
                        header.Style.Font.Bold = true;
                        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#4F81BD");
                        header.Style.Font.FontColor = XLColor.White;

                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                    }

                    this.Text = titleGoc;
                    logChiTiet.AppendLine($"\n--- KẾT THÚC ---");
                    logChiTiet.AppendLine($"Thành công: {soDongThanhCong} | Thất bại: {soDongThatBai}");

                    HienThiLogKetQua("BÁO CÁO XUẤT EXCEL PHÒNG", logChiTiet.ToString());
                }
                catch (Exception ex)
                {
                    this.Text = titleGoc;
                    MessageBox.Show("Lỗi tạo file Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (!txtTenPhong.Enabled)
            {
                txtTenPhong.Enabled = true;
                txtTrangThai.Enabled = true;
                cboKhuVuc.Enabled = true;
                cboLoaiPhong.Enabled = true;

                txtTenPhong.Clear();
                txtTrangThai.Clear();
                cboKhuVuc.SelectedIndex = -1;
                cboLoaiPhong.SelectedIndex = -1;

                MessageBox.Show("Các ô nhập liệu đã được mở khóa. Vui lòng nhập thông tin và nhấn Tìm kiếm lần nữa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool coDieuKien = false;
            string tenPhong = txtTenPhong.Text.Trim().ToLower();
            string trangThai = txtTrangThai.Text.Trim().ToLower();
            int khuVucID = -1;
            int loaiPhongID = -1;

            if (tenPhong != "") coDieuKien = true;
            if (trangThai != "") coDieuKien = true;

            if (cboKhuVuc.SelectedValue != null && cboKhuVuc.SelectedIndex >= 0)
            {
                khuVucID = Convert.ToInt32(cboKhuVuc.SelectedValue);
                coDieuKien = true;
            }

            if (cboLoaiPhong.SelectedValue != null && cboLoaiPhong.SelectedIndex >= 0)
            {
                loaiPhongID = Convert.ToInt32(cboLoaiPhong.SelectedValue);
                coDieuKien = true;
            }

            if (!coDieuKien)
            {
                MessageBox.Show("Vui lòng nhập Tên phòng, Trạng thái, hoặc chọn Khu vực/Loại phòng để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<DanhSachPhong> ketQuaTimKiem = new List<DanhSachPhong>();

            foreach (Phong p in context.Phong)
            {
                bool thoaMan = true;

                if (tenPhong != "" && (p.TenPhong == null || !p.TenPhong.ToLower().Contains(tenPhong))) thoaMan = false;
                if (trangThai != "" && (p.TrangThai == null || !p.TrangThai.ToLower().Contains(trangThai))) thoaMan = false;
                if (khuVucID != -1 && p.KhuVucID != khuVucID) thoaMan = false;
                if (loaiPhongID != -1 && p.LoaiPhongID != loaiPhongID) thoaMan = false;

                if (thoaMan)
                {
                    string tenKV = "";
                    foreach (KhuVuc kv in context.KhuVuc)
                    {
                        if (kv.ID == p.KhuVucID)
                        {
                            tenKV = kv.TenKhuVuc;
                            break;
                        }
                    }

                    string tenLP = "";
                    foreach (LoaiPhong lp in context.LoaiPhong)
                    {
                        if (lp.ID == p.LoaiPhongID)
                        {
                            tenLP = lp.TenLoaiPhong;
                            break;
                        }
                    }

                    DanhSachPhong ds = new DanhSachPhong();
                    ds.ID = p.ID;
                    ds.TenPhong = p.TenPhong;
                    ds.KhuVucID = p.KhuVucID;
                    ds.TenKhuVuc = tenKV;
                    ds.LoaiPhongID = p.LoaiPhongID;
                    ds.TenLoaiPhong = tenLP;
                    ds.TrangThai = p.TrangThai;
                    ds.HinhAnh = p.HinhAnh;

                    ketQuaTimKiem.Add(ds);
                }
            }

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = ketQuaTimKiem;
            dgvPhong.DataSource = null;
            dgvPhong.DataSource = bindingSource;

            if (ketQuaTimKiem.Count == 0)
            {
                MessageBox.Show("Không tìm thấy phòng nào khớp với thông tin!", "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                        logChiTiet.AppendLine($"--- BẮT ĐẦU NHẬP DỮ LIỆU PHÒNG ({tongSoDong} dòng) ---");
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
                                    Phong pMoi = new Phong();

                                    string tenPhong = row.Cell(2).Value.ToString().Trim();
                                    if (string.IsNullOrWhiteSpace(tenPhong))
                                        throw new Exception("Tên phòng không được để trống.");

                                    pMoi.TenPhong = tenPhong;

                                    if (int.TryParse(row.Cell(3).Value.ToString(), out int kvID))
                                        pMoi.KhuVucID = kvID;
                                    else
                                        throw new Exception("ID Khu vực không hợp lệ.");

                                    if (int.TryParse(row.Cell(4).Value.ToString(), out int lpID))
                                        pMoi.LoaiPhongID = lpID;
                                    else
                                        throw new Exception("ID Loại phòng không hợp lệ.");

                                    pMoi.TrangThai = row.Cell(5).Value.ToString().Trim();
                                    if (string.IsNullOrEmpty(pMoi.TrangThai)) pMoi.TrangThai = "Trống";

                                    // Nhập tên file ảnh (nếu có)
                                    pMoi.HinhAnh = row.Cell(6).Value.ToString().Trim();

                                    context.Phong.Add(pMoi);
                                    context.SaveChanges();
                                    dbTransaction.Commit();

                                    soDongThanhCong++;
                                    logChiTiet.AppendLine($"[SUCCESS] Dòng {i}: Nhập thành công phòng [{tenPhong}]");
                                }
                                catch (Exception exRow)
                                {
                                    dbTransaction.Rollback();
                                    soDongThatBai++;
                                    logChiTiet.AppendLine($"[ERROR]   Dòng {i}: Thất bại! Lý do: {exRow.Message}");

                                    // Giải phóng các thực thể lỗi khỏi context
                                    var entries = context.ChangeTracker.Entries().Where(entry => entry.State != EntityState.Unchanged).ToList();
                                    foreach (var entry in entries) entry.State = EntityState.Detached;
                                }
                            }
                        }
                    }

                    this.Text = titleGoc;
                    logChiTiet.AppendLine($"\n--- KẾT THÚC ---");
                    logChiTiet.AppendLine($"Thành công: {soDongThanhCong} | Thất bại: {soDongThatBai}");

                    HienThiLogKetQua("BÁO CÁO NHẬP EXCEL PHÒNG", logChiTiet.ToString());
                    LoadData();
                }
                catch (Exception ex)
                {
                    this.Text = titleGoc;
                    MessageBox.Show("Lỗi đọc file Excel: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
