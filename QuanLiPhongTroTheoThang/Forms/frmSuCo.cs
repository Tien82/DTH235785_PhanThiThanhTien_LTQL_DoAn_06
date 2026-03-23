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
    public partial class frmSuCo : Form
    {
        public frmSuCo()
        {
            InitializeComponent();
        }
        QLPhongTroTheoThangDbContext context = new QLPhongTroTheoThangDbContext();
        int idSuCo = 0;
        bool isAdding = false;

        private void LoadDanhSachSuCo()
        {
            var list = context.SuCo.Select(s => new
            {
                ID = s.ID,
                TenPhong = s.Phong.TenPhong,
                TenNguoiThue = s.NguoiThue.HoVaTen,
                TieuDe = s.TieuDe,
                NgayBao = s.NgayBao,
                TrangThai = s.TrangThai,
                ChiPhi = s.ChiPhiSuaChua,
                PhongID = s.PhongID,
                NguoiThueID = s.NguoiThueID
            }).ToList();
            dgvSuCo.DataSource = list;
        }

        private void BatTatChucNang(bool isEditing)
        {
            cboPhong.Enabled = isEditing;
            cboNguoiThue.Enabled = isEditing;
            txtTieuDe.Enabled = isEditing;
            txtMoTa.Enabled = isEditing;
            dtpNgayBao.Enabled = isEditing;
            cboTrangThai.Enabled = isEditing;
            numChiPhi.Enabled = isEditing;

            btnThem.Enabled = !isEditing;
            btnSua.Enabled = !isEditing;
            btnXoa.Enabled = !isEditing;
            btnLuu.Enabled = isEditing;
            btnHuyBo.Enabled = isEditing;
            dgvSuCo.Enabled = !isEditing;
        }
        private void frmSuCo_Load(object sender, EventArgs e)
        {
            dgvSuCo.AutoGenerateColumns = false;

            // Load danh sách Phòng
            cboPhong.DataSource = context.Phong.ToList();
            cboPhong.DisplayMember = "TenPhong";
            cboPhong.ValueMember = "ID";

            // Load danh sách Người thuê
            cboNguoiThue.DataSource = context.NguoiThue.ToList();
            cboNguoiThue.DisplayMember = "HoVaTen";
            cboNguoiThue.ValueMember = "ID";

            cboTrangThai.SelectedIndex = 0;
            LoadDanhSachSuCo();
            BatTatChucNang(false);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isAdding = true;
            BatTatChucNang(true);
            txtTieuDe.Clear();
            txtMoTa.Clear();
            numChiPhi.Value = 0;
            dtpNgayBao.Value = DateTime.Now;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idSuCo == 0) return;
            isAdding = false;
            BatTatChucNang(true);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idSuCo == 0) return;
            if (MessageBox.Show("Xóa sự cố này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var sc = context.SuCo.Find(idSuCo);
                context.SuCo.Remove(sc);
                context.SaveChanges();
                LoadDanhSachSuCo();
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTieuDe.Text))
            {
                MessageBox.Show("Vui lòng nhập tiêu đề sự cố!");
                return;
            }

            try
            {
                if (isAdding)
                {
                    SuCo sc = new SuCo
                    {
                        PhongID = (int)cboPhong.SelectedValue,
                        NguoiThueID = (int)cboNguoiThue.SelectedValue,
                        TieuDe = txtTieuDe.Text.Trim(),
                        MoTa = txtMoTa.Text.Trim(),
                        NgayBao = dtpNgayBao.Value,
                        TrangThai = cboTrangThai.Text,
                        ChiPhiSuaChua = numChiPhi.Value
                    };
                    context.SuCo.Add(sc);
                }
                else
                {
                    var sc = context.SuCo.Find(idSuCo);
                    if (sc != null)
                    {
                        sc.PhongID = (int)cboPhong.SelectedValue;
                        sc.NguoiThueID = (int)cboNguoiThue.SelectedValue;
                        sc.TieuDe = txtTieuDe.Text.Trim();
                        sc.MoTa = txtMoTa.Text.Trim();
                        sc.TrangThai = cboTrangThai.Text;
                        sc.ChiPhiSuaChua = numChiPhi.Value;
                        sc.NgayBao = dtpNgayBao.Value;
                    }
                }
                context.SaveChanges();
                LoadDanhSachSuCo();
                BatTatChucNang(false);
                MessageBox.Show("Lưu thông tin sự cố thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            if (dgvSuCo.Rows.Count > 0) dgvSuCo_CellClick(null, new DataGridViewCellEventArgs(0, 0));
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult traloi = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (traloi == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void dgvSuCo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvSuCo.Rows[e.RowIndex].Cells["ID"].Value != null)
            {
                idSuCo = Convert.ToInt32(dgvSuCo.Rows[e.RowIndex].Cells["ID"].Value);
                var sc = context.SuCo.Find(idSuCo);
                if (sc != null)
                {
                    cboPhong.SelectedValue = sc.PhongID;
                    cboNguoiThue.SelectedValue = sc.NguoiThueID;
                    txtTieuDe.Text = sc.TieuDe;
                    txtMoTa.Text = sc.MoTa;
                    dtpNgayBao.Value = sc.NgayBao;
                    cboTrangThai.Text = sc.TrangThai;
                    numChiPhi.Value = sc.ChiPhiSuaChua;
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            bool coDieuKien = false;
            string tieuDe = txtTieuDe.Text.Trim().ToLower();
            int phongID = -1;

            if (cboPhong.SelectedValue != null && cboPhong.SelectedIndex >= 0)
            {
                phongID = Convert.ToInt32(cboPhong.SelectedValue);
                coDieuKien = true;
            }

            if (tieuDe != "") coDieuKien = true;

            if (!coDieuKien)
            {
                MessageBox.Show("Vui lòng nhập Tiêu đề hoặc chọn Phòng để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("TenPhong", typeof(string));
            dt.Columns.Add("TenNguoiThue", typeof(string));
            dt.Columns.Add("TieuDe", typeof(string));
            dt.Columns.Add("NgayBao", typeof(DateTime));
            dt.Columns.Add("TrangThai", typeof(string));
            dt.Columns.Add("ChiPhi", typeof(decimal));
            dt.Columns.Add("PhongID", typeof(int));
            dt.Columns.Add("NguoiThueID", typeof(int));

            foreach (SuCo sc in context.SuCo)
            {
                bool thoaMan = true;

                if (tieuDe != "" && (sc.TieuDe == null || !sc.TieuDe.ToLower().Contains(tieuDe))) thoaMan = false;
                if (phongID != -1 && sc.PhongID != phongID) thoaMan = false;

                if (thoaMan)
                {
                    string tenPhong = "";
                    foreach (Phong p in context.Phong)
                    {
                        if (p.ID == sc.PhongID)
                        {
                            tenPhong = p.TenPhong;
                            break;
                        }
                    }

                    string tenNguoiThue = "";
                    foreach (NguoiThue nt in context.NguoiThue)
                    {
                        if (nt.ID == sc.NguoiThueID)
                        {
                            tenNguoiThue = nt.HoVaTen;
                            break;
                        }
                    }

                    dt.Rows.Add(sc.ID, tenPhong, tenNguoiThue, sc.TieuDe, sc.NgayBao, sc.TrangThai, sc.ChiPhiSuaChua, sc.PhongID, sc.NguoiThueID);
                }
            }

            dgvSuCo.DataSource = dt;

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy sự cố nào khớp với thông tin!", "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                        logChiTiet.AppendLine($"--- BẮT ĐẦU NHẬP DỮ LIỆU SỰ CỐ ({tongSoDong} dòng) ---");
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
                                    SuCo scMoi = new SuCo();

                                    if (int.TryParse(row.Cell(2).Value.ToString(), out int pID)) scMoi.PhongID = pID;
                                    else throw new Exception("ID Phòng không hợp lệ.");

                                    if (int.TryParse(row.Cell(3).Value.ToString(), out int ntID)) scMoi.NguoiThueID = ntID;
                                    else throw new Exception("ID Người thuê không hợp lệ.");

                                    scMoi.TieuDe = row.Cell(4).Value.ToString().Trim();
                                    if (string.IsNullOrWhiteSpace(scMoi.TieuDe)) throw new Exception("Tiêu đề không được để trống.");

                                    scMoi.MoTa = row.Cell(5).Value.ToString().Trim();

                                    if (DateTime.TryParse(row.Cell(6).Value.ToString(), out DateTime ngayBao)) scMoi.NgayBao = ngayBao;
                                    else scMoi.NgayBao = DateTime.Now;

                                    scMoi.TrangThai = row.Cell(7).Value.ToString().Trim();
                                    if (string.IsNullOrEmpty(scMoi.TrangThai)) scMoi.TrangThai = "Chưa xử lý";

                                    if (decimal.TryParse(row.Cell(8).Value.ToString(), out decimal cp)) scMoi.ChiPhiSuaChua = cp;
                                    else scMoi.ChiPhiSuaChua = 0;

                                    context.SuCo.Add(scMoi);
                                    context.SaveChanges();
                                    dbTransaction.Commit();

                                    soDongThanhCong++;
                                    logChiTiet.AppendLine($"[SUCCESS] Dòng {i}: Nhập thành công sự cố [{scMoi.TieuDe}]");
                                }
                                catch (Exception exRow)
                                {
                                    dbTransaction.Rollback();
                                    soDongThatBai++;
                                    logChiTiet.AppendLine($"[ERROR]   Dòng {i}: Thất bại! Lý do: {exRow.Message}");

                                    var entries = context.ChangeTracker.Entries().Where(entry => entry.State != EntityState.Unchanged).ToList();
                                    foreach (var entry in entries) entry.State = EntityState.Detached;
                                }
                            }
                        }
                    }

                    this.Text = titleGoc;
                    logChiTiet.AppendLine($"\n--- KẾT THÚC ---");
                    logChiTiet.AppendLine($"Thành công: {soDongThanhCong} | Thất bại: {soDongThatBai}");

                    HienThiLogKetQua("BÁO CÁO NHẬP EXCEL SỰ CỐ", logChiTiet.ToString());
                    LoadDanhSachSuCo();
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
            if (dgvSuCo.Rows.Count == 0 || (dgvSuCo.Rows.Count == 1 && dgvSuCo.Rows[0].IsNewRow))
            {
                MessageBox.Show("Không có dữ liệu trên lưới để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                FileName = "DanhSachSuCo_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                int soDongThanhCong = 0, soDongThatBai = 0;
                int tongSoDong = dgvSuCo.Rows.Count;
                StringBuilder logChiTiet = new StringBuilder();
                string titleGoc = this.Text;

                try
                {
                    logChiTiet.AppendLine($"--- BẮT ĐẦU XUẤT DỮ LIỆU SỰ CỐ ---");

                    DataTable table = new DataTable();
                    table.Columns.Add("ID", typeof(int));
                    table.Columns.Add("Phòng", typeof(string));
                    table.Columns.Add("Người thuê", typeof(string));
                    table.Columns.Add("Tiêu đề", typeof(string));
                    table.Columns.Add("Ngày báo", typeof(DateTime));
                    table.Columns.Add("Trạng thái", typeof(string));
                    table.Columns.Add("Chi phí sửa chữa", typeof(decimal));

                    // Ưu tiên dòng được chọn, nếu không chọn thì xuất tất cả hiển thị trên lưới
                    var rows = dgvSuCo.SelectedRows.Count > 0
                               ? dgvSuCo.SelectedRows.Cast<DataGridViewRow>()
                               : dgvSuCo.Rows.Cast<DataGridViewRow>();

                    int i = 1;
                    foreach (DataGridViewRow row in rows)
                    {
                        if (row.IsNewRow) continue;

                        string tieuDe = row.Cells["TieuDe"].Value?.ToString() ?? "Không tiêu đề";
                        this.Text = $"Đang xuất dữ liệu {i}...";
                        Application.DoEvents();

                        try
                        {
                            // Lấy lại đối tượng từ context để đảm bảo dữ liệu đầy đủ
                            int idSC = Convert.ToInt32(row.Cells["ID"].Value);
                            var sc = context.SuCo.Find(idSC);

                            if (sc != null)
                            {
                                table.Rows.Add(
                                    sc.ID,
                                    sc.Phong?.TenPhong ?? "N/A",
                                    sc.NguoiThue?.HoVaTen ?? "N/A",
                                    sc.TieuDe,
                                    sc.NgayBao,
                                    sc.TrangThai,
                                    sc.ChiPhiSuaChua
                                );
                                soDongThanhCong++;
                            }
                        }
                        catch (Exception exRow)
                        {
                            soDongThatBai++;
                            logChiTiet.AppendLine($"[ERROR] Dòng {i}: Lỗi xuất dữ liệu [{tieuDe}] - {exRow.Message}");
                        }
                        i++;
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "SuCo");

                        // Định dạng tiêu đề và cột tiền
                        var header = sheet.Row(1);
                        header.Style.Font.Bold = true;
                        header.Style.Fill.BackgroundColor = XLColor.Orange;
                        sheet.Column(7).Style.NumberFormat.Format = "#,##0";

                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                    }

                    this.Text = titleGoc;
                    logChiTiet.AppendLine($"\n--- KẾT THÚC ---");
                    logChiTiet.AppendLine($"Thành công: {soDongThanhCong} | Thất bại: {soDongThatBai}");

                    HienThiLogKetQua("BÁO CÁO XUẤT EXCEL SỰ CỐ", logChiTiet.ToString());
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
