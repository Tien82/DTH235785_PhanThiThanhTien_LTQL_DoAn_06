namespace QuanLiPhongTroTheoThang.Forms
{
    partial class frmHopDong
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
            dgvHopDong = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            NguoiThue = new DataGridViewTextBoxColumn();
            Phong = new DataGridViewTextBoxColumn();
            NgayBatDau = new DataGridViewTextBoxColumn();
            NgayKetThuc = new DataGridViewTextBoxColumn();
            TienCoc = new DataGridViewTextBoxColumn();
            GhiChu = new DataGridViewLinkColumn();
            DaKetThuc = new DataGridViewCheckBoxColumn();
            groupBox2 = new GroupBox();
            btnXuat = new Button();
            btnTimKiem = new Button();
            btnNhap = new Button();
            chkDaKetThuc = new CheckBox();
            btnThoat = new Button();
            btnHuyBo = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtGhiChu = new TextBox();
            numTienCoc = new NumericUpDown();
            dtpNgayKetThuc = new DateTimePicker();
            dtpNgayBatDau = new DateTimePicker();
            cboPhong = new ComboBox();
            cboNguoiThue = new ComboBox();
            label7 = new Label();
            label8 = new Label();
            clbDichVu = new CheckedListBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHopDong).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTienCoc).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvHopDong);
            groupBox1.Location = new Point(12, 268);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1026, 299);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh sách hợp đồng";
            // 
            // dgvHopDong
            // 
            dgvHopDong.AllowUserToAddRows = false;
            dgvHopDong.AllowUserToDeleteRows = false;
            dgvHopDong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHopDong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHopDong.Columns.AddRange(new DataGridViewColumn[] { ID, NguoiThue, Phong, NgayBatDau, NgayKetThuc, TienCoc, GhiChu, DaKetThuc });
            dgvHopDong.Dock = DockStyle.Fill;
            dgvHopDong.Location = new Point(3, 26);
            dgvHopDong.MultiSelect = false;
            dgvHopDong.Name = "dgvHopDong";
            dgvHopDong.RowHeadersWidth = 51;
            dgvHopDong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHopDong.Size = new Size(1020, 270);
            dgvHopDong.TabIndex = 0;
            dgvHopDong.CellClick += dgvHopDong_CellClick;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            // 
            // NguoiThue
            // 
            NguoiThue.DataPropertyName = "NguoiThue";
            NguoiThue.HeaderText = "Người Thuê";
            NguoiThue.MinimumWidth = 6;
            NguoiThue.Name = "NguoiThue";
            // 
            // Phong
            // 
            Phong.DataPropertyName = "Phong";
            Phong.HeaderText = "Phòng";
            Phong.MinimumWidth = 6;
            Phong.Name = "Phong";
            // 
            // NgayBatDau
            // 
            NgayBatDau.DataPropertyName = "NgayBatDau";
            NgayBatDau.HeaderText = "Ngày bắt đầu";
            NgayBatDau.MinimumWidth = 6;
            NgayBatDau.Name = "NgayBatDau";
            // 
            // NgayKetThuc
            // 
            NgayKetThuc.DataPropertyName = "NgayKetThuc";
            NgayKetThuc.HeaderText = "Ngày kết thúc";
            NgayKetThuc.MinimumWidth = 6;
            NgayKetThuc.Name = "NgayKetThuc";
            // 
            // TienCoc
            // 
            TienCoc.DataPropertyName = "TienCoc";
            TienCoc.HeaderText = "Số tiền cọc";
            TienCoc.MinimumWidth = 6;
            TienCoc.Name = "TienCoc";
            // 
            // GhiChu
            // 
            GhiChu.DataPropertyName = "GhiChu";
            GhiChu.HeaderText = "Ghi chú";
            GhiChu.MinimumWidth = 6;
            GhiChu.Name = "GhiChu";
            // 
            // DaKetThuc
            // 
            DaKetThuc.DataPropertyName = "DaKetThuc";
            DaKetThuc.HeaderText = "Đã kết thúc hợp đồng";
            DaKetThuc.MinimumWidth = 6;
            DaKetThuc.Name = "DaKetThuc";
            DaKetThuc.Resizable = DataGridViewTriState.True;
            DaKetThuc.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(clbDichVu);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(btnXuat);
            groupBox2.Controls.Add(btnTimKiem);
            groupBox2.Controls.Add(btnNhap);
            groupBox2.Controls.Add(chkDaKetThuc);
            groupBox2.Controls.Add(btnThoat);
            groupBox2.Controls.Add(btnHuyBo);
            groupBox2.Controls.Add(btnLuu);
            groupBox2.Controls.Add(btnXoa);
            groupBox2.Controls.Add(btnSua);
            groupBox2.Controls.Add(btnThem);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(txtGhiChu);
            groupBox2.Controls.Add(numTienCoc);
            groupBox2.Controls.Add(dtpNgayKetThuc);
            groupBox2.Controls.Add(dtpNgayBatDau);
            groupBox2.Controls.Add(cboPhong);
            groupBox2.Controls.Add(cboNguoiThue);
            groupBox2.Location = new Point(12, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1026, 234);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin hợp đồng";
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(909, 87);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(94, 29);
            btnXuat.TabIndex = 56;
            btnXuat.Text = "Xuất";
            btnXuat.UseVisualStyleBackColor = true;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(909, 128);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(94, 29);
            btnTimKiem.TabIndex = 55;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(909, 42);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(94, 29);
            btnNhap.TabIndex = 54;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // chkDaKetThuc
            // 
            chkDaKetThuc.AutoSize = true;
            chkDaKetThuc.ForeColor = Color.Blue;
            chkDaKetThuc.Location = new Point(466, 175);
            chkDaKetThuc.Name = "chkDaKetThuc";
            chkDaKetThuc.Size = new Size(199, 26);
            chkDaKetThuc.TabIndex = 29;
            chkDaKetThuc.Text = "Đã kết thúc hợp đồng";
            chkDaKetThuc.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            btnThoat.ForeColor = SystemColors.ActiveCaptionText;
            btnThoat.Location = new Point(797, 129);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 28;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Location = new Point(797, 87);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(94, 29);
            btnHuyBo.TabIndex = 27;
            btnHuyBo.Text = "Hủy Bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnLuu
            // 
            btnLuu.ForeColor = Color.Blue;
            btnLuu.Location = new Point(797, 44);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 26;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(672, 128);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 25;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(672, 87);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 24;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(672, 44);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 23;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(337, 132);
            label4.Name = "label4";
            label4.Size = new Size(78, 22);
            label4.TabIndex = 11;
            label4.Text = "Ghi chú:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(337, 87);
            label5.Name = "label5";
            label5.Size = new Size(123, 22);
            label5.TabIndex = 10;
            label5.Text = "Ngày kết thúc:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(337, 42);
            label6.Name = "label6";
            label6.Size = new Size(64, 22);
            label6.TabIndex = 9;
            label6.Text = "Phòng:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 132);
            label3.Name = "label3";
            label3.Size = new Size(104, 22);
            label3.TabIndex = 8;
            label3.Text = "Số tiền cọc:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 87);
            label2.Name = "label2";
            label2.Size = new Size(119, 22);
            label2.TabIndex = 7;
            label2.Text = "Ngày bắt đầu:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 42);
            label1.Name = "label1";
            label1.Size = new Size(104, 22);
            label1.TabIndex = 6;
            label1.Text = "Người thuê:";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(466, 127);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(187, 30);
            txtGhiChu.TabIndex = 5;
            // 
            // numTienCoc
            // 
            numTienCoc.Location = new Point(157, 128);
            numTienCoc.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numTienCoc.Name = "numTienCoc";
            numTienCoc.Size = new Size(159, 30);
            numTienCoc.TabIndex = 4;
            numTienCoc.ThousandsSeparator = true;
            // 
            // dtpNgayKetThuc
            // 
            dtpNgayKetThuc.Format = DateTimePickerFormat.Custom;
            dtpNgayKetThuc.Location = new Point(466, 83);
            dtpNgayKetThuc.Name = "dtpNgayKetThuc";
            dtpNgayKetThuc.Size = new Size(187, 30);
            dtpNgayKetThuc.TabIndex = 3;
            // 
            // dtpNgayBatDau
            // 
            dtpNgayBatDau.Format = DateTimePickerFormat.Custom;
            dtpNgayBatDau.Location = new Point(157, 83);
            dtpNgayBatDau.Name = "dtpNgayBatDau";
            dtpNgayBatDau.Size = new Size(159, 30);
            dtpNgayBatDau.TabIndex = 2;
            // 
            // cboPhong
            // 
            cboPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhong.FormattingEnabled = true;
            cboPhong.Location = new Point(466, 40);
            cboPhong.Name = "cboPhong";
            cboPhong.Size = new Size(187, 30);
            cboPhong.TabIndex = 1;
            // 
            // cboNguoiThue
            // 
            cboNguoiThue.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNguoiThue.FormattingEnabled = true;
            cboNguoiThue.Location = new Point(157, 39);
            cboNguoiThue.Name = "cboNguoiThue";
            cboNguoiThue.Size = new Size(159, 30);
            cboNguoiThue.TabIndex = 0;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(17, 176);
            label7.Name = "label7";
            label7.Size = new Size(78, 22);
            label7.TabIndex = 57;
            label7.Text = "Dịch vụ:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(337, 175);
            label8.Name = "label8";
            label8.Size = new Size(95, 22);
            label8.TabIndex = 58;
            label8.Text = "Trạng thái:";
            // 
            // clbDichVu
            // 
            clbDichVu.FormattingEnabled = true;
            clbDichVu.Location = new Point(158, 169);
            clbDichVu.Name = "clbDichVu";
            clbDichVu.Size = new Size(158, 29);
            clbDichVu.TabIndex = 59;
            // 
            // frmHopDong
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 579);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmHopDong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hợp đồng";
            Load += frmHopDong_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHopDong).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTienCoc).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private DataGridView dgvHopDong;
        private GroupBox groupBox2;
        private ComboBox cboNguoiThue;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtGhiChu;
        private NumericUpDown numTienCoc;
        private DateTimePicker dtpNgayKetThuc;
        private DateTimePicker dtpNgayBatDau;
        private ComboBox cboPhong;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Button button1;
        private CheckBox chkDaKetThuc;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn NguoiThue;
        private DataGridViewTextBoxColumn Phong;
        private DataGridViewTextBoxColumn NgayBatDau;
        private DataGridViewTextBoxColumn NgayKetThuc;
        private DataGridViewTextBoxColumn TienCoc;
        private DataGridViewLinkColumn GhiChu;
        private DataGridViewCheckBoxColumn DaKetThuc;
        private Button btnXuat;
        private Button btnTimKiem;
        private Button btnNhap;
        private CheckedListBox clbDichVu;
        private Label label8;
        private Label label7;
    }
}