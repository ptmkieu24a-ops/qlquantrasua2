namespace qlquantrasua2
{
    partial class frmBanHang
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txt_NhanVien = new System.Windows.Forms.TextBox();
            this.dtp_NgayLap = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.cbo_KhachHang = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_MaHD = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_XoaDong = new System.Windows.Forms.Button();
            this.btn_ThemDong = new System.Windows.Forms.Button();
            this.dgv_ChiTiet = new System.Windows.Forms.DataGridView();
            this.ColMon = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.ColDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_HuyHD = new System.Windows.Forms.Button();
            this.btn_LuuHD = new System.Windows.Forms.Button();
            this.txt_TongTien = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_ChiTiet)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txt_NhanVien);
            this.groupBox1.Controls.Add(this.dtp_NgayLap);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cbo_KhachHang);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txt_MaHD);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(348, 36);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(696, 260);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin hóa đơn";
            // 
            // txt_NhanVien
            // 
            this.txt_NhanVien.Location = new System.Drawing.Point(182, 135);
            this.txt_NhanVien.Name = "txt_NhanVien";
            this.txt_NhanVien.ReadOnly = true;
            this.txt_NhanVien.Size = new System.Drawing.Size(480, 32);
            this.txt_NhanVien.TabIndex = 14;
            // 
            // dtp_NgayLap
            // 
            this.dtp_NgayLap.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtp_NgayLap.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtp_NgayLap.Location = new System.Drawing.Point(182, 86);
            this.dtp_NgayLap.Name = "dtp_NgayLap";
            this.dtp_NgayLap.Size = new System.Drawing.Size(200, 32);
            this.dtp_NgayLap.TabIndex = 13;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(39, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 25);
            this.label2.TabIndex = 12;
            this.label2.Text = "Ngày lập";
            // 
            // cbo_KhachHang
            // 
            this.cbo_KhachHang.FormattingEnabled = true;
            this.cbo_KhachHang.Location = new System.Drawing.Point(182, 184);
            this.cbo_KhachHang.Name = "cbo_KhachHang";
            this.cbo_KhachHang.Size = new System.Drawing.Size(480, 31);
            this.cbo_KhachHang.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(39, 192);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 25);
            this.label4.TabIndex = 8;
            this.label4.Text = "Khách hàng";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(39, 143);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 25);
            this.label3.TabIndex = 6;
            this.label3.Text = "Nhân Viên";
            // 
            // txt_MaHD
            // 
            this.txt_MaHD.Location = new System.Drawing.Point(182, 37);
            this.txt_MaHD.Name = "txt_MaHD";
            this.txt_MaHD.ReadOnly = true;
            this.txt_MaHD.Size = new System.Drawing.Size(480, 32);
            this.txt_MaHD.TabIndex = 4;
            this.txt_MaHD.Text = "Tự động";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(39, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã Hóa đơn";
            // 
            // btn_XoaDong
            // 
            this.btn_XoaDong.Location = new System.Drawing.Point(12, 531);
            this.btn_XoaDong.Name = "btn_XoaDong";
            this.btn_XoaDong.Size = new System.Drawing.Size(130, 38);
            this.btn_XoaDong.TabIndex = 12;
            this.btn_XoaDong.Text = "Xóa dòng";
            this.btn_XoaDong.UseVisualStyleBackColor = true;
            this.btn_XoaDong.Click += new System.EventHandler(this.btn_XoaDong_Click);
            // 
            // btn_ThemDong
            // 
            this.btn_ThemDong.Location = new System.Drawing.Point(12, 460);
            this.btn_ThemDong.Name = "btn_ThemDong";
            this.btn_ThemDong.Size = new System.Drawing.Size(130, 38);
            this.btn_ThemDong.TabIndex = 13;
            this.btn_ThemDong.Text = "Thêm dòng";
            this.btn_ThemDong.UseVisualStyleBackColor = true;
            this.btn_ThemDong.Click += new System.EventHandler(this.btn_ThemDong_Click);
            // 
            // dgv_ChiTiet
            // 
            this.dgv_ChiTiet.AllowUserToAddRows = false;
            this.dgv_ChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_ChiTiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_ChiTiet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColMon,
            this.ColDonGia,
            this.ColSoLuong,
            this.ColThanhTien});
            this.dgv_ChiTiet.Location = new System.Drawing.Point(161, 343);
            this.dgv_ChiTiet.Name = "dgv_ChiTiet";
            this.dgv_ChiTiet.RowHeadersWidth = 51;
            this.dgv_ChiTiet.Size = new System.Drawing.Size(1162, 226);
            this.dgv_ChiTiet.TabIndex = 16;
            this.dgv_ChiTiet.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_ChiTiet_CellEndEdit);
            // 
            // ColMon
            // 
            this.ColMon.HeaderText = "Tên món";
            this.ColMon.MinimumWidth = 6;
            this.ColMon.Name = "ColMon";
            // 
            // ColDonGia
            // 
            this.ColDonGia.HeaderText = "Đơn Giá";
            this.ColDonGia.MinimumWidth = 6;
            this.ColDonGia.Name = "ColDonGia";
            this.ColDonGia.ReadOnly = true;
            // 
            // ColSoLuong
            // 
            this.ColSoLuong.HeaderText = "Số Lượng";
            this.ColSoLuong.MinimumWidth = 6;
            this.ColSoLuong.Name = "ColSoLuong";
            // 
            // ColThanhTien
            // 
            this.ColThanhTien.HeaderText = "Thành Tiền";
            this.ColThanhTien.MinimumWidth = 6;
            this.ColThanhTien.Name = "ColThanhTien";
            this.ColThanhTien.ReadOnly = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_HuyHD);
            this.panel1.Controls.Add(this.btn_LuuHD);
            this.panel1.Controls.Add(this.txt_TongTien);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Location = new System.Drawing.Point(435, 575);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(555, 141);
            this.panel1.TabIndex = 17;
            // 
            // btn_HuyHD
            // 
            this.btn_HuyHD.Location = new System.Drawing.Point(304, 76);
            this.btn_HuyHD.Name = "btn_HuyHD";
            this.btn_HuyHD.Size = new System.Drawing.Size(139, 38);
            this.btn_HuyHD.TabIndex = 6;
            this.btn_HuyHD.Text = "Hủy hóa đơn";
            this.btn_HuyHD.UseVisualStyleBackColor = true;
            this.btn_HuyHD.Click += new System.EventHandler(this.btn_HuyHD_Click);
            // 
            // btn_LuuHD
            // 
            this.btn_LuuHD.Location = new System.Drawing.Point(105, 76);
            this.btn_LuuHD.Name = "btn_LuuHD";
            this.btn_LuuHD.Size = new System.Drawing.Size(139, 38);
            this.btn_LuuHD.TabIndex = 5;
            this.btn_LuuHD.Text = "Lưu hóa đơn";
            this.btn_LuuHD.UseVisualStyleBackColor = true;
            this.btn_LuuHD.Click += new System.EventHandler(this.btn_LuuHD_Click);
            // 
            // txt_TongTien
            // 
            this.txt_TongTien.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_TongTien.ForeColor = System.Drawing.Color.DarkRed;
            this.txt_TongTien.Location = new System.Drawing.Point(248, 14);
            this.txt_TongTien.Name = "txt_TongTien";
            this.txt_TongTien.ReadOnly = true;
            this.txt_TongTien.Size = new System.Drawing.Size(240, 42);
            this.txt_TongTien.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(49, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(184, 35);
            this.label5.TabIndex = 0;
            this.label5.Text = "TỔNG TIỀN";
            // 
            // frmBanHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1392, 728);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btn_XoaDong);
            this.Controls.Add(this.btn_ThemDong);
            this.Controls.Add(this.dgv_ChiTiet);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmBanHang";
            this.Text = "Bán Hàng";
            this.Load += new System.EventHandler(this.frmBanHang_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_ChiTiet)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cbo_KhachHang;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_MaHD;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_XoaDong;
        private System.Windows.Forms.Button btn_ThemDong;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtp_NgayLap;
        private System.Windows.Forms.TextBox txt_NhanVien;
        private System.Windows.Forms.DataGridView dgv_ChiTiet;
        private System.Windows.Forms.DataGridViewComboBoxColumn ColMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColThanhTien;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_HuyHD;
        private System.Windows.Forms.Button btn_LuuHD;
        private System.Windows.Forms.TextBox txt_TongTien;
        private System.Windows.Forms.Label label5;
    }
}