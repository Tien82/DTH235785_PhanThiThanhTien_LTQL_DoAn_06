using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyPhongTroTheoThang.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuanLiPhongTroTheoThang.Forms
{
    public partial class frmDichVu : Form
    {
        public frmDichVu()
        {
            InitializeComponent();
        }
        QLPhongTroTheoThangDbContext context = new QLPhongTroTheoThangDbContext();
        int idDichVu = 0;
        bool isAdding = false;

        private void LoadDanhSachDichVu()
        {
            var listDichVu = context.DichVu.Select(dv => new
            {
                ID = dv.ID,
                TenDichVu = dv.TenDichVu,
                DonGia = dv.DonGia,
                DonViTinh = dv.DonViTinh,
                BatBuoc = dv.BatBuoc
            }).ToList();

            dgvDichVu.DataSource = listDichVu;
        }

        private void BatTatChucNang(bool isEditing)
        {
            txtTenDichVu.Enabled = isEditing;
            numDonGia.Enabled = isEditing;
            txtDonViTinh.Enabled = isEditing;

            CheckBox chkBatBuoc = this.Controls.Find("chkBatBuoc", true).FirstOrDefault() as CheckBox;
            if (chkBatBuoc != null) chkBatBuoc.Enabled = isEditing;

            btnThem.Enabled = !isEditing;
            btnSua.Enabled = !isEditing;
            btnXoa.Enabled = !isEditing;
            btnLuu.Enabled = isEditing;
            btnHuyBo.Enabled = isEditing;
            dgvDichVu.Enabled = !isEditing;
        }

        private void frmDichVu_Load(object sender, EventArgs e)
        {
            dgvDichVu.AutoGenerateColumns = false;

            // Cài đặt cho phép nhập số thập phân (tối đa 2 số lẻ)
            numDonGia.DecimalPlaces = 2;

            LoadDanhSachDichVu();
            BatTatChucNang(false);
        }

        private void ClearInputs()
        {
            txtTenDichVu.Clear();
            numDonGia.Value = 0;
            txtDonViTinh.Clear();
            idDichVu = 0;

            CheckBox chkBatBuoc = this.Controls.Find("chkBatBuoc", true).FirstOrDefault() as CheckBox;
            if (chkBatBuoc != null) chkBatBuoc.Checked = false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isAdding = true;
            ClearInputs();
            BatTatChucNang(true);
            txtTenDichVu.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idDichVu == 0)
            {
                MessageBox.Show("Vui lòng chọn một dịch vụ từ danh sách để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            isAdding = false;
            BatTatChucNang(true);
            txtTenDichVu.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idDichVu == 0)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool dangSuDung = context.ChiTietHoaDon.Any(ct => ct.DichVuID == idDichVu);
            if (dangSuDung)
            {
                MessageBox.Show("TỪ CHỐI XÓA: Dịch vụ này đã được sử dụng để tính tiền trong các hóa đơn. Việc xóa sẽ làm sai lệch sổ sách kế toán!", "Bảo vệ dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa dịch vụ này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    DichVu dvXoa = context.DichVu.Find(idDichVu);
                    if (dvXoa != null)
                    {
                        context.DichVu.Remove(dvXoa);
                        context.SaveChanges();
                        MessageBox.Show("Xóa dịch vụ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ClearInputs();
                        LoadDanhSachDichVu();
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
            if (string.IsNullOrWhiteSpace(txtTenDichVu.Text))
            {
                MessageBox.Show("Tên dịch vụ không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDichVu.Focus();
                return;
            }

            bool isBatBuoc = false;
            CheckBox chkBatBuoc = this.Controls.Find("chkBatBuoc", true).FirstOrDefault() as CheckBox;
            if (chkBatBuoc != null) isBatBuoc = chkBatBuoc.Checked;

            try
            {
                if (isAdding)
                {
                    DichVu dvMoi = new DichVu
                    {
                        TenDichVu = txtTenDichVu.Text.Trim(),
                        DonGia = numDonGia.Value, // Lưu chuẩn Decimal
                        DonViTinh = txtDonViTinh.Text.Trim(),
                        BatBuoc = isBatBuoc
                    };
                    context.DichVu.Add(dvMoi);
                    MessageBox.Show("Thêm dịch vụ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    DichVu dvSua = context.DichVu.Find(idDichVu);
                    if (dvSua != null)
                    {
                        dvSua.TenDichVu = txtTenDichVu.Text.Trim();
                        dvSua.DonGia = numDonGia.Value; // Lưu chuẩn Decimal
                        dvSua.DonViTinh = txtDonViTinh.Text.Trim();
                        dvSua.BatBuoc = isBatBuoc;
                        context.DichVu.Update(dvSua);
                        MessageBox.Show("Cập nhật dịch vụ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                context.SaveChanges();
                LoadDanhSachDichVu();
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

            if (dgvDichVu.Rows.Count > 0)
            {
                dgvDichVu_CellClick(null, new DataGridViewCellEventArgs(0, 0));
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

        private void dgvDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idDichVu = Convert.ToInt32(dgvDichVu.Rows[e.RowIndex].Cells["ID"].Value);
                txtTenDichVu.Text = dgvDichVu.Rows[e.RowIndex].Cells["TenDichVu"].Value?.ToString();

                // Đọc chuẩn Decimal lên NumericUpDown
                numDonGia.Value = Convert.ToDecimal(dgvDichVu.Rows[e.RowIndex].Cells["DonGia"].Value);

                txtDonViTinh.Text = dgvDichVu.Rows[e.RowIndex].Cells["DonViTinh"].Value?.ToString();

                CheckBox chkBatBuoc = this.Controls.Find("chkBatBuoc", true).FirstOrDefault() as CheckBox;
                if (chkBatBuoc != null)
                {
                    bool isBatBuoc = false;
                    if (dgvDichVu.Columns.Contains("BatBuoc") && dgvDichVu.Rows[e.RowIndex].Cells["BatBuoc"].Value != null)
                    {
                        bool.TryParse(dgvDichVu.Rows[e.RowIndex].Cells["BatBuoc"].Value.ToString(), out isBatBuoc);
                    }
                    chkBatBuoc.Checked = isBatBuoc;
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            bool coDieuKien = false;
            string tenDV = txtTenDichVu.Text.Trim().ToLower();
            string dvt = txtDonViTinh.Text.Trim().ToLower();
            decimal donGia = numDonGia.Value;

            if (tenDV != "") coDieuKien = true;
            if (dvt != "") coDieuKien = true;
            if (donGia > 0) coDieuKien = true;

            if (!coDieuKien)
            {
                MessageBox.Show("Vui lòng nhập Tên dịch vụ, Đơn vị tính hoặc Đơn giá (lớn hơn 0) để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<DichVu> ketQuaTimKiem = new List<DichVu>();

            foreach (DichVu dv in context.DichVu)
            {
                bool thoaMan = true;

                if (tenDV != "" && !dv.TenDichVu.ToLower().Contains(tenDV)) thoaMan = false;
                if (dvt != "" && !dv.DonViTinh.ToLower().Contains(dvt)) thoaMan = false;
                if (donGia > 0 && dv.DonGia != donGia) thoaMan = false;

                if (thoaMan)
                {
                    ketQuaTimKiem.Add(dv);
                }
            }

            dgvDichVu.DataSource = ketQuaTimKiem;

            if (ketQuaTimKiem.Count == 0)
            {
                MessageBox.Show("Không có dịch vụ nào khớp với tìm kiếm!", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                        logChiTiet.AppendLine($"--- BẮT ĐẦU NHẬP DỮ LIỆU DỊCH VỤ ({tongSoDong} dòng) ---");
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
                                    string tenDV = row.Cell(2).Value.ToString().Trim();
                                    string giaStr = row.Cell(3).Value.ToString();
                                    string dvt = row.Cell(4).Value.ToString().Trim();
                                    string batBuocStr = row.Cell(5).Value.ToString();

                                    if (string.IsNullOrWhiteSpace(tenDV))
                                        throw new Exception("Tên dịch vụ không được để trống.");

                                    if (!decimal.TryParse(giaStr, out decimal donGia))
                                        donGia = 0;

                                    bool.TryParse(batBuocStr, out bool batBuoc);

                                    DichVu dvMoi = new DichVu
                                    {
                                        TenDichVu = tenDV,
                                        DonGia = donGia,
                                        DonViTinh = dvt,
                                        BatBuoc = batBuoc
                                    };

                                    context.DichVu.Add(dvMoi);
                                    context.SaveChanges();
                                    dbTransaction.Commit();

                                    soDongThanhCong++;
                                    logChiTiet.AppendLine($"[SUCCESS] Dòng {i}: Nhập thành công dịch vụ [{tenDV}]");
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

                    HienThiLogKetQua("BÁO CÁO NHẬP EXCEL DỊCH VỤ", logChiTiet.ToString());
                    LoadDanhSachDichVu();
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
            // Kiểm tra toàn bộ lưới thay vì SelectedRows
            if (dgvDichVu.Rows.Count == 0 || (dgvDichVu.Rows.Count == 1 && dgvDichVu.Rows[0].IsNewRow))
            {
                MessageBox.Show("Không có dữ liệu trên lưới để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                FileName = "DanhSachDichVu_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                int soDongThanhCong = 0, soDongThatBai = 0;
                int tongSoDong = dgvDichVu.Rows.Count;
                StringBuilder logChiTiet = new StringBuilder();
                string titleGoc = this.Text;

                try
                {
                    logChiTiet.AppendLine($"--- BẮT ĐẦU XUẤT DỮ LIỆU DỊCH VỤ ---");

                    DataTable table = new DataTable();
                    table.Columns.Add("ID", typeof(int));
                    table.Columns.Add("Tên dịch vụ", typeof(string));
                    table.Columns.Add("Đơn giá", typeof(decimal));
                    table.Columns.Add("Đơn vị tính", typeof(string));
                    table.Columns.Add("Bắt buộc", typeof(bool));

                    int i = 1;
                    foreach (DataGridViewRow row in dgvDichVu.Rows)
                    {
                        if (row.IsNewRow) continue;

                        string ten = row.Cells["TenDichVu"].Value?.ToString() ?? "Không xác định";

                        this.Text = $"Đang xuất dữ liệu {i} / {tongSoDong} ...";
                        Application.DoEvents();

                        try
                        {
                            table.Rows.Add(
                                row.Cells["ID"].Value,
                                row.Cells["TenDichVu"].Value,
                                row.Cells["DonGia"].Value,
                                row.Cells["DonViTinh"].Value,
                                row.Cells["BatBuoc"].Value
                            );
                            soDongThanhCong++;
                            logChiTiet.AppendLine($"[SUCCESS] Dòng {i}: Xuất thành công dịch vụ [{ten}]");
                        }
                        catch (Exception exRow)
                        {
                            soDongThatBai++;
                            logChiTiet.AppendLine($"[ERROR]   Dòng {i}: Lỗi xuất dịch vụ [{ten}] - {exRow.Message}");
                        }
                        i++;
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "DichVu");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                    }

                    this.Text = titleGoc;
                    logChiTiet.AppendLine($"\n--- KẾT THÚC ---");
                    logChiTiet.AppendLine($"Đã lưu File tại: {saveFileDialog.FileName}");
                    logChiTiet.AppendLine($"Thành công: {soDongThanhCong} | Thất bại: {soDongThatBai}");

                    HienThiLogKetQua("BÁO CÁO XUẤT EXCEL DỊCH VỤ", logChiTiet.ToString());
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