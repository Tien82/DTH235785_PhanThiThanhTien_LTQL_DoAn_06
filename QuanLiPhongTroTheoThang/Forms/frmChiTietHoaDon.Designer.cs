namespace QuanLiPhongTroTheoThang.Forms
{
    partial class frmChiTietHoaDon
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            txtGhiChu = new TextBox();
            label10 = new Label();
            dtpHanDong = new DateTimePicker();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            dtpNgayLap = new DateTimePicker();
            cboPhong = new ComboBox();
            groupBox2 = new GroupBox();
            numDonGia = new NumericUpDown();
            label9 = new Label();
            numSoLuongSuDung = new NumericUpDown();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            btnXoaDichVu = new Button();
            btnXacNhanDichVu = new Button();
            numSoLuongMoi = new NumericUpDown();
            numSoLuongCu = new NumericUpDown();
            cboDichVu = new ComboBox();
            groupBox3 = new GroupBox();
            dgvChiTietHoaDon = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            TenDichVu = new DataGridViewTextBoxColumn();
            SoLuongCu = new DataGridViewTextBoxColumn();
            SoLuongMoi = new DataGridViewTextBoxColumn();
            SoLuongSuDung = new DataGridViewTextBoxColumn();
            DonGiaLucThue = new DataGridViewTextBoxColumn();
            ThanhTien = new DataGridViewTextBoxColumn();
            btnThoat = new Button();
            btnInHoaDon = new Button();
            btnLuuHoaDon = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDonGia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongSuDung).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongMoi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongCu).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHoaDon).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtGhiChu);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(dtpHanDong);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(dtpNgayLap);
            groupBox1.Controls.Add(cboPhong);
            groupBox1.Location = new Point(12, 11);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(874, 154);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin hóa đơn";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(625, 36);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(198, 30);
            txtGhiChu.TabIndex = 10;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(476, 37);
            label10.Name = "label10";
            label10.Size = new Size(146, 22);
            label10.TabIndex = 9;
            label10.Text = "Ghi chú hóa đơn:";
            // 
            // dtpHanDong
            // 
            dtpHanDong.Format = DateTimePickerFormat.Custom;
            dtpHanDong.Location = new Point(625, 72);
            dtpHanDong.Name = "dtpHanDong";
            dtpHanDong.Size = new Size(198, 30);
            dtpHanDong.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(479, 78);
            label4.Name = "label4";
            label4.Size = new Size(91, 22);
            label4.TabIndex = 5;
            label4.Text = "Hạn đóng:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 78);
            label3.Name = "label3";
            label3.Size = new Size(87, 22);
            label3.TabIndex = 4;
            label3.Text = "Ngày lập:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 37);
            label2.Name = "label2";
            label2.Size = new Size(87, 22);
            label2.TabIndex = 3;
            label2.Text = "Phòng(*):";
            // 
            // dtpNgayLap
            // 
            dtpNgayLap.Format = DateTimePickerFormat.Custom;
            dtpNgayLap.Location = new Point(208, 72);
            dtpNgayLap.Name = "dtpNgayLap";
            dtpNgayLap.Size = new Size(227, 30);
            dtpNgayLap.TabIndex = 1;
            // 
            // cboPhong
            // 
            cboPhong.FormattingEnabled = true;
            cboPhong.Location = new Point(208, 29);
            cboPhong.Name = "cboPhong";
            cboPhong.Size = new Size(227, 30);
            cboPhong.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(numDonGia);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(numSoLuongSuDung);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(btnXoaDichVu);
            groupBox2.Controls.Add(btnXacNhanDichVu);
            groupBox2.Controls.Add(numSoLuongMoi);
            groupBox2.Controls.Add(numSoLuongCu);
            groupBox2.Controls.Add(cboDichVu);
            groupBox2.Location = new Point(12, 185);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(874, 194);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin chi tiết hóa đơn";
            // 
            // numDonGia
            // 
            numDonGia.Location = new Point(429, 36);
            numDonGia.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numDonGia.Name = "numDonGia";
            numDonGia.Size = new Size(141, 30);
            numDonGia.TabIndex = 12;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(316, 44);
            label9.Name = "label9";
            label9.Size = new Size(79, 22);
            label9.TabIndex = 11;
            label9.Text = "Đơn giá:";
            // 
            // numSoLuongSuDung
            // 
            numSoLuongSuDung.Location = new Point(754, 90);
            numSoLuongSuDung.Name = "numSoLuongSuDung";
            numSoLuongSuDung.Size = new Size(97, 30);
            numSoLuongSuDung.TabIndex = 10;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(594, 98);
            label8.Name = "label8";
            label8.Size = new Size(154, 22);
            label8.TabIndex = 9;
            label8.Text = "Số lượng sử dụng:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(316, 92);
            label7.Name = "label7";
            label7.Size = new Size(103, 22);
            label7.TabIndex = 8;
            label7.Text = "Chỉ số mới:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(36, 92);
            label6.Name = "label6";
            label6.Size = new Size(90, 22);
            label6.TabIndex = 7;
            label6.Text = "Chỉ số cũ:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.Control;
            label5.Location = new Point(36, 44);
            label5.Name = "label5";
            label5.Size = new Size(78, 22);
            label5.TabIndex = 6;
            label5.Text = "Dịch vụ:";
            // 
            // btnXoaDichVu
            // 
            btnXoaDichVu.ForeColor = Color.Red;
            btnXoaDichVu.Location = new Point(546, 138);
            btnXoaDichVu.Name = "btnXoaDichVu";
            btnXoaDichVu.Size = new Size(128, 39);
            btnXoaDichVu.TabIndex = 5;
            btnXoaDichVu.Text = "Xóa dịch vụ";
            btnXoaDichVu.UseVisualStyleBackColor = true;
            btnXoaDichVu.Click += btnXoaDichVu_Click;
            // 
            // btnXacNhanDichVu
            // 
            btnXacNhanDichVu.ForeColor = Color.Blue;
            btnXacNhanDichVu.Location = new Point(243, 138);
            btnXacNhanDichVu.Name = "btnXacNhanDichVu";
            btnXacNhanDichVu.Size = new Size(176, 39);
            btnXacNhanDichVu.TabIndex = 4;
            btnXacNhanDichVu.Text = "Xác nhận dịch vụ";
            btnXacNhanDichVu.UseVisualStyleBackColor = true;
            btnXacNhanDichVu.Click += btnXacNhanDichVu_Click;
            // 
            // numSoLuongMoi
            // 
            numSoLuongMoi.Location = new Point(429, 88);
            numSoLuongMoi.Name = "numSoLuongMoi";
            numSoLuongMoi.Size = new Size(141, 30);
            numSoLuongMoi.TabIndex = 2;
            numSoLuongMoi.ValueChanged += TinhSoLuongSuDung;
            // 
            // numSoLuongCu
            // 
            numSoLuongCu.Location = new Point(136, 90);
            numSoLuongCu.Name = "numSoLuongCu";
            numSoLuongCu.Size = new Size(150, 30);
            numSoLuongCu.TabIndex = 1;
            numSoLuongCu.ValueChanged += TinhSoLuongSuDung;
            // 
            // cboDichVu
            // 
            cboDichVu.FormattingEnabled = true;
            cboDichVu.Location = new Point(135, 36);
            cboDichVu.Name = "cboDichVu";
            cboDichVu.Size = new Size(151, 30);
            cboDichVu.TabIndex = 0;
            cboDichVu.SelectedIndexChanged += cboDichVu_SelectedIndexChanged;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dgvChiTietHoaDon);
            groupBox3.Location = new Point(12, 388);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(874, 244);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            // 
            // dgvChiTietHoaDon
            // 
            dgvChiTietHoaDon.AllowUserToAddRows = false;
            dgvChiTietHoaDon.AllowUserToDeleteRows = false;
            dgvChiTietHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTietHoaDon.Columns.AddRange(new DataGridViewColumn[] { ID, TenDichVu, SoLuongCu, SoLuongMoi, SoLuongSuDung, DonGiaLucThue, ThanhTien });
            dgvChiTietHoaDon.Dock = DockStyle.Fill;
            dgvChiTietHoaDon.Location = new Point(3, 26);
            dgvChiTietHoaDon.MultiSelect = false;
            dgvChiTietHoaDon.Name = "dgvChiTietHoaDon";
            dgvChiTietHoaDon.RowHeadersWidth = 51;
            dgvChiTietHoaDon.Size = new Size(868, 215);
            dgvChiTietHoaDon.TabIndex = 0;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            // 
            // TenDichVu
            // 
            TenDichVu.DataPropertyName = "TenDichVu";
            TenDichVu.HeaderText = "Tên dịch vụ";
            TenDichVu.MinimumWidth = 6;
            TenDichVu.Name = "TenDichVu";
            // 
            // SoLuongCu
            // 
            SoLuongCu.DataPropertyName = "SoLuongCu";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            SoLuongCu.DefaultCellStyle = dataGridViewCellStyle1;
            SoLuongCu.HeaderText = "Chỉ số cũ";
            SoLuongCu.MinimumWidth = 6;
            SoLuongCu.Name = "SoLuongCu";
            // 
            // SoLuongMoi
            // 
            SoLuongMoi.DataPropertyName = "SoLuongMoi";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.ForeColor = Color.Lime;
            SoLuongMoi.DefaultCellStyle = dataGridViewCellStyle2;
            SoLuongMoi.HeaderText = "Chỉ số mới";
            SoLuongMoi.MinimumWidth = 6;
            SoLuongMoi.Name = "SoLuongMoi";
            // 
            // SoLuongSuDung
            // 
            SoLuongSuDung.DataPropertyName = "SoLuongSuDung";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            SoLuongSuDung.DefaultCellStyle = dataGridViewCellStyle3;
            SoLuongSuDung.HeaderText = "Số lượng sử dụng";
            SoLuongSuDung.MinimumWidth = 6;
            SoLuongSuDung.Name = "SoLuongSuDung";
            // 
            // DonGiaLucThue
            // 
            DonGiaLucThue.DataPropertyName = "DonGiaLucThue";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.Format = "N0";
            DonGiaLucThue.DefaultCellStyle = dataGridViewCellStyle4;
            DonGiaLucThue.HeaderText = "Đơn giá lúc thuê";
            DonGiaLucThue.MinimumWidth = 6;
            DonGiaLucThue.Name = "DonGiaLucThue";
            // 
            // ThanhTien
            // 
            ThanhTien.DataPropertyName = "ThanhTien";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.Blue;
            dataGridViewCellStyle5.Format = "N0";
            ThanhTien.DefaultCellStyle = dataGridViewCellStyle5;
            ThanhTien.HeaderText = "Thành tiền";
            ThanhTien.MinimumWidth = 6;
            ThanhTien.Name = "ThanhTien";
            // 
            // btnThoat
            // 
            btnThoat.ForeColor = Color.Red;
            btnThoat.Location = new Point(606, 656);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 9;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnInHoaDon
            // 
            btnInHoaDon.Location = new Point(465, 656);
            btnInHoaDon.Name = "btnInHoaDon";
            btnInHoaDon.Size = new Size(117, 29);
            btnInHoaDon.TabIndex = 8;
            btnInHoaDon.Text = "In hóa đơn...";
            btnInHoaDon.UseVisualStyleBackColor = true;
            // 
            // btnLuuHoaDon
            // 
            btnLuuHoaDon.ForeColor = Color.Blue;
            btnLuuHoaDon.Location = new Point(299, 656);
            btnLuuHoaDon.Name = "btnLuuHoaDon";
            btnLuuHoaDon.Size = new Size(148, 29);
            btnLuuHoaDon.TabIndex = 7;
            btnLuuHoaDon.Text = "Lưu hóa đơn...";
            btnLuuHoaDon.UseVisualStyleBackColor = true;
            btnLuuHoaDon.Click += btnLuuHoaDon_Click;
            // 
            // frmChiTietHoaDon
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(964, 687);
            Controls.Add(btnThoat);
            Controls.Add(btnInHoaDon);
            Controls.Add(btnLuuHoaDon);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmChiTietHoaDon";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chi tiết hóa đơn";
            Load += frmChiTietHoaDon_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDonGia).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongSuDung).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongMoi).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongCu).EndInit();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHoaDon).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private ComboBox cboPhong;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private DateTimePicker dateTimePicker2;
        private DateTimePicker dtpNgayLap;
        private Button btnXoaDichVu;
        private Button btnXacNhanDichVu;
        private NumericUpDown numericUpDown3;
        private NumericUpDown numSoLuongMoi;
        private NumericUpDown numSoLuongCu;
        private ComboBox cboDichVu;
        private DataGridView dgvChiTietHoaDon;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private DateTimePicker dtpHanDong;
        private NumericUpDown numSoLuongSuDung;
        private NumericUpDown numDonGia;
        private Label label9;
        private Button btnThoat;
        private Button btnInHoaDon;
        private Button btnLuuHoaDon;
        private TextBox txtGhiChu;
        private Label label10;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn TenDichVu;
        private DataGridViewTextBoxColumn SoLuongCu;
        private DataGridViewTextBoxColumn SoLuongMoi;
        private DataGridViewTextBoxColumn SoLuongSuDung;
        private DataGridViewTextBoxColumn DonGiaLucThue;
        private DataGridViewTextBoxColumn ThanhTien;
    }
}