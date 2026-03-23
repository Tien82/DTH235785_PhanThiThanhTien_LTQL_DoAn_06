namespace QuanLiPhongTroTheoThang.Forms
{
    partial class frmNguoiThue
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            txtMatKhau = new TextBox();
            txtTenDangNhap = new TextBox();
            label8 = new Label();
            label7 = new Label();
            txtNgheNghiep = new TextBox();
            label6 = new Label();
            btnXuat = new Button();
            btnTimKiem = new Button();
            btnNhap = new Button();
            btnLapHopDong = new Button();
            btnThoat = new Button();
            txtSoDienThoai = new TextBox();
            btnHuyBo = new Button();
            txtCCCD = new TextBox();
            btnLuu = new Button();
            txtQueQuan = new TextBox();
            btnXoa = new Button();
            txtHoVaTen = new TextBox();
            btnSua = new Button();
            btnThem = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            groupBox3 = new GroupBox();
            radNu = new RadioButton();
            radNam = new RadioButton();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dgvNguoiThue = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            HoTenNguoiThue = new DataGridViewTextBoxColumn();
            GioiTinh = new DataGridViewTextBoxColumn();
            NgheNghiep = new DataGridViewTextBoxColumn();
            QueQuan = new DataGridViewTextBoxColumn();
            CCCD = new DataGridViewTextBoxColumn();
            SDT = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNguoiThue).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtMatKhau);
            groupBox1.Controls.Add(txtTenDangNhap);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txtNgheNghiep);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(btnLapHopDong);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(txtSoDienThoai);
            groupBox1.Controls.Add(btnHuyBo);
            groupBox1.Controls.Add(txtCCCD);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(txtQueQuan);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(txtHoVaTen);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 16);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(953, 259);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin người thuê";
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(578, 146);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PasswordChar = '*';
            txtMatKhau.Size = new Size(154, 30);
            txtMatKhau.TabIndex = 62;
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Location = new Point(178, 146);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(222, 30);
            txtTenDangNhap.TabIndex = 61;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(458, 156);
            label8.Name = "label8";
            label8.Size = new Size(111, 22);
            label8.TabIndex = 60;
            label8.Text = "Mật khẩu(*):";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(19, 156);
            label7.Name = "label7";
            label7.Size = new Size(153, 22);
            label7.TabIndex = 59;
            label7.Text = "Tên đăng nhập(*):";
            // 
            // txtNgheNghiep
            // 
            txtNgheNghiep.Location = new Point(578, 103);
            txtNgheNghiep.Name = "txtNgheNghiep";
            txtNgheNghiep.Size = new Size(154, 30);
            txtNgheNghiep.TabIndex = 58;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(458, 111);
            label6.Name = "label6";
            label6.Size = new Size(114, 22);
            label6.TabIndex = 57;
            label6.Text = "Nghề nghiệp:";
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(764, 149);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(160, 29);
            btnXuat.TabIndex = 56;
            btnXuat.Text = "Xuất";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(764, 66);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(160, 29);
            btnTimKiem.TabIndex = 55;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(764, 103);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(160, 29);
            btnNhap.TabIndex = 54;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // btnLapHopDong
            // 
            btnLapHopDong.Location = new Point(764, 31);
            btnLapHopDong.Name = "btnLapHopDong";
            btnLapHopDong.Size = new Size(160, 29);
            btnLapHopDong.TabIndex = 23;
            btnLapHopDong.Text = "Lập hợp đồng";
            btnLapHopDong.UseVisualStyleBackColor = true;
            btnLapHopDong.Click += btnLapHopDong_Click;
            // 
            // btnThoat
            // 
            btnThoat.ForeColor = SystemColors.ActiveCaptionText;
            btnThoat.Location = new Point(639, 213);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 22;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.Location = new Point(578, 63);
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(154, 30);
            txtSoDienThoai.TabIndex = 9;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Location = new Point(509, 213);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(94, 29);
            btnHuyBo.TabIndex = 21;
            btnHuyBo.Text = "Hủy Bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // txtCCCD
            // 
            txtCCCD.Location = new Point(578, 27);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.Size = new Size(154, 30);
            txtCCCD.TabIndex = 8;
            // 
            // btnLuu
            // 
            btnLuu.ForeColor = Color.Blue;
            btnLuu.Location = new Point(398, 213);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 20;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // txtQueQuan
            // 
            txtQueQuan.Location = new Point(178, 102);
            txtQueQuan.Name = "txtQueQuan";
            txtQueQuan.Size = new Size(222, 30);
            txtQueQuan.TabIndex = 7;
            // 
            // btnXoa
            // 
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(272, 213);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 19;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // txtHoVaTen
            // 
            txtHoVaTen.Location = new Point(178, 26);
            txtHoVaTen.Name = "txtHoVaTen";
            txtHoVaTen.Size = new Size(222, 30);
            txtHoVaTen.TabIndex = 6;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(151, 213);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 18;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(40, 213);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 17;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(458, 69);
            label5.Name = "label5";
            label5.Size = new Size(76, 22);
            label5.TabIndex = 5;
            label5.Text = "SDT(*):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(458, 34);
            label4.Name = "label4";
            label4.Size = new Size(92, 22);
            label4.TabIndex = 4;
            label4.Text = "CCCD(*):";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(19, 110);
            label3.Name = "label3";
            label3.Size = new Size(90, 22);
            label3.TabIndex = 3;
            label3.Text = "Quê quán:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(radNu);
            groupBox3.Controls.Add(radNam);
            groupBox3.Location = new Point(178, 52);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(222, 44);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            // 
            // radNu
            // 
            radNu.AutoSize = true;
            radNu.Location = new Point(148, 15);
            radNu.Name = "radNu";
            radNu.Size = new Size(56, 26);
            radNu.TabIndex = 1;
            radNu.TabStop = true;
            radNu.Text = "Nữ";
            radNu.UseVisualStyleBackColor = true;
            // 
            // radNam
            // 
            radNam.AutoSize = true;
            radNam.Location = new Point(19, 13);
            radNam.Name = "radNam";
            radNam.Size = new Size(68, 26);
            radNam.TabIndex = 0;
            radNam.TabStop = true;
            radNam.Text = "Nam";
            radNam.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 69);
            label2.Name = "label2";
            label2.Size = new Size(87, 22);
            label2.TabIndex = 1;
            label2.Text = "Giới tính:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 35);
            label1.Name = "label1";
            label1.Size = new Size(115, 22);
            label1.TabIndex = 0;
            label1.Text = "Họ và tên(*):";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvNguoiThue);
            groupBox2.Location = new Point(12, 298);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(953, 305);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách người thuê";
            // 
            // dgvNguoiThue
            // 
            dgvNguoiThue.AllowUserToAddRows = false;
            dgvNguoiThue.AllowUserToDeleteRows = false;
            dgvNguoiThue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNguoiThue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNguoiThue.Columns.AddRange(new DataGridViewColumn[] { colID, HoTenNguoiThue, GioiTinh, NgheNghiep, QueQuan, CCCD, SDT });
            dgvNguoiThue.Dock = DockStyle.Fill;
            dgvNguoiThue.Location = new Point(3, 26);
            dgvNguoiThue.MultiSelect = false;
            dgvNguoiThue.Name = "dgvNguoiThue";
            dgvNguoiThue.RowHeadersWidth = 51;
            dgvNguoiThue.Size = new Size(947, 276);
            dgvNguoiThue.TabIndex = 0;
            dgvNguoiThue.CellClick += dgvNguoiThue_CellClick;
            // 
            // colID
            // 
            colID.DataPropertyName = "ID";
            colID.HeaderText = "ID";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            // 
            // HoTenNguoiThue
            // 
            HoTenNguoiThue.DataPropertyName = "HoVaTen";
            HoTenNguoiThue.HeaderText = "Họ và tên";
            HoTenNguoiThue.MinimumWidth = 6;
            HoTenNguoiThue.Name = "HoTenNguoiThue";
            // 
            // GioiTinh
            // 
            GioiTinh.DataPropertyName = "GioiTinh";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            GioiTinh.DefaultCellStyle = dataGridViewCellStyle1;
            GioiTinh.HeaderText = "Giới tính";
            GioiTinh.MinimumWidth = 6;
            GioiTinh.Name = "GioiTinh";
            // 
            // NgheNghiep
            // 
            NgheNghiep.DataPropertyName = "NgheNghiep";
            NgheNghiep.HeaderText = "Nghề nghiệp";
            NgheNghiep.MinimumWidth = 6;
            NgheNghiep.Name = "NgheNghiep";
            // 
            // QueQuan
            // 
            QueQuan.DataPropertyName = "QueQuan";
            QueQuan.HeaderText = "Quê quán";
            QueQuan.MinimumWidth = 6;
            QueQuan.Name = "QueQuan";
            // 
            // CCCD
            // 
            CCCD.DataPropertyName = "CCCD";
            CCCD.HeaderText = "CCCD";
            CCCD.MinimumWidth = 6;
            CCCD.Name = "CCCD";
            // 
            // SDT
            // 
            SDT.DataPropertyName = "SoDienThoai";
            SDT.HeaderText = "SDT";
            SDT.MinimumWidth = 6;
            SDT.Name = "SDT";
            // 
            // frmNguoiThue
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(977, 639);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmNguoiThue";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Người thuê";
            Load += frmNguoiThue_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNguoiThue).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label label2;
        private Label label1;
        private Label label3;
        private GroupBox groupBox3;
        private Label label5;
        private Label label4;
        private TextBox txtSoDienThoai;
        private TextBox txtCCCD;
        private TextBox txtQueQuan;
        private TextBox txtHoVaTen;
        private RadioButton radNu;
        private RadioButton radNam;
        private DataGridView dgvNguoiThue;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Button btnLapHopDong;
        private Button btnXuat;
        private Button btnTimKiem;
        private Button btnNhap;
        private TextBox txtNgheNghiep;
        private Label label6;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn HoTenNguoiThue;
        private DataGridViewTextBoxColumn GioiTinh;
        private DataGridViewTextBoxColumn NgheNghiep;
        private DataGridViewTextBoxColumn QueQuan;
        private DataGridViewTextBoxColumn CCCD;
        private DataGridViewTextBoxColumn SDT;
        private TextBox txtMatKhau;
        private TextBox txtTenDangNhap;
        private Label label8;
        private Label label7;
    }
}