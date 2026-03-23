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
    public partial class frmQuanLyTro : Form
    {
        public frmQuanLyTro()
        {
            InitializeComponent();
        }

        QLPhongTroTheoThangDbContext context = new QLPhongTroTheoThangDbContext();
        int idDangChon = 0;
        bool isThem = false;

        private void frmQuanLyTro_Load(object sender, EventArgs e)
        {
            dgvQuanLyTro.AutoGenerateColumns = false;

            // 1. Nạp dữ liệu cho các ComboBox
            cboChucVu.Items.Clear();
            cboChucVu.Items.AddRange(new string[] { "Chủ trọ", "Quản lý cơ sở", "Kế toán", "Kỹ thuật", "Bảo vệ" });

            cboVaiTro.Items.Clear();
            cboVaiTro.Items.AddRange(new string[] { "Admin", "NhanVien" });

            if (cboChucVu.Items.Count > 0) cboChucVu.SelectedIndex = 0;
            if (cboVaiTro.Items.Count > 0) cboVaiTro.SelectedIndex = 0;
            chkTrangThai.Checked = true;

            BatTatChucNang(false);
            LoadData();
        }

        private void LoadData()
        {
            var danhSach = context.QuanLyTro
                .Include(q => q.TaiKhoan)
                .Select(q => new QuanLyTro.DanhSachQuanLy
                {
                    ID = q.ID,
                    HoVaTen = q.HoVaTen,
                    SoDienThoai = q.SoDienThoai,
                    ChucVu = q.ChucVu,
                    TenDangNhap = q.TaiKhoan.TenDangNhap,
                    VaiTro = q.TaiKhoan.VaiTro,
                    TrangThai = q.TaiKhoan.TrangThaiHoatDong ? "Đang hoạt động" : "Bị khóa"
                }).ToList();

            dgvQuanLyTro.DataSource = danhSach;
            DinhDangLuoi();
        }

        private void DinhDangLuoi()
        {
            if (dgvQuanLyTro.Columns.Count > 0)
            {
                // Ẩn ID và Tên đăng nhập
                if (dgvQuanLyTro.Columns["ID"] != null) dgvQuanLyTro.Columns["ID"].Visible = false;
                if (dgvQuanLyTro.Columns["TenDangNhap"] != null) dgvQuanLyTro.Columns["TenDangNhap"].Visible = false;
                if (dgvQuanLyTro.Columns["VaiTro"] != null) dgvQuanLyTro.Columns["VaiTro"].Visible = false; 

                // Set Header
                if (dgvQuanLyTro.Columns["HoVaTen"] != null) dgvQuanLyTro.Columns["HoVaTen"].HeaderText = "Người quản lý";
                if (dgvQuanLyTro.Columns["SoDienThoai"] != null) dgvQuanLyTro.Columns["SoDienThoai"].HeaderText = "SĐT";
                if (dgvQuanLyTro.Columns["ChucVu"] != null) dgvQuanLyTro.Columns["ChucVu"].HeaderText = "Chức vụ";
                if (dgvQuanLyTro.Columns["TrangThai"] != null) dgvQuanLyTro.Columns["TrangThai"].HeaderText = "Trạng thái";

                dgvQuanLyTro.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void BatTatChucNang(bool isEnabled)
        {
            txtHoVaTen.Enabled = isEnabled;
            txtSoDienThoai.Enabled = isEnabled;
            txtDiaChi.Enabled = isEnabled;
            cboChucVu.Enabled = isEnabled;

            txtTenDangNhap.Enabled = isEnabled;
            txtMatKhau.Enabled = isEnabled;
            cboVaiTro.Enabled = isEnabled;
            chkTrangThai.Enabled = isEnabled;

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

            txtHoVaTen.Clear();
            txtSoDienThoai.Clear();
            txtDiaChi.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            chkTrangThai.Checked = true;

            txtHoVaTen.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvQuanLyTro.CurrentRow != null)
            {
                isThem = false;
                BatTatChucNang(true);
                txtMatKhau.Clear(); 
                txtHoVaTen.Focus();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvQuanLyTro.CurrentRow != null)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa nhân sự này? Tài khoản truy cập hệ thống của họ cũng sẽ bị xóa vĩnh viễn.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        var ql = context.QuanLyTro.Include(q => q.TaiKhoan).FirstOrDefault(x => x.ID == idDangChon);
                        if (ql != null)
                        {
                            if (ql.TaiKhoan != null) context.TaiKhoan.Remove(ql.TaiKhoan);

                            context.QuanLyTro.Remove(ql);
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
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text) || string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                MessageBox.Show("Họ tên và Tên đăng nhập không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dbTransaction = context.Database.BeginTransaction())
            {
                try
                {
                    if (isThem)
                    {
                        if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
                        {
                            MessageBox.Show("Vui lòng nhập mật khẩu khởi tạo cho người này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // 1. Tạo Tài khoản
                        TaiKhoan tk = new TaiKhoan
                        {
                            TenDangNhap = txtTenDangNhap.Text.Trim(),
                            MatKhau = txtMatKhau.Text.Trim(),
                            VaiTro = cboVaiTro.Text,
                            TrangThaiHoatDong = chkTrangThai.Checked
                        };
                        context.TaiKhoan.Add(tk);
                        context.SaveChanges();

                        // 2. Tạo Hồ sơ quản lý
                        QuanLyTro ql = new QuanLyTro
                        {
                            HoVaTen = txtHoVaTen.Text,
                            SoDienThoai = txtSoDienThoai.Text,
                            DiaChi = txtDiaChi.Text,
                            ChucVu = cboChucVu.Text,
                            TaiKhoanID = tk.ID
                        };
                        context.QuanLyTro.Add(ql);
                    }
                    else
                    {
                        var ql = context.QuanLyTro.Include(q => q.TaiKhoan).FirstOrDefault(x => x.ID == idDangChon);
                        if (ql != null)
                        {
                            ql.HoVaTen = txtHoVaTen.Text;
                            ql.SoDienThoai = txtSoDienThoai.Text;
                            ql.DiaChi = txtDiaChi.Text;
                            ql.ChucVu = cboChucVu.Text;

                            if (ql.TaiKhoan != null)
                            {
                                ql.TaiKhoan.TenDangNhap = txtTenDangNhap.Text.Trim();
                                ql.TaiKhoan.VaiTro = cboVaiTro.Text;
                                ql.TaiKhoan.TrangThaiHoatDong = chkTrangThai.Checked;

                                // Nếu có gõ mật khẩu mới thì cập nhật, không thì giữ nguyên
                                if (!string.IsNullOrWhiteSpace(txtMatKhau.Text))
                                    ql.TaiKhoan.MatKhau = txtMatKhau.Text.Trim();
                            }
                            context.QuanLyTro.Update(ql);
                        }
                    }

                    context.SaveChanges();
                    dbTransaction.Commit();

                    BatTatChucNang(false);
                    LoadData();
                    MessageBox.Show("Đã lưu thông tin nhân sự thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    dbTransaction.Rollback();
                    MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            dgvQuanLyTro_CellClick(null, null);
        }

        private void dgvQuanLyTro_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvQuanLyTro.CurrentRow != null && e.RowIndex >= 0)
            {
                idDangChon = Convert.ToInt32(dgvQuanLyTro.CurrentRow.Cells["ID"].Value);

                var ql = context.QuanLyTro.Include(q => q.TaiKhoan).FirstOrDefault(x => x.ID == idDangChon);
                if (ql != null)
                {
                    txtHoVaTen.Text = ql.HoVaTen;
                    txtSoDienThoai.Text = ql.SoDienThoai;
                    txtDiaChi.Text = ql.DiaChi;
                    cboChucVu.Text = ql.ChucVu;

                    if (ql.TaiKhoan != null)
                    {
                        txtTenDangNhap.Text = ql.TaiKhoan.TenDangNhap;
                        cboVaiTro.Text = ql.TaiKhoan.VaiTro;
                        chkTrangThai.Checked = ql.TaiKhoan.TrangThaiHoatDong;
                        txtMatKhau.Clear(); // Ẩn mật khẩu hiện tại
                    }
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (!txtHoVaTen.Enabled)
            {
                // Mở khóa để nhập điều kiện tìm kiếm
                txtHoVaTen.Enabled = true;
                txtSoDienThoai.Enabled = true;
                txtHoVaTen.Clear();
                txtSoDienThoai.Clear();
                MessageBox.Show("Nhập Họ tên hoặc SĐT cần tìm vào ô tương ứng rồi bấm Tìm kiếm lần nữa!", "Hướng dẫn", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string hoTen = txtHoVaTen.Text.Trim().ToLower();
            string sdt = txtSoDienThoai.Text.Trim().ToLower();

            var ketQua = context.QuanLyTro
                .Include(q => q.TaiKhoan)
                .Where(q => (string.IsNullOrEmpty(hoTen) || q.HoVaTen.ToLower().Contains(hoTen)) &&
                            (string.IsNullOrEmpty(sdt) || q.SoDienThoai.ToLower().Contains(sdt)))
                .Select(q => new QuanLyTro.DanhSachQuanLy
                {
                    ID = q.ID,
                    HoVaTen = q.HoVaTen,
                    SoDienThoai = q.SoDienThoai,
                    ChucVu = q.ChucVu,
                    TenDangNhap = q.TaiKhoan.TenDangNhap,
                    VaiTro = q.TaiKhoan.VaiTro,
                    TrangThai = q.TaiKhoan.TrangThaiHoatDong ? "Đang hoạt động" : "Bị khóa"
                }).ToList();

            dgvQuanLyTro.DataSource = ketQua;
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
                int dongBatDau = 2; // Bỏ qua dòng tiêu đề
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

                        logChiTiet.AppendLine($"--- BẮT ĐẦU NHẬP NHÂN SỰ TỪ EXCEL ({tongSoDong} dòng) ---");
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
                                    // Đọc dữ liệu từ các cột Excel (Giả sử cấu trúc cột: 1-Họ tên, 2-SĐT, 3-Địa chỉ, 4-Chức vụ, 5-Tên Đăng Nhập, 6-Vai trò)
                                    string hoTen = row.Cell(1).Value.ToString();
                                    string sdt = row.Cell(2).Value.ToString();
                                    string diaChi = row.Cell(3).Value.ToString();
                                    string chucVu = row.Cell(4).Value.ToString();
                                    string tenDangNhap = row.Cell(5).Value.ToString();
                                    string vaiTro = row.Cell(6).Value.ToString();

                                    if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(tenDangNhap))
                                        throw new Exception("Họ tên và Tên đăng nhập không được để trống.");

                                    // 1. Tạo tài khoản (Mật khẩu mặc định là 123456)
                                    TaiKhoan tkMoi = new TaiKhoan
                                    {
                                        TenDangNhap = tenDangNhap,
                                        MatKhau = "123456",
                                        VaiTro = string.IsNullOrWhiteSpace(vaiTro) ? "NhanVien" : vaiTro, // Nếu Excel không có, mặc định là Nhân viên
                                        TrangThaiHoatDong = true
                                    };
                                    context.TaiKhoan.Add(tkMoi);
                                    context.SaveChanges();

                                    // 2. Tạo Hồ sơ quản lý
                                    QuanLyTro qlMoi = new QuanLyTro
                                    {
                                        HoVaTen = hoTen,
                                        SoDienThoai = sdt,
                                        DiaChi = diaChi,
                                        ChucVu = string.IsNullOrWhiteSpace(chucVu) ? "Nhân viên" : chucVu,
                                        TaiKhoanID = tkMoi.ID
                                    };

                                    context.QuanLyTro.Add(qlMoi);
                                    context.SaveChanges();
                                    dbTransaction.Commit();

                                    soDongThanhCong++;
                                    logChiTiet.AppendLine($"[SUCCESS] Dòng {i}: Nhập thành công [{hoTen}] - TK: {tenDangNhap}");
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
                    logChiTiet.AppendLine($"\n--- KẾT THÚC ---\nThành công: {soDongThanhCong} | Thất bại: {soDongThatBai}");
                    HienThiLogKetQua("BÁO CÁO NHẬP NHÂN SỰ EXCEL", logChiTiet.ToString());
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
            if (dgvQuanLyTro.Rows.Count == 0 || (dgvQuanLyTro.Rows.Count == 1 && dgvQuanLyTro.Rows[0].IsNewRow))
            {
                MessageBox.Show("Không có dữ liệu trên lưới để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog { Filter = "Excel Files|*.xlsx", FileName = "DanhSachNhanSu_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx" };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                int soDongThanhCong = 0, soDongThatBai = 0;
                int tongSoDong = dgvQuanLyTro.Rows.Count;
                StringBuilder logChiTiet = new StringBuilder();
                string titleGoc = this.Text;

                try
                {
                    logChiTiet.AppendLine($"--- BẮT ĐẦU XUẤT DỮ LIỆU ---");

                    DataTable table = new DataTable();
                    table.Columns.Add("Họ và Tên", typeof(string));
                    table.Columns.Add("Số điện thoại", typeof(string));
                    table.Columns.Add("Chức vụ", typeof(string));
                    table.Columns.Add("Phân quyền", typeof(string)); // Sẽ lấy VaiTro vào đây
                    table.Columns.Add("Tình trạng", typeof(string));

                    int i = 1;
                    foreach (DataGridViewRow row in dgvQuanLyTro.Rows)
                    {
                        if (row.IsNewRow) continue;

                        // KỸ THUẬT QUAN TRỌNG: Lấy đối tượng dữ liệu ngầm
                        var nhanSu = row.DataBoundItem as QuanLyTro.DanhSachQuanLy;
                        if (nhanSu == null) continue;

                        this.Text = $"Đang xuất dữ liệu {i} / {tongSoDong} ...";
                        Application.DoEvents();

                        try
                        {
                            // Lấy giá trị trực tiếp từ đối tượng, không qua Cells[]
                            table.Rows.Add(
                                nhanSu.HoVaTen,
                                nhanSu.SoDienThoai,
                                nhanSu.ChucVu,
                                nhanSu.VaiTro, // Lấy thẳng thuộc tính VaiTro từ model
                                nhanSu.TrangThai
                            );
                            soDongThanhCong++;
                            logChiTiet.AppendLine($"[SUCCESS] Dòng {i}: Xuất thành công nhân sự [{nhanSu.HoVaTen}]");
                        }
                        catch (Exception exRow)
                        {
                            soDongThatBai++;
                            logChiTiet.AppendLine($"[ERROR]   Dòng {i}: Lỗi xuất [{nhanSu.HoVaTen}] - {exRow.Message}");
                        }
                        i++;
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "QuanLyTro");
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
            if (MessageBox.Show("Bạn có muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                this.Close();
        }
    }
}















