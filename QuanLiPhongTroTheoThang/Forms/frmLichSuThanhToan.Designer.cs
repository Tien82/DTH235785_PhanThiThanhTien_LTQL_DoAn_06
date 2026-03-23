namespace QuanLiPhongTroTheoThang.Forms
{
    partial class frmLichSuThanhToan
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
            groupBox3 = new GroupBox();
            dataGridView1 = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            NgayGiaoDich = new DataGridViewTextBoxColumn();
            SoTien = new DataGridViewTextBoxColumn();
            HinhThuc = new DataGridViewTextBoxColumn();
            GhiChu = new DataGridViewTextBoxColumn();
            groupBox2 = new GroupBox();
            btnXuat = new Button();
            btnXoa = new Button();
            btnNhap = new Button();
            btnTimKiem = new Button();
            btnThoat = new Button();
            btnHuyBo = new Button();
            btnLuu = new Button();
            btnSua = new Button();
            btnThem = new Button();
            txtGhiChu = new TextBox();
            cboHinhThuc = new ComboBox();
            numSoTienThu = new NumericUpDown();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoTienThu).BeginInit();
            SuspendLayout();
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dataGridView1);
            groupBox3.Location = new Point(2, 233);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(767, 235);
            groupBox3.TabIndex = 18;
            groupBox3.TabStop = false;
            groupBox3.Text = "Lịch sử thanh toán";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colID, NgayGiaoDich, SoTien, HinhThuc, GhiChu });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 26);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(761, 206);
            dataGridView1.TabIndex = 0;
            // 
            // colID
            // 
            colID.DataPropertyName = "ID";
            colID.HeaderText = "ID";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            // 
            // NgayGiaoDich
            // 
            NgayGiaoDich.DataPropertyName = "NgayGiaoDich";
            NgayGiaoDich.HeaderText = "Ngày giao dịch";
            NgayGiaoDich.MinimumWidth = 6;
            NgayGiaoDich.Name = "NgayGiaoDich";
            // 
            // SoTien
            // 
            SoTien.DataPropertyName = "SoTien";
            SoTien.HeaderText = "Số tiền";
            SoTien.MinimumWidth = 6;
            SoTien.Name = "SoTien";
            // 
            // HinhThuc
            // 
            HinhThuc.DataPropertyName = "HinhThuc";
            HinhThuc.HeaderText = "Hình thức";
            HinhThuc.MinimumWidth = 6;
            HinhThuc.Name = "HinhThuc";
            // 
            // GhiChu
            // 
            GhiChu.DataPropertyName = "GhiChu";
            GhiChu.HeaderText = "Ghi chú";
            GhiChu.MinimumWidth = 6;
            GhiChu.Name = "GhiChu";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnXuat);
            groupBox2.Controls.Add(btnXoa);
            groupBox2.Controls.Add(btnNhap);
            groupBox2.Controls.Add(btnTimKiem);
            groupBox2.Controls.Add(btnThoat);
            groupBox2.Controls.Add(btnHuyBo);
            groupBox2.Controls.Add(btnLuu);
            groupBox2.Controls.Add(btnSua);
            groupBox2.Controls.Add(btnThem);
            groupBox2.Controls.Add(txtGhiChu);
            groupBox2.Controls.Add(cboHinhThuc);
            groupBox2.Controls.Add(numSoTienThu);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(2, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(767, 215);
            groupBox2.TabIndex = 17;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin lịch sử thanh toán";
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(607, 153);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(117, 29);
            btnXuat.TabIndex = 25;
            btnXuat.Text = "Xuất...";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnXoa
            // 
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(296, 153);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 24;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(607, 91);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(117, 29);
            btnNhap.TabIndex = 23;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(607, 33);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(117, 29);
            btnTimKiem.TabIndex = 22;
            btnTimKiem.Text = "Tìm Kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(446, 153);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 21;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Location = new Point(446, 91);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(94, 29);
            btnHuyBo.TabIndex = 20;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnLuu
            // 
            btnLuu.ForeColor = Color.Blue;
            btnLuu.Location = new Point(446, 33);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 19;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(296, 91);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 18;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(296, 33);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 17;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(115, 153);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(159, 30);
            txtGhiChu.TabIndex = 5;
            // 
            // cboHinhThuc
            // 
            cboHinhThuc.FormattingEnabled = true;
            cboHinhThuc.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Thẻ" });
            cboHinhThuc.Location = new Point(115, 90);
            cboHinhThuc.Name = "cboHinhThuc";
            cboHinhThuc.Size = new Size(159, 30);
            cboHinhThuc.TabIndex = 4;
            // 
            // numSoTienThu
            // 
            numSoTienThu.Location = new Point(115, 32);
            numSoTienThu.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numSoTienThu.Name = "numSoTienThu";
            numSoTienThu.Size = new Size(159, 30);
            numSoTienThu.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(10, 161);
            label3.Name = "label3";
            label3.Size = new Size(78, 22);
            label3.TabIndex = 2;
            label3.Text = "Ghi chú:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 98);
            label2.Name = "label2";
            label2.Size = new Size(93, 22);
            label2.TabIndex = 1;
            label2.Text = "Hình thức:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 40);
            label1.Name = "label1";
            label1.Size = new Size(99, 22);
            label1.TabIndex = 0;
            label1.Text = "Số tiền thu:";
            // 
            // frmLichSuThanhToan
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(801, 480);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmLichSuThanhToan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lịch Sử Thanh Toán";
            Load += frmLichSuThanhToan_Load;
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoTienThu).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox3;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn NgayGiaoDich;
        private DataGridViewTextBoxColumn SoTien;
        private DataGridViewTextBoxColumn HinhThuc;
        private DataGridViewTextBoxColumn GhiChu;
        private GroupBox groupBox2;
        private TextBox txtGhiChu;
        private ComboBox cboHinhThuc;
        private NumericUpDown numSoTienThu;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnXuat;
        private Button btnXoa;
        private Button btnNhap;
        private Button btnTimKiem;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnSua;
        private Button btnThem;
    }
}