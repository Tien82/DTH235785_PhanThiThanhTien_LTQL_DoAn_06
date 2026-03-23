namespace QuanLiPhongTroTheoThang.Forms
{
    partial class frmKhuVuc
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
            dgvKhuVuc = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            TenKhuVuc = new DataGridViewTextBoxColumn();
            MoTa = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            btnXuat = new Button();
            btnTimKiem = new Button();
            btnNhap = new Button();
            btnThoat = new Button();
            btnHuyBo = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            txtMoTa = new TextBox();
            txtTenLoai = new TextBox();
            btnThem = new Button();
            label1 = new Label();
            label2 = new Label();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhuVuc).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvKhuVuc);
            groupBox2.Dock = DockStyle.Bottom;
            groupBox2.Font = new Font("Times New Roman", 12F);
            groupBox2.Location = new Point(0, 199);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(784, 251);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách khu vực";
            // 
            // dgvKhuVuc
            // 
            dgvKhuVuc.AllowUserToAddRows = false;
            dgvKhuVuc.AllowUserToDeleteRows = false;
            dgvKhuVuc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhuVuc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhuVuc.Columns.AddRange(new DataGridViewColumn[] { colID, TenKhuVuc, MoTa });
            dgvKhuVuc.Dock = DockStyle.Fill;
            dgvKhuVuc.Location = new Point(3, 26);
            dgvKhuVuc.MultiSelect = false;
            dgvKhuVuc.Name = "dgvKhuVuc";
            dgvKhuVuc.RowHeadersWidth = 51;
            dgvKhuVuc.Size = new Size(778, 222);
            dgvKhuVuc.TabIndex = 0;
            // 
            // colID
            // 
            colID.DataPropertyName = "colID";
            colID.HeaderText = "ID";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            // 
            // TenKhuVuc
            // 
            TenKhuVuc.DataPropertyName = "TenKhuVuc";
            TenKhuVuc.HeaderText = "Tên Khu Vực";
            TenKhuVuc.MinimumWidth = 6;
            TenKhuVuc.Name = "TenKhuVuc";
            // 
            // MoTa
            // 
            MoTa.DataPropertyName = "MoTa";
            MoTa.HeaderText = "Mô Tả";
            MoTa.MinimumWidth = 6;
            MoTa.Name = "MoTa";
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
            groupBox1.Controls.Add(txtMoTa);
            groupBox1.Controls.Add(txtTenLoai);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Font = new Font("Times New Roman", 12F);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(784, 176);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin chung";
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(635, 134);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(94, 29);
            btnXuat.TabIndex = 56;
            btnXuat.Text = "Xuất";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(403, 134);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(94, 29);
            btnTimKiem.TabIndex = 55;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(514, 134);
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
            btnThoat.Location = new Point(635, 82);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 16;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Location = new Point(514, 82);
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
            btnLuu.Location = new Point(403, 82);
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
            btnXoa.Location = new Point(635, 35);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 13;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(514, 35);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 12;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(178, 86);
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(211, 30);
            txtMoTa.TabIndex = 10;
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
            btnThem.Location = new Point(403, 35);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 3;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(38, 47);
            label1.Name = "label1";
            label1.Size = new Size(113, 22);
            label1.TabIndex = 0;
            label1.Text = "Tên khu vực:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(38, 89);
            label2.Name = "label2";
            label2.Size = new Size(62, 22);
            label2.TabIndex = 1;
            label2.Text = "Mô tả:";
            // 
            // frmKhuVuc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 450);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmKhuVuc";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Khu Vực";
            Load += frmKhuVuc_Load;
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKhuVuc).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private DataGridView dgvKhuVuc;
        private GroupBox groupBox1;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private TextBox txtMoTa;
        private TextBox txtTenLoai;
        private Button btnThem;
        private Label label1;
        private Label label2;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn TenKhuVuc;
        private DataGridViewTextBoxColumn MoTa;
        private Button btnXuat;
        private Button btnTimKiem;
        private Button btnNhap;
    }
}