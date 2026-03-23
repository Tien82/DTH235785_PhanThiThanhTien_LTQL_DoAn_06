using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyPhongTroTheoThang.Data;
using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuanLiPhongTroTheoThang.Forms
{
    public partial class frmLichSuThanhToan : Form
    {
        public frmLichSuThanhToan()
        {
            InitializeComponent();
        }

        QLPhongTroTheoThangDbContext context = new QLPhongTroTheoThangDbContext();
        int _maHoaDon;
        int idLichSuDangChon = 0;
        bool isAdd = false;

        public frmLichSuThanhToan(int maHD)
        {
            InitializeComponent();
            _maHoaDon = maHD;
        }

        private void LoadData()
        {
            dataGridView1.DataSource = context.LichSuThanhToan
                .Where(ls => ls.HoaDonID == _maHoaDon)
                .Select(ls => new
                {
                    ls.ID,
                    ls.NgayGiaoDich,
                    ls.SoTien,
                    ls.HinhThuc,
                    ls.GhiChu
                })
                .OrderByDescending(x => x.NgayGiaoDich).ToList();
        }

        private void SetControlState(bool editing)
        {
            if (numSoTienThu != null) numSoTienThu.Enabled = editing;
            if (cboHinhThuc != null) cboHinhThuc.Enabled = editing;
            if (txtGhiChu != null) txtGhiChu.Enabled = editing;

            if (btnThem != null) btnThem.Enabled = !editing;
            if (btnSua != null) btnSua.Enabled = !editing;
            if (btnXoa != null) btnXoa.Enabled = !editing;
            if (btnLuu != null) btnLuu.Enabled = editing;
            if (btnHuyBo != null) btnHuyBo.Enabled = editing;
        }

        private void frmLichSuThanhToan_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;

            // Tự động nạp sẵn 2 hình thức thanh toán phổ biến nếu combobox đang trống
            if (cboHinhThuc.Items.Count == 0)
            {
                cboHinhThuc.Items.Add("Tiền mặt");
                cboHinhThuc.Items.Add("Chuyển khoản");
            }

            SetControlState(false);
            LoadData();
        }

        private void CapNhatTrangThaiHoaDon()
        {
            var hd = context.HoaDon.Find(_maHoaDon);
            if (hd != null)
            {
                decimal tongDaDong = context.LichSuThanhToan.Where(x => x.HoaDonID == _maHoaDon).Sum(x => x.SoTien);
                if (tongDaDong >= hd.TongThanhTien) hd.TrangThaiThanhToan = "Đã thanh toán";
                else if (tongDaDong > 0) hd.TrangThaiThanhToan = "Thanh toán một phần";
                else hd.TrangThaiThanhToan = "Chưa thanh toán";
                context.SaveChanges();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isAdd = true;
            SetControlState(true);
            numSoTienThu.Value = 0;
            txtGhiChu.Clear();
            if (cboHinhThuc.Items.Count > 0) cboHinhThuc.SelectedIndex = 0; // Chọn mặc định dòng đầu tiên
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            isAdd = false;
            SetControlState(true);
            numSoTienThu.Enabled = false; // Không cho sửa số tiền để tránh sai lệch kế toán

            idLichSuDangChon = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
            numSoTienThu.Value = Convert.ToDecimal(dataGridView1.CurrentRow.Cells["SoTien"].Value);
            cboHinhThuc.Text = dataGridView1.CurrentRow.Cells["HinhThuc"].Value?.ToString();
            txtGhiChu.Text = dataGridView1.CurrentRow.Cells["GhiChu"].Value?.ToString();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int idLS = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);

            if (MessageBox.Show("Xóa dòng thanh toán này sẽ làm tăng số nợ của khách. Bạn chắc chứ?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var ls = context.LichSuThanhToan.Find(idLS);
                if (ls != null)
                {
                    context.LichSuThanhToan.Remove(ls);
                    context.SaveChanges();

                    CapNhatTrangThaiHoaDon();
                    LoadData();
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (numSoTienThu.Value <= 0)
            {
                MessageBox.Show("Số tiền phải lớn hơn 0", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isAdd)
            {
                LichSuThanhToan ls = new LichSuThanhToan
                {
                    HoaDonID = _maHoaDon,
                    NgayGiaoDich = DateTime.Now,
                    SoTien = numSoTienThu.Value,
                    HinhThuc = cboHinhThuc.Text, // Lấy giá trị từ Combobox
                    GhiChu = txtGhiChu.Text
                };
                context.LichSuThanhToan.Add(ls);
            }
            else
            {
                var ls = context.LichSuThanhToan.Find(idLichSuDangChon);
                if (ls != null)
                {
                    ls.HinhThuc = cboHinhThuc.Text; // Lấy giá trị từ Combobox
                    ls.GhiChu = txtGhiChu.Text;
                    context.LichSuThanhToan.Update(ls);
                }
            }
            context.SaveChanges();

            CapNhatTrangThaiHoaDon();

            SetControlState(false);
            LoadData();
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            SetControlState(false);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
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

                        logChiTiet.AppendLine($"--- BẮT ĐẦU NHẬP LỊCH SỬ THANH TOÁN ({tongSoDong} dòng) ---");
                        logChiTiet.AppendLine($"Hóa đơn ID: {_maHoaDon}");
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
                                    LichSuThanhToan lsMoi = new LichSuThanhToan();
                                    lsMoi.HoaDonID = _maHoaDon;

                                    // Đọc và ép kiểu dữ liệu
                                    lsMoi.NgayGiaoDich = row.Cell(2).GetDateTime();
                                    lsMoi.SoTien = row.Cell(3).GetValue<decimal>();
                                    lsMoi.HinhThuc = row.Cell(4).Value.ToString().Trim();
                                    lsMoi.GhiChu = row.Cell(5).Value.ToString().Trim();

                                    if (lsMoi.SoTien <= 0)
                                        throw new Exception("Số tiền thanh toán phải lớn hơn 0.");

                                    context.LichSuThanhToan.Add(lsMoi);
                                    context.SaveChanges();
                                    dbTransaction.Commit();

                                    soDongThanhCong++;
                                    logChiTiet.AppendLine($"[SUCCESS] Dòng {i}: Thu {lsMoi.SoTien:N0}đ thành công.");
                                }
                                catch (Exception exRow)
                                {
                                    dbTransaction.Rollback();
                                    soDongThatBai++;
                                    logChiTiet.AppendLine($"[ERROR]   Dòng {i}: {exRow.Message}");

                                    var entries = context.ChangeTracker.Entries().Where(entry => entry.State != EntityState.Unchanged).ToList();
                                    foreach (var entry in entries) entry.State = EntityState.Detached;
                                }
                            }
                        }
                    }

                    this.Text = titleGoc;
                    logChiTiet.AppendLine($"\n--- KẾT THÚC ---");
                    logChiTiet.AppendLine($"Thành công: {soDongThanhCong} | Thất bại: {soDongThatBai}");

                    CapNhatTrangThaiHoaDon();

                    HienThiLogKetQua("BÁO CÁO NHẬP THANH TOÁN CHI TIẾT", logChiTiet.ToString());
                    LoadData();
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
            if (dataGridView1.Rows.Count == 0 || (dataGridView1.Rows.Count == 1 && dataGridView1.Rows[0].IsNewRow))
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                FileName = $"ThanhToan_HD{_maHoaDon}_{DateTime.Now:dd_MM_yyyy}.xlsx"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                int soDongThanhCong = 0;
                string titleGoc = this.Text;

                try
                {
                    DataTable table = new DataTable();
                    table.Columns.Add("ID", typeof(int));
                    table.Columns.Add("Ngày giao dịch", typeof(DateTime));
                    table.Columns.Add("Số tiền", typeof(decimal));
                    table.Columns.Add("Hình thức", typeof(string));
                    table.Columns.Add("Ghi chú", typeof(string));

                    // Ưu tiên xuất dòng được chọn, nếu không chọn thì xuất tất cả
                    var rows = dataGridView1.SelectedRows.Count > 0
                               ? dataGridView1.SelectedRows.Cast<DataGridViewRow>()
                               : dataGridView1.Rows.Cast<DataGridViewRow>();

                    int i = 1;
                    int tongSo = rows.Count();

                    foreach (DataGridViewRow row in rows)
                    {
                        if (row.IsNewRow) continue;

                        this.Text = $"Đang xuất dòng {i} / {tongSo}...";
                        Application.DoEvents();

                        table.Rows.Add(
                            row.Cells["ID"].Value,
                            row.Cells["NgayGiaoDich"].Value,
                            row.Cells["SoTien"].Value,
                            row.Cells["HinhThuc"].Value,
                            row.Cells["GhiChu"].Value
                        );
                        soDongThanhCong++;
                        i++;
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "LichSuThanhToan");

                        sheet.Column(2).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
                        sheet.Column(3).Style.NumberFormat.Format = "#,##0";

                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                    }

                    this.Text = titleGoc;
                    MessageBox.Show($"Đã xuất thành công {soDongThanhCong} dòng thanh toán!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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