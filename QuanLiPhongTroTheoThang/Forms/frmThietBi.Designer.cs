namespace QuanLiPhongTroTheoThang.Forms
{
    partial class frmThietBi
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
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            btnXuat = new Button();
            btnTimKiem = new Button();
            btnNhap = new Button();
            btnThoat = new Button();
            btnHuyBo = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            cboPhong = new ComboBox();
            cboTinhTrang = new ComboBox();
            numGiaTri = new NumericUpDown();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            txtTenThietBi = new TextBox();
            label2 = new Label();
            label1 = new Label();
            txtLoaiThietBi = new TextBox();
            groupBox2 = new GroupBox();
            dgvThietBi = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            TenPhong = new DataGridViewTextBoxColumn();
            TenThietBi = new DataGridViewTextBoxColumn();
            LoaiThietBi = new DataGridViewTextBoxColumn();
            GiaTri = new DataGridViewTextBoxColumn();
            TinhTrang = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numGiaTri).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThietBi).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnHuyBo);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(cboPhong);
            groupBox1.Controls.Add(cboTinhTrang);
            groupBox1.Controls.Add(numGiaTri);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtTenThietBi);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtLoaiThietBi);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(834, 224);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin thiết bị";
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(419, 183);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(94, 29);
            btnXuat.TabIndex = 56;
            btnXuat.Text = "Xuất";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(191, 183);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(94, 29);
            btnTimKiem.TabIndex = 55;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(306, 183);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(94, 29);
            btnNhap.TabIndex = 54;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // btnThoat
            // 
            btnThoat.ForeColor = SystemColors.ActiveCaptionText;
            btnThoat.Location = new Point(558, 183);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 34;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Location = new Point(618, 138);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(94, 29);
            btnHuyBo.TabIndex = 33;
            btnHuyBo.Text = "Hủy Bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnLuu
            // 
            btnLuu.ForeColor = Color.Blue;
            btnLuu.Location = new Point(501, 138);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 32;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(379, 138);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 31;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(255, 138);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 30;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(117, 138);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 29;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // cboPhong
            // 
            cboPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhong.FormattingEnabled = true;
            cboPhong.Location = new Point(146, 84);
            cboPhong.Name = "cboPhong";
            cboPhong.Size = new Size(151, 30);
            cboPhong.TabIndex = 9;
            // 
            // cboTinhTrang
            // 
            cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTinhTrang.FormattingEnabled = true;
            cboTinhTrang.Items.AddRange(new object[] { "Mới", "Đang sử dụng", "Hư hỏng" });
            cboTinhTrang.Location = new Point(670, 83);
            cboTinhTrang.Name = "cboTinhTrang";
            cboTinhTrang.Size = new Size(151, 30);
            cboTinhTrang.TabIndex = 8;
            // 
            // numGiaTri
            // 
            numGiaTri.Location = new Point(395, 84);
            numGiaTri.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numGiaTri.Name = "numGiaTri";
            numGiaTri.Size = new Size(138, 30);
            numGiaTri.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(39, 92);
            label5.Name = "label5";
            label5.Size = new Size(64, 22);
            label5.TabIndex = 6;
            label5.Text = "Phòng:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(556, 92);
            label4.Name = "label4";
            label4.Size = new Size(96, 22);
            label4.TabIndex = 5;
            label4.Text = "Tình trạng:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(321, 92);
            label3.Name = "label3";
            label3.Size = new Size(68, 22);
            label3.TabIndex = 4;
            label3.Text = "Giá trị:";
            // 
            // txtTenThietBi
            // 
            txtTenThietBi.Location = new Point(146, 39);
            txtTenThietBi.Name = "txtTenThietBi";
            txtTenThietBi.Size = new Size(243, 30);
            txtTenThietBi.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(39, 42);
            label2.Name = "label2";
            label2.Size = new Size(106, 22);
            label2.TabIndex = 2;
            label2.Text = "Tên thiết bị:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(421, 42);
            label1.Name = "label1";
            label1.Size = new Size(112, 22);
            label1.TabIndex = 1;
            label1.Text = "Loại thiết bị:";
            // 
            // txtLoaiThietBi
            // 
            txtLoaiThietBi.Location = new Point(556, 39);
            txtLoaiThietBi.Name = "txtLoaiThietBi";
            txtLoaiThietBi.Size = new Size(265, 30);
            txtLoaiThietBi.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvThietBi);
            groupBox2.Location = new Point(12, 257);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(834, 219);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách thiết bị";
            // 
            // dgvThietBi
            // 
            dgvThietBi.AllowUserToAddRows = false;
            dgvThietBi.AllowUserToDeleteRows = false;
            dgvThietBi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThietBi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvThietBi.Columns.AddRange(new DataGridViewColumn[] { ID, TenPhong, TenThietBi, LoaiThietBi, GiaTri, TinhTrang });
            dgvThietBi.Dock = DockStyle.Fill;
            dgvThietBi.Location = new Point(3, 26);
            dgvThietBi.MultiSelect = false;
            dgvThietBi.Name = "dgvThietBi";
            dgvThietBi.RowHeadersWidth = 51;
            dgvThietBi.Size = new Size(828, 190);
            dgvThietBi.TabIndex = 0;
            dgvThietBi.CellClick += dgvThietBi_CellClick;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            // 
            // TenPhong
            // 
            TenPhong.DataPropertyName = "TenPhong";
            TenPhong.HeaderText = "Tên phòng";
            TenPhong.MinimumWidth = 6;
            TenPhong.Name = "TenPhong";
            // 
            // TenThietBi
            // 
            TenThietBi.DataPropertyName = "TenThietBi";
            TenThietBi.HeaderText = "Tên thiết bị";
            TenThietBi.MinimumWidth = 6;
            TenThietBi.Name = "TenThietBi";
            // 
            // LoaiThietBi
            // 
            LoaiThietBi.DataPropertyName = "LoaiThietBi";
            LoaiThietBi.HeaderText = "Loại thiết bị";
            LoaiThietBi.MinimumWidth = 6;
            LoaiThietBi.Name = "LoaiThietBi";
            // 
            // GiaTri
            // 
            GiaTri.DataPropertyName = "GiaTri";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.Blue;
            dataGridViewCellStyle5.Format = "N0";
            GiaTri.DefaultCellStyle = dataGridViewCellStyle5;
            GiaTri.HeaderText = "Giá trị";
            GiaTri.MinimumWidth = 6;
            GiaTri.Name = "GiaTri";
            // 
            // TinhTrang
            // 
            TinhTrang.DataPropertyName = "TinhTrang";
            dataGridViewCellStyle6.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TinhTrang.DefaultCellStyle = dataGridViewCellStyle6;
            TinhTrang.HeaderText = "Tình trạng";
            TinhTrang.MinimumWidth = 6;
            TinhTrang.Name = "TinhTrang";
            // 
            // frmThietBi
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(858, 488);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmThietBi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thiết Bị";
            Load += frmThietBi_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numGiaTri).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvThietBi).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private DataGridView dgvThietBi;
        private TextBox txtLoaiThietBi;
        private Label label1;
        private TextBox txtTenThietBi;
        private Label label2;
        private ComboBox cboPhong;
        private ComboBox cboTinhTrang;
        private NumericUpDown numGiaTri;
        private Label label5;
        private Label label4;
        private Label label3;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn TenPhong;
        private DataGridViewTextBoxColumn TenThietBi;
        private DataGridViewTextBoxColumn LoaiThietBi;
        private DataGridViewTextBoxColumn GiaTri;
        private DataGridViewTextBoxColumn TinhTrang;
        private Button btnXuat;
        private Button btnTimKiem;
        private Button btnNhap;
    }
}