namespace QuanLiPhongTroTheoThang.Forms
{
    partial class frmHoaDon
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
            dgvHoaDon = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            colTenPhong = new DataGridViewTextBoxColumn();
            colNguoiThue = new DataGridViewTextBoxColumn();
            colNgayLap = new DataGridViewTextBoxColumn();
            colHanDong = new DataGridViewTextBoxColumn();
            colTongTien = new DataGridViewTextBoxColumn();
            XemChiTiet = new DataGridViewLinkColumn();
            colTrangThai = new DataGridViewLinkColumn();
            btnXuat = new Button();
            btnThoat = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnInHoaDon = new Button();
            btnLapHoadon = new Button();
            btnNhap = new Button();
            label1 = new Label();
            dtpThangNam = new DateTimePicker();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvHoaDon);
            groupBox1.Location = new Point(12, 63);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1102, 317);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh sách hóa đơn";
            // 
            // dgvHoaDon
            // 
            dgvHoaDon.AllowUserToAddRows = false;
            dgvHoaDon.AllowUserToDeleteRows = false;
            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoaDon.Columns.AddRange(new DataGridViewColumn[] { ID, colTenPhong, colNguoiThue, colNgayLap, colHanDong, colTongTien, XemChiTiet, colTrangThai });
            dgvHoaDon.Dock = DockStyle.Fill;
            dgvHoaDon.Location = new Point(3, 26);
            dgvHoaDon.Name = "dgvHoaDon";
            dgvHoaDon.RowHeadersWidth = 51;
            dgvHoaDon.Size = new Size(1096, 288);
            dgvHoaDon.TabIndex = 0;
            dgvHoaDon.CellContentClick += dgvHoaDon_CellContentClick;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "Mã HĐ";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            // 
            // colTenPhong
            // 
            colTenPhong.DataPropertyName = "TenPhong";
            colTenPhong.HeaderText = "Tên phòng";
            colTenPhong.MinimumWidth = 6;
            colTenPhong.Name = "colTenPhong";
            // 
            // colNguoiThue
            // 
            colNguoiThue.DataPropertyName = "NguoiThue";
            colNguoiThue.HeaderText = "Người thuê";
            colNguoiThue.MinimumWidth = 6;
            colNguoiThue.Name = "colNguoiThue";
            // 
            // colNgayLap
            // 
            colNgayLap.DataPropertyName = "NgayLap";
            colNgayLap.HeaderText = "Ngày lập";
            colNgayLap.MinimumWidth = 6;
            colNgayLap.Name = "colNgayLap";
            // 
            // colHanDong
            // 
            colHanDong.DataPropertyName = "HanDong";
            colHanDong.HeaderText = "Hạn đóng";
            colHanDong.MinimumWidth = 6;
            colHanDong.Name = "colHanDong";
            // 
            // colTongTien
            // 
            colTongTien.DataPropertyName = "TongThanhTien";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Blue;
            dataGridViewCellStyle1.Format = "N0";
            colTongTien.DefaultCellStyle = dataGridViewCellStyle1;
            colTongTien.HeaderText = "Tổng tiền";
            colTongTien.MinimumWidth = 6;
            colTongTien.Name = "colTongTien";
            // 
            // XemChiTiet
            // 
            XemChiTiet.HeaderText = "Xem chi tiết";
            XemChiTiet.MinimumWidth = 6;
            XemChiTiet.Name = "XemChiTiet";
            XemChiTiet.Resizable = DataGridViewTriState.True;
            XemChiTiet.SortMode = DataGridViewColumnSortMode.Automatic;
            XemChiTiet.Text = "Xem chi tiết";
            XemChiTiet.UseColumnTextForLinkValue = true;
            // 
            // colTrangThai
            // 
            colTrangThai.DataPropertyName = "TrangThaiThanhToan";
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.LinkBehavior = LinkBehavior.HoverUnderline;
            colTrangThai.MinimumWidth = 6;
            colTrangThai.Name = "colTrangThai";
            colTrangThai.Resizable = DataGridViewTriState.True;
            colTrangThai.SortMode = DataGridViewColumnSortMode.Automatic;
            colTrangThai.TrackVisitedState = false;
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(528, 408);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(135, 34);
            btnXuat.TabIndex = 14;
            btnXuat.Text = "Xuất Excel...";
            btnXuat.UseVisualStyleBackColor = true;
            btnXuat.Click += btnXuatExcel_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(648, 469);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(87, 34);
            btnThoat.TabIndex = 12;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnXoa
            // 
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(459, 469);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(87, 34);
            btnXoa.TabIndex = 11;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnSua_Click;
            // 
            // btnSua
            // 
            btnSua.ForeColor = SystemColors.ActiveCaptionText;
            btnSua.Location = new Point(272, 469);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(87, 34);
            btnSua.TabIndex = 10;
            btnSua.Text = "Sửa...";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnInHoaDon
            // 
            btnInHoaDon.Location = new Point(352, 408);
            btnInHoaDon.Name = "btnInHoaDon";
            btnInHoaDon.Size = new Size(119, 34);
            btnInHoaDon.TabIndex = 9;
            btnInHoaDon.Text = "In hóa đơn...";
            btnInHoaDon.UseVisualStyleBackColor = true;
            // 
            // btnLapHoadon
            // 
            btnLapHoadon.ForeColor = Color.Blue;
            btnLapHoadon.Location = new Point(122, 408);
            btnLapHoadon.Name = "btnLapHoadon";
            btnLapHoadon.Size = new Size(162, 34);
            btnLapHoadon.TabIndex = 8;
            btnLapHoadon.Text = "Lập hóa đơn mới...";
            btnLapHoadon.UseVisualStyleBackColor = true;
            btnLapHoadon.Click += btnLapHoadon_Click;
            // 
            // btnNhap
            // 
            btnNhap.Location = new Point(703, 408);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(117, 32);
            btnNhap.TabIndex = 26;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = true;
            btnNhap.Click += btnNhap_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 23);
            label1.Name = "label1";
            label1.Size = new Size(91, 22);
            label1.TabIndex = 28;
            label1.Text = "Tìm kiếm:";
            // 
            // dtpThangNam
            // 
            dtpThangNam.CustomFormat = "MM/yyyy";
            dtpThangNam.Format = DateTimePickerFormat.Custom;
            dtpThangNam.Location = new Point(122, 17);
            dtpThangNam.Name = "dtpThangNam";
            dtpThangNam.ShowUpDown = true;
            dtpThangNam.Size = new Size(250, 30);
            dtpThangNam.TabIndex = 29;
            dtpThangNam.ValueChanged += dtpThangNam_ValueChanged;
            // 
            // frmHoaDon
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1131, 524);
            Controls.Add(dtpThangNam);
            Controls.Add(label1);
            Controls.Add(btnNhap);
            Controls.Add(btnXuat);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnInHoaDon);
            Controls.Add(btnLapHoadon);
            Controls.Add(groupBox1);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmHoaDon";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hóa đơn";
            Load += frmHoaDon_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private DataGridView dgvHoaDon;
        private Button btnXuat;
        private Button btnThoat;
        private Button btnXoa;
        private Button btnSua;
        private Button btnInHoaDon;
        private Button btnLapHoadon;
        private Button btnNhap;
        private Label label1;
        private DateTimePicker dtpThangNam;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn colTenPhong;
        private DataGridViewTextBoxColumn colNguoiThue;
        private DataGridViewTextBoxColumn colNgayLap;
        private DataGridViewTextBoxColumn colHanDong;
        private DataGridViewTextBoxColumn colTongTien;
        private DataGridViewLinkColumn XemChiTiet;
        private DataGridViewLinkColumn colTrangThai;
    }
}