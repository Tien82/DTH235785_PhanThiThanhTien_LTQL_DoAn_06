using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyPhongTroTheoThang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuanLiPhongTroTheoThang.Forms
{
    public partial class frmKhuVuc : Form
    {
        public frmKhuVuc()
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
            txtMoTa.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtTenLoai.Clear();
            txtMoTa.Clear();
            txtTenLoai.Focus();
        }

        private void frmKhuVuc_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            List<KhuVuc> listLP = context.KhuVuc.ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = listLP;

            txtTenLoai.DataBindings.Clear();
            txtTenLoai.DataBindings.Add("Text", bindingSource, "TenKhuVuc", false, DataSourceUpdateMode.Never);

            txtMoTa.DataBindings.Clear();
            txtMoTa.DataBindings.Add("Text", bindingSource, "MoTa", false, DataSourceUpdateMode.Never);

            dgvKhuVuc.DataSource = bindingSource;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvKhuVuc.CurrentRow == null) return;
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvKhuVuc.CurrentRow.Cells["ID"].Value.ToString());
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvKhuVuc.CurrentRow == null) return;
            string ten = txtTenLoai.Text;
            if (MessageBox.Show("Xác nhận xóa " + ten + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvKhuVuc.CurrentRow.Cells["ID"].Value.ToString());
                KhuVuc kv = context.KhuVuc.Find(id);
                if (kv != null)
                {
                    context.KhuVuc.Remove(kv);
                    context.SaveChanges();
                }
                frmKhuVuc_Load(sender, e);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenLoai.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khu vực!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (xuLyThem)
            {
                KhuVuc kv = new KhuVuc();
                kv.TenKhuVuc = txtTenLoai.Text;
                kv.MoTa = txtMoTa.Text;
                context.KhuVuc.Add(kv);
                context.SaveChanges();
            }
            else
            {
                KhuVuc kv = context.KhuVuc.Find(id);
                if (kv != null)
                {
                    kv.TenKhuVuc = txtTenLoai.Text;
                    kv.MoTa = txtMoTa.Text;
                    context.KhuVuc.Update(kv);
                    context.SaveChanges();
                }
            }
            frmKhuVuc_Load(sender, e);
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmKhuVuc_Load(sender, e);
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
            string tenKhuVuc = txtTenLoai.Text.Trim().ToLower();
            string moTa = txtMoTa.Text.Trim().ToLower();

            if (tenKhuVuc != "") coDieuKien = true;
            if (moTa != "") coDieuKien = true;

            if (!coDieuKien)
            {
                MessageBox.Show("Vui lòng nhập Tên khu vực hoặc Mô tả để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<KhuVuc> ketQuaTimKiem = new List<KhuVuc>();

            foreach (KhuVuc kv in context.KhuVuc)
            {
                bool thoaMan = true;

                if (tenKhuVuc != "" && (kv.TenKhuVuc == null || !kv.TenKhuVuc.ToLower().Contains(tenKhuVuc))) thoaMan = false;
                if (moTa != "" && (kv.MoTa == null || !kv.MoTa.ToLower().Contains(moTa))) thoaMan = false;

                if (thoaMan)
                {
                    ketQuaTimKiem.Add(kv);
                }
            }

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = ketQuaTimKiem;
            dgvKhuVuc.DataSource = bindingSource;

            if (ketQuaTimKiem.Count == 0)
            {
                MessageBox.Show("Không tìm thấy khu vực nào khớp với thông tin!", "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                        logChiTiet.AppendLine($"--- BẮT ĐẦU NHẬP DỮ LIỆU KHU VỰC ({tongSoDong} dòng) ---");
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
                                    string tenKV = row.Cell(2).Value.ToString().Trim();
                                    string moTa = row.Cell(3).Value.ToString().Trim();

                                    if (string.IsNullOrWhiteSpace(tenKV))
                                        throw new Exception("Tên khu vực không được để trống.");

                                    KhuVuc kvMoi = new KhuVuc
                                    {
                                        TenKhuVuc = tenKV,
                                        MoTa = moTa
                                    };

                                    context.KhuVuc.Add(kvMoi);
                                    context.SaveChanges();
                                    dbTransaction.Commit();

                                    soDongThanhCong++;
                                    logChiTiet.AppendLine($"[SUCCESS] Dòng {i}: Nhập thành công khu vực [{tenKV}]");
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

                    HienThiLogKetQua("BÁO CÁO NHẬP EXCEL KHU VỰC", logChiTiet.ToString());
                    frmKhuVuc_Load(sender, e);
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
            if (dgvKhuVuc.Rows.Count == 0 || (dgvKhuVuc.Rows.Count == 1 && dgvKhuVuc.Rows[0].IsNewRow))
            {
                MessageBox.Show("Không có dữ liệu trên lưới để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                FileName = "DanhSachKhuVuc_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                int soDongThanhCong = 0, soDongThatBai = 0;
                int tongSoDong = dgvKhuVuc.Rows.Count;
                StringBuilder logChiTiet = new StringBuilder();
                string titleGoc = this.Text;

                try
                {
                    logChiTiet.AppendLine($"--- BẮT ĐẦU XUẤT DỮ LIỆU KHU VỰC ---");

                    DataTable table = new DataTable();
                    table.Columns.Add("ID", typeof(int));
                    table.Columns.Add("Tên khu vực", typeof(string));
                    table.Columns.Add("Mô tả", typeof(string));

                    int i = 1;
                    // Duyệt qua tất cả các dòng (hoặc SelectedRows nếu bạn muốn chỉ xuất dòng chọn)
                    var rows = dgvKhuVuc.SelectedRows.Count > 0
                               ? dgvKhuVuc.SelectedRows.Cast<DataGridViewRow>()
                               : dgvKhuVuc.Rows.Cast<DataGridViewRow>();

                    foreach (DataGridViewRow row in rows)
                    {
                        if (row.IsNewRow) continue;

                        string ten = row.Cells["TenKhuVuc"].Value?.ToString() ?? "Không xác định";

                        this.Text = $"Đang xuất dữ liệu {i} / {tongSoDong} ...";
                        Application.DoEvents();

                        try
                        {
                            table.Rows.Add(
                                row.Cells["ID"].Value,
                                row.Cells["TenKhuVuc"].Value,
                                row.Cells["MoTa"].Value
                            );
                            soDongThanhCong++;
                            logChiTiet.AppendLine($"[SUCCESS] Dòng {i}: Xuất thành công khu vực [{ten}]");
                        }
                        catch (Exception exRow)
                        {
                            soDongThatBai++;
                            logChiTiet.AppendLine($"[ERROR]   Dòng {i}: Lỗi xuất khu vực [{ten}] - {exRow.Message}");
                        }
                        i++;
                    }
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "KhuVuc");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                    }

                    this.Text = titleGoc;
                    logChiTiet.AppendLine($"\n--- KẾT THÚC ---");
                    logChiTiet.AppendLine($"Đã lưu File tại: {saveFileDialog.FileName}");
                    logChiTiet.AppendLine($"Thành công: {soDongThanhCong} | Thất bại: {soDongThatBai}");

                    HienThiLogKetQua("BÁO CÁO XUẤT EXCEL KHU VỰC", logChiTiet.ToString());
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
