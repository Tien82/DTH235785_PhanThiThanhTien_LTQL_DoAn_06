namespace QuanLiPhongTroTheoThang.Forms
{
    partial class frmQuanLyPhong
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
            groupBox1 = new GroupBox();
            btnXuat = new Button();
            btnTimKiem = new Button();
            btnNhap = new Button();
            btnXoayAnh = new Button();
            btnXoaAnh = new Button();
            btnChonAnh = new Button();
            picHinhAnh = new PictureBox();
            btnThoat = new Button();
            btnHuyBo = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            txtTrangThai = new TextBox();
            cboKhuVuc = new ComboBox();
            cboLoaiPhong = new ComboBox();
            txtTenPhong = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dgvPhong = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            colHinhAnh = new DataGridViewImageColumn();
            label5 = new Label();
            label6 = new Label();
            numericUpDown1 = new NumericUpDown();
            numericUpDown2 = new NumericUpDown();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(numericUpDown2);
            groupBox1.Controls.Add(numericUpDown1);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(btnXoayAnh);
            groupBox1.Controls.Add(btnXoaAnh);
            groupBox1.Controls.Add(btnChonAnh);
            groupBox1.Controls.Add(picHinhAnh);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnHuyBo);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(txtTrangThai);
            groupBox1.Controls.Add(cboKhuVuc);
            groupBox1.Controls.Add(cboLoaiPhong);
            groupBox1.Controls.Add(txtTenPhong);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(1100, 250);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin phòng";
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(383, 205);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(114, 29);
            btnXuat.TabIndex = 56;
            btnXuat.Text = "Xuất";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(88, 205);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(114, 29);
            btnTimKiem.TabIndex = 55;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(236, 205);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(114, 29);
            btnNhap.TabIndex = 54;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // btnXoayAnh
            // 
            btnXoayAnh.Location = new Point(915, 129);
            btnXoayAnh.Name = "btnXoayAnh";
            btnXoayAnh.Size = new Size(94, 29);
            btnXoayAnh.TabIndex = 26;
            btnXoayAnh.Text = "Xoay ảnh";
            btnXoayAnh.UseVisualStyleBackColor = true;
            btnXoayAnh.Click += btnXoayAnh_Click;
            // 
            // btnXoaAnh
            // 
            btnXoaAnh.Location = new Point(918, 84);
            btnXoaAnh.Name = "btnXoaAnh";
            btnXoaAnh.Size = new Size(94, 29);
            btnXoaAnh.TabIndex = 25;
            btnXoaAnh.Text = "Xóa ảnh";
            btnXoaAnh.UseVisualStyleBackColor = true;
            btnXoaAnh.Click += btnXoaAnh_Click;
            // 
            // btnChonAnh
            // 
            btnChonAnh.Location = new Point(915, 36);
            btnChonAnh.Name = "btnChonAnh";
            btnChonAnh.Size = new Size(94, 29);
            btnChonAnh.TabIndex = 24;
            btnChonAnh.Text = "Chọn ảnh";
            btnChonAnh.UseVisualStyleBackColor = true;
            btnChonAnh.Click += btnChonAnh_Click;
            // 
            // picHinhAnh
            // 
            picHinhAnh.Location = new Point(754, 18);
            picHinhAnh.Name = "picHinhAnh";
            picHinhAnh.Size = new Size(125, 140);
            picHinhAnh.SizeMode = PictureBoxSizeMode.StretchImage;
            picHinhAnh.TabIndex = 23;
            picHinhAnh.TabStop = false;
            // 
            // btnThoat
            // 
            btnThoat.ForeColor = SystemColors.ActiveCaptionText;
            btnThoat.Location = new Point(533, 205);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(109, 29);
            btnThoat.TabIndex = 22;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Location = new Point(610, 160);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(94, 29);
            btnHuyBo.TabIndex = 21;
            btnHuyBo.Text = "Hủy Bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnLuu
            // 
            btnLuu.ForeColor = Color.Blue;
            btnLuu.Location = new Point(469, 160);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 20;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(319, 160);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 19;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(177, 160);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 18;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(31, 160);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 17;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // txtTrangThai
            // 
            txtTrangThai.Location = new Point(549, 34);
            txtTrangThai.Name = "txtTrangThai";
            txtTrangThai.Size = new Size(151, 30);
            txtTrangThai.TabIndex = 7;
            // 
            // cboKhuVuc
            // 
            cboKhuVuc.FormattingEnabled = true;
            cboKhuVuc.Location = new Point(549, 75);
            cboKhuVuc.Name = "cboKhuVuc";
            cboKhuVuc.Size = new Size(151, 30);
            cboKhuVuc.TabIndex = 6;
            // 
            // cboLoaiPhong
            // 
            cboLoaiPhong.FormattingEnabled = true;
            cboLoaiPhong.Location = new Point(131, 80);
            cboLoaiPhong.Name = "cboLoaiPhong";
            cboLoaiPhong.Size = new Size(253, 30);
            cboLoaiPhong.TabIndex = 5;
            // 
            // txtTenPhong
            // 
            txtTenPhong.Location = new Point(131, 28);
            txtTenPhong.Name = "txtTenPhong";
            txtTenPhong.Size = new Size(253, 30);
            txtTenPhong.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(448, 36);
            label4.Name = "label4";
            label4.Size = new Size(95, 22);
            label4.TabIndex = 3;
            label4.Text = "Trạng thái:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(448, 80);
            label3.Name = "label3";
            label3.Size = new Size(83, 22);
            label3.TabIndex = 2;
            label3.Text = "Khu vực:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 83);
            label2.Name = "label2";
            label2.Size = new Size(104, 22);
            label2.TabIndex = 1;
            label2.Text = "Loại phòng:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 36);
            label1.Name = "label1";
            label1.Size = new Size(98, 22);
            label1.TabIndex = 0;
            label1.Text = "Tên phòng:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvPhong);
            groupBox2.Location = new Point(0, 277);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1100, 266);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách phòng";
            // 
            // dgvPhong
            // 
            dgvPhong.AllowUserToAddRows = false;
            dgvPhong.AllowUserToDeleteRows = false;
            dgvPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhong.Columns.AddRange(new DataGridViewColumn[] { colID, colHinhAnh });
            dgvPhong.Dock = DockStyle.Fill;
            dgvPhong.Location = new Point(3, 26);
            dgvPhong.Name = "dgvPhong";
            dgvPhong.RowHeadersWidth = 51;
            dgvPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhong.Size = new Size(1094, 237);
            dgvPhong.TabIndex = 0;
            // 
            // colID
            // 
            colID.DataPropertyName = "colID";
            colID.HeaderText = "ID";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            // 
            // colHinhAnh
            // 
            colHinhAnh.DataPropertyName = "colHinhAnh";
            colHinhAnh.HeaderText = "Hình Ảnh";
            colHinhAnh.MinimumWidth = 6;
            colHinhAnh.Name = "colHinhAnh";
            colHinhAnh.Resizable = DataGridViewTriState.True;
            colHinhAnh.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(27, 129);
            label5.Name = "label5";
            label5.Size = new Size(169, 22);
            label5.TabIndex = 57;
            label5.Text = "Chỉ số điện hiện tại:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(448, 123);
            label6.Name = "label6";
            label6.Size = new Size(135, 22);
            label6.TabIndex = 58;
            label6.Text = "Chỉ số nước cũ:";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(202, 121);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(184, 30);
            numericUpDown1.TabIndex = 59;
            // 
            // numericUpDown2
            // 
            numericUpDown2.Location = new Point(624, 118);
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(96, 30);
            numericUpDown2.TabIndex = 60;
            // 
            // frmQuanLyPhong
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 568);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmQuanLyPhong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý phòng";
            Load += frmQuanLyPhong_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPhong).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox textBox2;
        private ComboBox comboBox2;
        private ComboBox cboLoaiPhong;
        private TextBox txtTenPhong;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtTrangThai;
        private ComboBox cboKhuVuc;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private PictureBox picHinhAnh;
        private Button btnChonAnh;
        private Button btnXoayAnh;
        private Button btnXoaAnh;
        private GroupBox groupBox2;
        private DataGridView dgvPhong;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewImageColumn colHinhAnh;
        private Button btnXuat;
        private Button btnTimKiem;
        private Button btnNhap;
        private Label label6;
        private Label label5;
        private NumericUpDown numericUpDown2;
        private NumericUpDown numericUpDown1;
    }
}