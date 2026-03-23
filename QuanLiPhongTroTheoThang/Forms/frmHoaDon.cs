using ClosedXML.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using QuanLyPhongTroTheoThang.Data;
using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuanLiPhongTroTheoThang.Forms
{
    public partial class frmHoaDon : Form
    {
        public frmHoaDon()
        {
            InitializeComponent();
        }

        QLPhongTroTheoThangDbContext context = new QLPhongTroTheoThangDbContext();

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            dgvHoaDon.AutoGenerateColumns = false;
            dtpThangNam.Format = DateTimePickerFormat.Custom;
            dtpThangNam.CustomFormat = "MM/yyyy";
            dtpThangNam.ShowUpDown = true;
            dtpThangNam.Value = DateTime.Now;

            LoadDuLieuLenLuoi();
        }
        private void dtpThangNam_ValueChanged(object sender, EventArgs e)
        {
            int thang = dtpThangNam.Value.Month;
            int nam = dtpThangNam.Value.Year;
            LoadDuLieuLenLuoi();
        }
        private void LoadDuLieuLenLuoi()
        {
            try
            {
                dgvHoaDon.AutoGenerateColumns = false;
                int thang = dtpThangNam.Value.Month;
                int nam = dtpThangNam.Value.Year;

                var listHoaDon = context.HoaDon
                    .Include(h => h.Phong)
                    .Where(h => h.NgayLap.Month == thang && h.NgayLap.Year == nam)
                    .Select(h => new
                    {
                        h.ID,
                        TenPhong = h.Phong.TenPhong,
                        NguoiThue = context.NguoiThue
                                    .Where(nt => nt.PhongID == h.PhongID)
                                    .Select(nt => nt.HoVaTen)
                                    .FirstOrDefault() ?? "Trống",
                        h.NgayLap,
                        h.HanDong,
                        h.TongThanhTien,
                        h.TrangThaiThanhToan 
                    }).ToList();

                dgvHoaDon.DataSource = listHoaDon;
                foreach (DataGridViewRow row in dgvHoaDon.Rows)
                {
                    row.Cells["XemChiTiet"].Value = "Xem chi tiết";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void MoChiTietHoaDon(int hoaDonId)
        {
            using (frmChiTietHoaDon fChiTiet = new frmChiTietHoaDon(hoaDonId))
            {
                fChiTiet.ShowDialog();
            }
            LoadDuLieuLenLuoi();
        }

        private void dgvHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int idHoaDon = Convert.ToInt32(dgvHoaDon.Rows[e.RowIndex].Cells["ID"].Value);

            if (dgvHoaDon.Columns[e.ColumnIndex].Name == "colTrangThai")
            {
                using (frmLichSuThanhToan fLichSu = new frmLichSuThanhToan(idHoaDon))
                {
                    fLichSu.ShowDialog();
                }
                LoadDuLieuLenLuoi(); 
            }

            if (dgvHoaDon.Columns[e.ColumnIndex].Name == "XemChiTiet")
            {
                using (frmChiTietHoaDon fChiTiet = new frmChiTietHoaDon(idHoaDon))
                {
                    fChiTiet.ShowDialog();
                }
                LoadDuLieuLenLuoi();
            }
        }

        private void btnLapHoadon_Click(object sender, EventArgs e)
        {
            using (frmChiTietHoaDon fChiTiet = new frmChiTietHoaDon())
            {
                fChiTiet.ShowDialog();
            }
            LoadDuLieuLenLuoi();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn trên lưới để xem chi tiết!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvHoaDon.CurrentRow.Cells["ID"].Value);
            MoChiTietHoaDon(id);
        }

        private void btnXemLichSu_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để xem lịch sử thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maHD = Convert.ToInt32(dgvHoaDon.CurrentRow.Cells["ID"].Value);

            using (frmLichSuThanhToan fLichSu = new frmLichSuThanhToan(maHD))
            {
                fLichSu.ShowDialog();
            }
            LoadDuLieuLenLuoi();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvHoaDon.CurrentRow.Cells["ID"].Value);
            HoaDon hd = context.HoaDon.Find(id);

            if (hd != null)
            {
                bool coLichSu = context.LichSuThanhToan.Any(ls => ls.HoaDonID == id);
                if (coLichSu || hd.TrangThaiThanhToan == "Đã thanh toán" || hd.TrangThaiThanhToan == "Thanh toán một phần")
                {
                    MessageBox.Show("TỪ CHỐI XÓA: Hóa đơn này đã có lịch sử đóng tiền. Việc xóa sẽ gây sai lệch sổ sách kế toán!", "Cảnh báo bảo mật", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }

                if (MessageBox.Show("Bạn có chắc chắn muốn xóa hóa đơn này? Mọi chi tiết dịch vụ của hóa đơn cũng sẽ bị xóa vĩnh viễn.", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        var chiTietCuaHoaDon = context.ChiTietHoaDon.Where(ct => ct.HoaDonID == id).ToList();
                        if (chiTietCuaHoaDon.Any())
                        {
                            context.ChiTietHoaDon.RemoveRange(chiTietCuaHoaDon);
                        }

                        context.HoaDon.Remove(hd);
                        context.SaveChanges();

                        MessageBox.Show("Xóa hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDuLieuLenLuoi();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Xóa thất bại do lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.Rows.Count == 0 || (dgvHoaDon.Rows.Count == 1 && dgvHoaDon.Rows[0].IsNewRow))
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                FileName = $"BaoCaoHoaDon_{dtpThangNam.Value:MM_yyyy}.xlsx"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                int soDongThanhCong = 0;
                string titleGoc = this.Text;
                StringBuilder logChiTiet = new StringBuilder();

                try
                {
                    // Tạo 2 bảng dữ liệu để chứa 2 Sheet
                    DataTable tbHoaDon = new DataTable();
                    tbHoaDon.Columns.Add("Mã HĐ", typeof(int));
                    tbHoaDon.Columns.Add("Phòng", typeof(string));
                    tbHoaDon.Columns.Add("Ngày Lập", typeof(DateTime));
                    tbHoaDon.Columns.Add("Hạn Đóng", typeof(DateTime));
                    tbHoaDon.Columns.Add("Tổng Tiền", typeof(decimal));
                    tbHoaDon.Columns.Add("Trạng Thái", typeof(string));

                    DataTable tbChiTiet = new DataTable();
                    tbChiTiet.Columns.Add("Mã HĐ", typeof(int));
                    tbChiTiet.Columns.Add("Tên Dịch Vụ", typeof(string));
                    tbChiTiet.Columns.Add("Chỉ Số Cũ", typeof(int));
                    tbChiTiet.Columns.Add("Chỉ Số Mới", typeof(int));
                    tbChiTiet.Columns.Add("Sử Dụng", typeof(double));
                    tbChiTiet.Columns.Add("Thành Tiền", typeof(decimal));

                    // Ưu tiên dòng chọn, nếu không chọn thì xuất tất cả tháng đang xem
                    var rows = dgvHoaDon.SelectedRows.Count > 0
                               ? dgvHoaDon.SelectedRows.Cast<DataGridViewRow>()
                               : dgvHoaDon.Rows.Cast<DataGridViewRow>();

                    int i = 1;
                    foreach (DataGridViewRow row in rows)
                    {
                        if (row.IsNewRow) continue;
                        this.Text = $"Đang xuất dữ liệu {i}...";
                        Application.DoEvents();

                        int hdID = Convert.ToInt32(row.Cells["ID"].Value);
                        var hd = context.HoaDon.Include(h => h.Phong).FirstOrDefault(x => x.ID == hdID);

                        if (hd != null)
                        {
                            // Thêm vào bảng Hóa đơn
                            tbHoaDon.Rows.Add(hd.ID, hd.Phong.TenPhong, hd.NgayLap, hd.HanDong, hd.TongThanhTien, hd.TrangThaiThanhToan);

                            // Lấy chi tiết dịch vụ của hóa đơn này để thêm vào bảng Chi tiết
                            var chiTiets = context.ChiTietHoaDon.Include(c => c.DichVu).Where(c => c.HoaDonID == hdID).ToList();
                            foreach (var ct in chiTiets)
                            {
                                tbChiTiet.Rows.Add(ct.HoaDonID, ct.DichVu.TenDichVu, ct.SoLuongCu, ct.SoLuongMoi, ct.SoLuongSuDung, ct.ThanhTien);
                            }
                            soDongThanhCong++;
                        }
                        i++;
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var ws1 = wb.Worksheets.Add(tbHoaDon, "HoaDon");
                        var ws2 = wb.Worksheets.Add(tbChiTiet, "HoaDon_ChiTiet");

                        // Định dạng tiền tệ cho dễ nhìn
                        ws1.Column(5).Style.NumberFormat.Format = "#,##0";
                        ws2.Column(6).Style.NumberFormat.Format = "#,##0";

                        ws1.Columns().AdjustToContents();
                        ws2.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                    }

                    this.Text = titleGoc;
                    MessageBox.Show($"Đã xuất thành công {soDongThanhCong} hóa đơn kèm chi tiết dịch vụ!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    this.Text = titleGoc;
                    MessageBox.Show("Lỗi tạo file Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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

                        logChiTiet.AppendLine($"--- BẮT ĐẦU NHẬP HÓA ĐƠN ({tongSoDong} dòng) ---");
                        logChiTiet.AppendLine($"Thời gian: {DateTime.Now}\n");

                        for (int i = dongBatDau; i <= lastRow; i++)
                        {
                            IXLRow row = worksheet.Row(i);
                            if (row.IsEmpty()) continue;

                            this.Text = $"Đang xử lý dòng {i - dongBatDau + 1} / {tongSoDong} ...";
                            Application.DoEvents();

                            using (var dbTransaction = context.Database.BeginTransaction())
                            {
                                try
                                {
                                    HoaDon hdMoi = new HoaDon();

                                    if (int.TryParse(row.Cell(2).Value.ToString(), out int pID)) hdMoi.PhongID = pID;
                                    else throw new Exception("ID Phòng không hợp lệ.");

                                    hdMoi.NgayLap = row.Cell(3).GetDateTime();
                                    hdMoi.HanDong = row.Cell(4).GetDateTime();
                                    hdMoi.TongThanhTien = row.Cell(5).GetValue<decimal>();
                                    hdMoi.TrangThaiThanhToan = row.Cell(6).Value.ToString().Trim();

                                    if (string.IsNullOrEmpty(hdMoi.TrangThaiThanhToan))
                                        hdMoi.TrangThaiThanhToan = "Chưa thanh toán";

                                    context.HoaDon.Add(hdMoi);
                                    context.SaveChanges();
                                    dbTransaction.Commit();

                                    soDongThanhCong++;
                                    logChiTiet.AppendLine($"[SUCCESS] Dòng {i}: Nhập hóa đơn Phòng ID {hdMoi.PhongID} thành công.");
                                }
                                catch (Exception exRow)
                                {
                                    dbTransaction.Rollback();
                                    soDongThatBai++;
                                    logChiTiet.AppendLine($"[ERROR]   Dòng {i}: {exRow.Message}");

                                    // Làm sạch context để không bị lỗi các dòng sau
                                    var entries = context.ChangeTracker.Entries().Where(e => e.State != EntityState.Unchanged).ToList();
                                    foreach (var entry in entries) entry.State = EntityState.Detached;
                                }
                            }
                        }
                    }

                    this.Text = titleGoc;
                    logChiTiet.AppendLine($"\n--- KẾT THÚC ---");
                    logChiTiet.AppendLine($"Thành công: {soDongThanhCong} | Thất bại: {soDongThatBai}");

                    HienThiLogKetQua("BÁO CÁO NHẬP EXCEL HÓA ĐƠN", logChiTiet.ToString());
                    LoadDuLieuLenLuoi();
                }
                catch (Exception ex)
                {
                    this.Text = titleGoc;
                    MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}