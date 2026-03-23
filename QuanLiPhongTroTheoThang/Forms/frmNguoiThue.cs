using ClosedXML.Excel;
using QuanLyPhongTroTheoThang.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Text;

namespace QuanLiPhongTroTheoThang.Forms
{
    public partial class frmNguoiThue : Form
    {
        public frmNguoiThue()
        {
            InitializeComponent();
        }

        QLPhongTroTheoThangDbContext context = new QLPhongTroTheoThangDbContext();
        int id = 0;
        bool isThem = false;

        private void frmNguoiThue_Load(object sender, EventArgs e)
        {
            dgvNguoiThue.AutoGenerateColumns = false;
            radNam.Checked = true;
            BatTatChucNang(false);
            LoadData();
        }

        private void LoadData()
        {
            var danhSach = context.NguoiThue.Select(r => new NguoiThue.DanhSachNguoiThue
            {
                ID = r.ID,
                HoVaTen = r.HoVaTen,
                CCCD = r.CCCD,
                SoDienThoai = r.SoDienThoai,
                QueQuan = r.QueQuan,
                NgheNghiep = r.NgheNghiep,
                GioiTinh = r.GioiTinh
            }).ToList();
            dgvNguoiThue.DataSource = danhSach;
        }

        private void BatTatChucNang(bool isEnabled)
        {
            txtHoVaTen.Enabled = isEnabled;
            txtCCCD.Enabled = isEnabled;
            txtSoDienThoai.Enabled = isEnabled;
            txtQueQuan.Enabled = isEnabled;
            txtNgheNghiep.Enabled = isEnabled;
            radNam.Enabled = isEnabled;
            radNu.Enabled = isEnabled;

            // Bật/tắt 2 ô tài khoản (Giả sử bạn đã thêm txtTenDangNhap và txtMatKhau vào Form)
            if (txtTenDangNhap != null) txtTenDangNhap.Enabled = isEnabled;
            if (txtMatKhau != null) txtMatKhau.Enabled = isEnabled;

            btnLuu.Enabled = isEnabled;
            btnHuyBo.Enabled = isEnabled;
            btnThem.Enabled = !isEnabled;
            btnSua.Enabled = !isEnabled;
            btnXoa.Enabled = !isEnabled;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isThem = true;
            BatTatChucNang(true);
            txtHoVaTen.Clear(); txtCCCD.Clear(); txtSoDienThoai.Clear();
            txtQueQuan.Clear(); txtNgheNghiep.Clear();
            if (txtTenDangNhap != null) txtTenDangNhap.Clear();
            if (txtMatKhau != null) txtMatKhau.Clear();
            txtHoVaTen.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNguoiThue.CurrentRow != null)
            {
                isThem = false;
                BatTatChucNang(true);
                txtHoVaTen.Focus();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNguoiThue.CurrentRow != null)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa người thuê này? Tài khoản đăng nhập của họ cũng sẽ bị xóa theo.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        var nt = context.NguoiThue.Include(n => n.TaiKhoan).FirstOrDefault(x => x.ID == id);
                        if (nt != null)
                        {
                            var hopDongs = context.HopDong.Where(h => h.NguoiThueID == id).ToList();
                            if (hopDongs.Count > 0)
                            {
                                MessageBox.Show("Người thuê này đang có hợp đồng. Không thể xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            var suCos = context.SuCo.Where(s => s.NguoiThueID == id).ToList();
                            context.SuCo.RemoveRange(suCos);

                            // Xóa tài khoản liên kết trước
                            if (nt.TaiKhoan != null) context.TaiKhoan.Remove(nt.TaiKhoan);

                            context.NguoiThue.Remove(nt);
                            context.SaveChanges();
                            LoadData();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text) || string.IsNullOrWhiteSpace(txtCCCD.Text) || string.IsNullOrWhiteSpace(txtSoDienThoai.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin bắt buộc!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dbTransaction = context.Database.BeginTransaction())
            {
                try
                {
                    if (isThem)
                    {
                        // 1. Tạo tài khoản
                        TaiKhoan tk = new TaiKhoan
                        {
                            TenDangNhap = txtTenDangNhap.Text.Trim(),
                            MatKhau = txtMatKhau.Text.Trim(),
                            VaiTro = "KhachThue",
                            TrangThaiHoatDong = true
                        };
                        context.TaiKhoan.Add(tk);
                        context.SaveChanges(); // Lưu để lấy ID

                        // 2. Tạo người thuê
                        NguoiThue nt = new NguoiThue
                        {
                            HoVaTen = txtHoVaTen.Text,
                            CCCD = txtCCCD.Text,
                            SoDienThoai = txtSoDienThoai.Text,
                            QueQuan = txtQueQuan.Text,
                            NgheNghiep = txtNgheNghiep.Text,
                            GioiTinh = radNam.Checked ? "Nam" : "Nữ",
                            TaiKhoanID = tk.ID
                        };
                        context.NguoiThue.Add(nt);
                    }
                    else
                    {
                        var nt = context.NguoiThue.Include(n => n.TaiKhoan).FirstOrDefault(x => x.ID == id);
                        if (nt != null)
                        {
                            nt.HoVaTen = txtHoVaTen.Text; nt.CCCD = txtCCCD.Text;
                            nt.SoDienThoai = txtSoDienThoai.Text; nt.QueQuan = txtQueQuan.Text;
                            nt.NgheNghiep = txtNgheNghiep.Text; nt.GioiTinh = radNam.Checked ? "Nam" : "Nữ";

                            if (nt.TaiKhoan != null)
                            {
                                nt.TaiKhoan.TenDangNhap = txtTenDangNhap.Text.Trim();
                                if (!string.IsNullOrWhiteSpace(txtMatKhau.Text)) nt.TaiKhoan.MatKhau = txtMatKhau.Text.Trim();
                            }
                            context.NguoiThue.Update(nt);
                        }
                    }

                    context.SaveChanges();
                    dbTransaction.Commit();
                    BatTatChucNang(false);
                    LoadData();
                }
                catch (Exception ex)
                {
                    dbTransaction.Rollback();
                    MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            dgvNguoiThue_CellClick(null, null);
        }

        private void dgvNguoiThue_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvNguoiThue.CurrentRow != null)
            {
                id = Convert.ToInt32(dgvNguoiThue.CurrentRow.Cells["colID"].Value);
                txtHoVaTen.Text = dgvNguoiThue.CurrentRow.Cells["HoTenNguoiThue"].Value?.ToString();
                txtCCCD.Text = dgvNguoiThue.CurrentRow.Cells["CCCD"].Value?.ToString();
                txtSoDienThoai.Text = dgvNguoiThue.CurrentRow.Cells["SDT"].Value?.ToString();
                txtQueQuan.Text = dgvNguoiThue.CurrentRow.Cells["QueQuan"].Value?.ToString();
                txtNgheNghiep.Text = dgvNguoiThue.CurrentRow.Cells["NgheNghiep"].Value?.ToString();

                string gioiTinh = dgvNguoiThue.CurrentRow.Cells["GioiTinh"].Value?.ToString();
                if (gioiTinh == "Nam") radNam.Checked = true; else radNu.Checked = true;

                // Lấy ngầm tài khoản hiển thị lên TextBox
                var nt = context.NguoiThue.Include(n => n.TaiKhoan).FirstOrDefault(x => x.ID == id);
                if (nt != null && nt.TaiKhoan != null)
                {
                    if (txtTenDangNhap != null) txtTenDangNhap.Text = nt.TaiKhoan.TenDangNhap;
                    if (txtMatKhau != null) txtMatKhau.Clear(); // Chỉ hiện tên đăng nhập, xóa trắng mật khẩu
                }
            }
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

                        logChiTiet.AppendLine($"--- BẮT ĐẦU NHẬP DỮ LIỆU TỪ EXCEL ({tongSoDong} dòng) ---");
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
                                    string hoTen = row.Cell(2).Value.ToString();
                                    string cccd = row.Cell(3).Value.ToString();
                                    string sdt = row.Cell(4).Value.ToString();

                                    if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(cccd))
                                        throw new Exception("Thiếu thông tin Họ tên hoặc CCCD.");

                                    // Tạo tài khoản
                                    TaiKhoan tkMoi = new TaiKhoan
                                    {
                                        TenDangNhap = sdt,
                                        MatKhau = cccd,
                                        VaiTro = "KhachThue",
                                        TrangThaiHoatDong = true
                                    };
                                    context.TaiKhoan.Add(tkMoi);
                                    context.SaveChanges();

                                    // Tạo người thuê
                                    NguoiThue ntMoi = new NguoiThue
                                    {
                                        HoVaTen = hoTen,
                                        CCCD = cccd,
                                        SoDienThoai = sdt,
                                        QueQuan = row.Cell(5).Value.ToString(),
                                        NgheNghiep = row.Cell(6).Value.ToString(),
                                        GioiTinh = row.Cell(7).Value.ToString(),
                                        TaiKhoanID = tkMoi.ID
                                    };

                                    context.NguoiThue.Add(ntMoi);
                                    context.SaveChanges();
                                    dbTransaction.Commit();

                                    soDongThanhCong++;
                                    // Ghi log dòng thành công
                                    logChiTiet.AppendLine($"[SUCCESS] Dòng {i}: Nhập thành công khách [{hoTen}]");
                                }
                                catch (Exception exRow)
                                {
                                    dbTransaction.Rollback();
                                    soDongThatBai++;
                                    // Ghi log chi tiết lỗi tại sao thất bại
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

                    // Hiển thị Log ra màn hình thay vì MessageBox mặc định
                    HienThiLogKetQua("BÁO CÁO NHẬP EXCEL CHI TIẾT", logChiTiet.ToString());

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
            // Kiểm tra toàn bộ lưới thay vì SelectedRows
            if (dgvNguoiThue.Rows.Count == 0 || (dgvNguoiThue.Rows.Count == 1 && dgvNguoiThue.Rows[0].IsNewRow))
            {
                MessageBox.Show("Không có dữ liệu trên lưới để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog { Filter = "Excel Files|*.xlsx", FileName = "DanhSachNguoiThue_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx" };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                int soDongThanhCong = 0, soDongThatBai = 0;
                int tongSoDong = dgvNguoiThue.Rows.Count;
                StringBuilder logChiTiet = new StringBuilder();
                string titleGoc = this.Text;

                try
                {
                    logChiTiet.AppendLine($"--- BẮT ĐẦU XUẤT DỮ LIỆU ---");

                    DataTable table = new DataTable();
                    table.Columns.Add("ID", typeof(int));
                    table.Columns.Add("HoVaTen", typeof(string));
                    table.Columns.Add("CCCD", typeof(string));
                    table.Columns.Add("SoDienThoai", typeof(string));
                    table.Columns.Add("QueQuan", typeof(string));
                    table.Columns.Add("NgheNghiep", typeof(string));
                    table.Columns.Add("GioiTinh", typeof(string));

                    int i = 1;
                    // Duyệt qua tất cả các dòng (dgvNguoiThue.Rows)
                    foreach (DataGridViewRow row in dgvNguoiThue.Rows)
                    {
                        // Bỏ qua dòng trống cuối cùng của DataGridView
                        if (row.IsNewRow) continue;

                        string ten = row.Cells["HoTenNguoiThue"].Value?.ToString() ?? "Không xác định";

                        this.Text = $"Đang xuất dữ liệu {i} / {tongSoDong} ...";
                        Application.DoEvents();

                        try
                        {
                            table.Rows.Add(
                                row.Cells["colID"].Value,
                                row.Cells["HoTenNguoiThue"].Value,
                                row.Cells["CCCD"].Value,
                                row.Cells["SDT"].Value,
                                row.Cells["QueQuan"].Value,
                                row.Cells["NgheNghiep"].Value,
                                row.Cells["GioiTinh"].Value
                            );
                            soDongThanhCong++;
                            logChiTiet.AppendLine($"[SUCCESS] Dòng {i}: Xuất thành công khách [{ten}]");
                        }
                        catch (Exception exRow)
                        {
                            soDongThatBai++;
                            logChiTiet.AppendLine($"[ERROR]   Dòng {i}: Lỗi xuất khách [{ten}] - {exRow.Message}");
                        }
                        i++;
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "NguoiThue");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                    }

                    this.Text = titleGoc;
                    logChiTiet.AppendLine($"\n--- KẾT THÚC ---");
                    logChiTiet.AppendLine($"Đã lưu File tại: {saveFileDialog.FileName}");
                    logChiTiet.AppendLine($"Thành công: {soDongThanhCong} | Thất bại: {soDongThatBai}");

                    HienThiLogKetQua("BÁO CÁO XUẤT EXCEL CHI TIẾT", logChiTiet.ToString());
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
            DialogResult traloi=MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (traloi == DialogResult.Yes) this.Close();

        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (!txtHoVaTen.Enabled)
            {
                txtHoVaTen.Enabled = true;
                txtCCCD.Enabled = true;
                txtSoDienThoai.Enabled = true;
                txtQueQuan.Enabled = true;
                txtNgheNghiep.Enabled = true;

                txtHoVaTen.Clear();
                txtCCCD.Clear();
                txtSoDienThoai.Clear();
                txtQueQuan.Clear();
                txtNgheNghiep.Clear();

                MessageBox.Show("Các ô nhập liệu đã được mở khóa. Vui lòng nhập thông tin bạn muốn tìm (Họ tên, CCCD, SĐT...) và nhấn Tìm kiếm lần nữa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string hoTen = txtHoVaTen.Text.Trim().ToLower();
            string cccd = txtCCCD.Text.Trim().ToLower();
            string sdt = txtSoDienThoai.Text.Trim().ToLower();
            string queQuan = txtQueQuan.Text.Trim().ToLower();

            bool coDieuKien = !string.IsNullOrEmpty(hoTen) || !string.IsNullOrEmpty(cccd) || !string.IsNullOrEmpty(sdt) || !string.IsNullOrEmpty(queQuan);

            if (!coDieuKien)
            {
                MessageBox.Show("Vui lòng nhập ít nhất một thông tin (Họ tên, CCCD, SĐT hoặc Quê quán) để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ketQua = context.NguoiThue.Where(nt =>
                (string.IsNullOrEmpty(hoTen) || nt.HoVaTen.ToLower().Contains(hoTen)) &&
                (string.IsNullOrEmpty(cccd) || nt.CCCD.ToLower().Contains(cccd)) &&
                (string.IsNullOrEmpty(sdt) || nt.SoDienThoai.ToLower().Contains(sdt)) &&
                (string.IsNullOrEmpty(queQuan) || nt.QueQuan.ToLower().Contains(queQuan))
            ).Select(r => new NguoiThue.DanhSachNguoiThue
            {
                ID = r.ID,
                HoVaTen = r.HoVaTen,
                CCCD = r.CCCD,
                SoDienThoai = r.SoDienThoai,
                QueQuan = r.QueQuan,
                NgheNghiep = r.NgheNghiep,
                GioiTinh = r.GioiTinh
            }).ToList();

            dgvNguoiThue.DataSource = ketQua;

            if (ketQua.Count == 0)
            {
                MessageBox.Show("Không tìm thấy người thuê nào khớp với thông tin!", "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnLapHopDong_Click(object sender, EventArgs e)
        {
            if (dgvNguoiThue.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng click chọn một người thuê trên lưới dữ liệu để lập hợp đồng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idNguoiThue = Convert.ToInt32(dgvNguoiThue.CurrentRow.Cells["colID"].Value);

            using (frmHopDong fHopDong = new frmHopDong(idNguoiThue))
            {
                fHopDong.ShowDialog();
            }

            LoadData();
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
    }
}