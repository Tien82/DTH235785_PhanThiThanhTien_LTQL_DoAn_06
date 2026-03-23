namespace QuanLiPhongTroTheoThang.Forms
{
    partial class frmQuanLyLoaiPhong
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox2 = new GroupBox();
            dgvLoaiPhong = new DataGridView();
            groupBox1 = new GroupBox();
            btnXuat = new Button();
            txtSoNguoi = new TextBox();
            btnTimKiem = new Button();
            txtDienTich = new TextBox();
            btnNhap = new Button();
            label4 = new Label();
            btnThoat = new Button();
            btnHuyBo = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            txtDonGia = new TextBox();
            txtTenLoai = new TextBox();
            btnThem = new Button();
            label3 = new Label();
            label1 = new Label();
            label2 = new Label();
            colID = new DataGridViewTextBoxColumn();
            TenLoaiPhong = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            DienTich = new DataGridViewTextBoxColumn();
            SoNguoi = new DataGridViewTextBoxColumn();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiPhong).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvLoaiPhong);
            groupBox2.Dock = DockStyle.Bottom;
            groupBox2.Font = new Font("Times New Roman", 12F);
            groupBox2.Location = new Point(0, 226);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(757, 224);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách dịch vụ";
            // 
            // dgvLoaiPhong
            // 
            dgvLoaiPhong.AllowUserToAddRows = false;
            dgvLoaiPhong.AllowUserToDeleteRows = false;
            dgvLoaiPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoaiPhong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoaiPhong.Columns.AddRange(new DataGridViewColumn[] { colID, TenLoaiPhong, DonGia, DienTich, SoNguoi });
            dgvLoaiPhong.Dock = DockStyle.Fill;
            dgvLoaiPhong.Location = new Point(3, 26);
            dgvLoaiPhong.Name = "dgvLoaiPhong";
            dgvLoaiPhong.RowHeadersWidth = 51;
            dgvLoaiPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoaiPhong.Size = new Size(751, 195);
            dgvLoaiPhong.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(txtSoNguoi);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(txtDienTich);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnHuyBo);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(txtDonGia);
            groupBox1.Controls.Add(txtTenLoai);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Font = new Font("Times New Roman", 12F);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(757, 207);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin chung";
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(397, 166);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(94, 29);
            btnXuat.TabIndex = 56;
            btnXuat.Text = "Xuất";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // txtSoNguoi
            // 
            txtSoNguoi.Location = new Point(507, 86);
            txtSoNguoi.Name = "txtSoNguoi";
            txtSoNguoi.Size = new Size(215, 30);
            txtSoNguoi.TabIndex = 19;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(152, 166);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(94, 29);
            btnTimKiem.TabIndex = 55;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // txtDienTich
            // 
            txtDienTich.Location = new Point(507, 45);
            txtDienTich.Name = "txtDienTich";
            txtDienTich.Size = new Size(215, 30);
            txtDienTich.TabIndex = 18;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(274, 166);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(94, 29);
            btnNhap.TabIndex = 54;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(402, 47);
            label4.Name = "label4";
            label4.Size = new Size(88, 22);
            label4.TabIndex = 17;
            label4.Text = "Diện tích:";
            // 
            // btnThoat
            // 
            btnThoat.ForeColor = SystemColors.ActiveCaptionText;
            btnThoat.Location = new Point(517, 166);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 16;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Location = new Point(560, 131);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(94, 29);
            btnHuyBo.TabIndex = 15;
            btnHuyBo.Text = "Hủy Bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnLuu
            // 
            btnLuu.ForeColor = Color.Blue;
            btnLuu.Location = new Point(449, 131);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 14;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(323, 131);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 13;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(202, 131);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 12;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // txtDonGia
            // 
            txtDonGia.Location = new Point(178, 86);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(211, 30);
            txtDonGia.TabIndex = 10;
            // 
            // txtTenLoai
            // 
            txtTenLoai.Location = new Point(178, 44);
            txtTenLoai.Name = "txtTenLoai";
            txtTenLoai.Size = new Size(211, 30);
            txtTenLoai.TabIndex = 9;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(91, 131);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 3;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(402, 94);
            label3.Name = "label3";
            label3.Size = new Size(88, 22);
            label3.TabIndex = 2;
            label3.Text = "Số người:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(38, 47);
            label1.Name = "label1";
            label1.Size = new Size(134, 22);
            label1.TabIndex = 0;
            label1.Text = "Tên loại phòng:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(38, 89);
            label2.Name = "label2";
            label2.Size = new Size(79, 22);
            label2.TabIndex = 1;
            label2.Text = "Đơn giá:";
            // 
            // colID
            // 
            colID.DataPropertyName = "ID";
            colID.HeaderText = "ID";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            // 
            // TenLoaiPhong
            // 
            TenLoaiPhong.DataPropertyName = "TenLoaiPhong";
            TenLoaiPhong.HeaderText = "Tên Loại Phòng";
            TenLoaiPhong.MinimumWidth = 6;
            TenLoaiPhong.Name = "TenLoaiPhong";
            // 
            // DonGia
            // 
            DonGia.DataPropertyName = "DonGia";
            DonGia.HeaderText = "Đơn Giá";
            DonGia.MinimumWidth = 6;
            DonGia.Name = "DonGia";
            // 
            // DienTich
            // 
            DienTich.DataPropertyName = "DienTich";
            DienTich.HeaderText = "Diện Tích";
            DienTich.MinimumWidth = 6;
            DienTich.Name = "DienTich";
            // 
            // SoNguoi
            // 
            SoNguoi.DataPropertyName = "SoNguoi";
            SoNguoi.HeaderText = "Số Người";
            SoNguoi.MinimumWidth = 6;
            SoNguoi.Name = "SoNguoi";
            // 
            // frmQuanLyLoaiPhong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(757, 450);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmQuanLyLoaiPhong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Loại Phòng";
            Load += frmQuanLyLoaiPhong_Load;
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLoaiPhong).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private DataGridView dgvLoaiPhong;
        private DataGridViewTextBoxColumn TenDichVu;
        private DataGridViewTextBoxColumn DonViTinh;
        private GroupBox groupBox1;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private TextBox txtDonViTinh;
        private TextBox txtDonGia;
        private TextBox txtTenLoai;
        private Button btnThem;
        private Label label3;
        private Label label1;
        private Label label2;
        private TextBox txtDienTich;
        private Label label4;
        private TextBox txtSoNguoi;
        private Button btnXuat;
        private Button btnTimKiem;
        private Button btnNhap;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn TenLoaiPhong;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewTextBoxColumn DienTich;
        private DataGridViewTextBoxColumn SoNguoi;
    }
}