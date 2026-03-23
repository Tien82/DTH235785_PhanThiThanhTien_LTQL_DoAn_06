namespace QuanLiPhongTroTheoThang.Forms
{
    partial class frmSuCo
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
            cboTrangThai = new ComboBox();
            btnHuyBo = new Button();
            numChiPhi = new NumericUpDown();
            btnLuu = new Button();
            dtpNgayBao = new DateTimePicker();
            btnXoa = new Button();
            txtMoTa = new TextBox();
            btnSua = new Button();
            btnThem = new Button();
            txtTieuDe = new TextBox();
            cboNguoiThue = new ComboBox();
            cboPhong = new ComboBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dgvSuCo = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            TenPhong = new DataGridViewTextBoxColumn();
            NguoiThue = new DataGridViewTextBoxColumn();
            TieuDe = new DataGridViewTextBoxColumn();
            NgayBao = new DataGridViewTextBoxColumn();
            ChiPhiSuaChua = new DataGridViewTextBoxColumn();
            MoTa = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numChiPhi).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSuCo).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(cboTrangThai);
            groupBox1.Controls.Add(btnHuyBo);
            groupBox1.Controls.Add(numChiPhi);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(dtpNgayBao);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(txtMoTa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(txtTieuDe);
            groupBox1.Controls.Add(cboNguoiThue);
            groupBox1.Controls.Add(cboPhong);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(808, 253);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sự cố";
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(432, 203);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(94, 29);
            btnXuat.TabIndex = 56;
            btnXuat.Text = "Xuất";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(168, 203);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(94, 29);
            btnTimKiem.TabIndex = 55;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(295, 203);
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
            btnThoat.Location = new Point(553, 203);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 34;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // cboTrangThai
            // 
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Items.AddRange(new object[] { "Chờ xử lý", "Đang sửa", "Đã hoàn thành" });
            cboTrangThai.Location = new Point(635, 116);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(151, 30);
            cboTrangThai.TabIndex = 13;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Location = new Point(593, 168);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(94, 29);
            btnHuyBo.TabIndex = 33;
            btnHuyBo.Text = "Hủy Bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // numChiPhi
            // 
            numChiPhi.Location = new Point(377, 117);
            numChiPhi.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numChiPhi.Name = "numChiPhi";
            numChiPhi.Size = new Size(150, 30);
            numChiPhi.TabIndex = 12;
            // 
            // btnLuu
            // 
            btnLuu.ForeColor = Color.Blue;
            btnLuu.Location = new Point(476, 168);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 32;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // dtpNgayBao
            // 
            dtpNgayBao.CustomFormat = "dd/MM/yyyy";
            dtpNgayBao.Format = DateTimePickerFormat.Custom;
            dtpNgayBao.Location = new Point(113, 114);
            dtpNgayBao.Name = "dtpNgayBao";
            dtpNgayBao.Size = new Size(156, 30);
            dtpNgayBao.TabIndex = 11;
            // 
            // btnXoa
            // 
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(354, 168);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 31;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(538, 66);
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(248, 30);
            txtMoTa.TabIndex = 10;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(230, 168);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 30;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(92, 168);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 29;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // txtTieuDe
            // 
            txtTieuDe.Location = new Point(113, 66);
            txtTieuDe.Name = "txtTieuDe";
            txtTieuDe.Size = new Size(253, 30);
            txtTieuDe.TabIndex = 9;
            // 
            // cboNguoiThue
            // 
            cboNguoiThue.FormattingEnabled = true;
            cboNguoiThue.Location = new Point(538, 24);
            cboNguoiThue.Name = "cboNguoiThue";
            cboNguoiThue.Size = new Size(248, 30);
            cboNguoiThue.TabIndex = 8;
            // 
            // cboPhong
            // 
            cboPhong.FormattingEnabled = true;
            cboPhong.Location = new Point(113, 24);
            cboPhong.Name = "cboPhong";
            cboPhong.Size = new Size(253, 30);
            cboPhong.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(538, 122);
            label7.Name = "label7";
            label7.Size = new Size(95, 22);
            label7.TabIndex = 6;
            label7.Text = "Trạng thái:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(292, 122);
            label6.Name = "label6";
            label6.Size = new Size(74, 22);
            label6.TabIndex = 5;
            label6.Text = "Chi phí:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(26, 122);
            label5.Name = "label5";
            label5.Size = new Size(91, 22);
            label5.TabIndex = 4;
            label5.Text = "Ngày báo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(418, 74);
            label4.Name = "label4";
            label4.Size = new Size(62, 22);
            label4.TabIndex = 3;
            label4.Text = "Mô tả:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 74);
            label3.Name = "label3";
            label3.Size = new Size(75, 22);
            label3.TabIndex = 2;
            label3.Text = "Tiêu đề:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(418, 32);
            label2.Name = "label2";
            label2.Size = new Size(104, 22);
            label2.TabIndex = 1;
            label2.Text = "Người thuê:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 32);
            label1.Name = "label1";
            label1.Size = new Size(64, 22);
            label1.TabIndex = 0;
            label1.Text = "Phòng:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvSuCo);
            groupBox2.Location = new Point(12, 271);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(808, 237);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Bảng sự cố";
            // 
            // dgvSuCo
            // 
            dgvSuCo.AllowUserToAddRows = false;
            dgvSuCo.AllowUserToDeleteRows = false;
            dgvSuCo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSuCo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSuCo.Columns.AddRange(new DataGridViewColumn[] { ID, TenPhong, NguoiThue, TieuDe, NgayBao, ChiPhiSuaChua, MoTa, TrangThai });
            dgvSuCo.Dock = DockStyle.Fill;
            dgvSuCo.Location = new Point(3, 26);
            dgvSuCo.MultiSelect = false;
            dgvSuCo.Name = "dgvSuCo";
            dgvSuCo.RowHeadersWidth = 51;
            dgvSuCo.Size = new Size(802, 208);
            dgvSuCo.TabIndex = 0;
            dgvSuCo.CellClick += dgvSuCo_CellClick;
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
            // NguoiThue
            // 
            NguoiThue.DataPropertyName = "NguoiThue";
            NguoiThue.HeaderText = "Người thuê";
            NguoiThue.MinimumWidth = 6;
            NguoiThue.Name = "NguoiThue";
            // 
            // TieuDe
            // 
            TieuDe.DataPropertyName = "TieuDe";
            TieuDe.HeaderText = "Tiêu đề";
            TieuDe.MinimumWidth = 6;
            TieuDe.Name = "TieuDe";
            // 
            // NgayBao
            // 
            NgayBao.DataPropertyName = "NgayBao";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.Blue;
            dataGridViewCellStyle5.Format = "dd/MM/yyyy";
            NgayBao.DefaultCellStyle = dataGridViewCellStyle5;
            NgayBao.HeaderText = "Ngày báo";
            NgayBao.MinimumWidth = 6;
            NgayBao.Name = "NgayBao";
            // 
            // ChiPhiSuaChua
            // 
            ChiPhiSuaChua.DataPropertyName = "ChiPhiSuaChua";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = Color.Blue;
            dataGridViewCellStyle6.Format = "N0";
            ChiPhiSuaChua.DefaultCellStyle = dataGridViewCellStyle6;
            ChiPhiSuaChua.HeaderText = "Chi phí";
            ChiPhiSuaChua.MinimumWidth = 6;
            ChiPhiSuaChua.Name = "ChiPhiSuaChua";
            // 
            // MoTa
            // 
            MoTa.DataPropertyName = "MoTa";
            MoTa.HeaderText = "Mô tả";
            MoTa.MinimumWidth = 6;
            MoTa.Name = "MoTa";
            // 
            // TrangThai
            // 
            TrangThai.DataPropertyName = "TrangThai";
            TrangThai.HeaderText = "Trạng thái";
            TrangThai.MinimumWidth = 6;
            TrangThai.Name = "TrangThai";
            // 
            // frmSuCo
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(832, 520);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmSuCo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sự cố";
            Load += frmSuCo_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numChiPhi).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSuCo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private ComboBox cboPhong;
        private ComboBox cboTrangThai;
        private NumericUpDown numChiPhi;
        private DateTimePicker dtpNgayBao;
        private TextBox txtMoTa;
        private TextBox txtTieuDe;
        private ComboBox cboNguoiThue;
        private DataGridView dgvSuCo;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn TenPhong;
        private DataGridViewTextBoxColumn NguoiThue;
        private DataGridViewTextBoxColumn TieuDe;
        private DataGridViewTextBoxColumn NgayBao;
        private DataGridViewTextBoxColumn ChiPhiSuaChua;
        private DataGridViewTextBoxColumn MoTa;
        private DataGridViewTextBoxColumn TrangThai;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Button btnXuat;
        private Button btnTimKiem;
        private Button btnNhap;
    }
}