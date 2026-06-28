namespace qlquantrasua2
{
    partial class frmTaiKhoan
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
            this.dgv_TaiKhoan = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbl_MaTKLabel = new System.Windows.Forms.Label();
            this.lbl_MaTK = new System.Windows.Forms.Label();
            this.lbl_TenDangNhap = new System.Windows.Forms.Label();
            this.txt_TenDangNhap = new System.Windows.Forms.TextBox();
            this.lbl_MatKhau = new System.Windows.Forms.Label();
            this.txt_MatKhau = new System.Windows.Forms.TextBox();
            this.lbl_NhanVien = new System.Windows.Forms.Label();
            this.cbo_NhanVien = new System.Windows.Forms.ComboBox();
            this.lbl_VaiTro = new System.Windows.Forms.Label();
            this.cbo_VaiTro = new System.Windows.Forms.ComboBox();
            this.lbl_TrangThaiLabel = new System.Windows.Forms.Label();
            this.lbl_TrangThai = new System.Windows.Forms.Label();
            this.btn_Them = new System.Windows.Forms.Button();
            this.btn_Sua = new System.Windows.Forms.Button();
            this.btn_Luu = new System.Windows.Forms.Button();
            this.btn_Huy = new System.Windows.Forms.Button();
            this.btn_KhoaTK = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_TaiKhoan)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            //
            // dgv_TaiKhoan
            //
            this.dgv_TaiKhoan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_TaiKhoan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_TaiKhoan.Location = new System.Drawing.Point(31, 370);
            this.dgv_TaiKhoan.Name = "dgv_TaiKhoan";
            this.dgv_TaiKhoan.ReadOnly = true;
            this.dgv_TaiKhoan.RowHeadersWidth = 51;
            this.dgv_TaiKhoan.RowTemplate.Height = 24;
            this.dgv_TaiKhoan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_TaiKhoan.Size = new System.Drawing.Size(1306, 300);
            this.dgv_TaiKhoan.TabIndex = 0;
            this.dgv_TaiKhoan.SelectionChanged += new System.EventHandler(this.dgv_TaiKhoan_SelectionChanged);
            //
            // groupBox1
            //
            this.groupBox1.Controls.Add(this.lbl_MaTKLabel);
            this.groupBox1.Controls.Add(this.lbl_MaTK);
            this.groupBox1.Controls.Add(this.lbl_TenDangNhap);
            this.groupBox1.Controls.Add(this.txt_TenDangNhap);
            this.groupBox1.Controls.Add(this.lbl_MatKhau);
            this.groupBox1.Controls.Add(this.txt_MatKhau);
            this.groupBox1.Controls.Add(this.lbl_NhanVien);
            this.groupBox1.Controls.Add(this.cbo_NhanVien);
            this.groupBox1.Controls.Add(this.lbl_VaiTro);
            this.groupBox1.Controls.Add(this.cbo_VaiTro);
            this.groupBox1.Controls.Add(this.lbl_TrangThaiLabel);
            this.groupBox1.Controls.Add(this.lbl_TrangThai);
            this.groupBox1.Controls.Add(this.btn_Them);
            this.groupBox1.Controls.Add(this.btn_Sua);
            this.groupBox1.Controls.Add(this.btn_Luu);
            this.groupBox1.Controls.Add(this.btn_Huy);
            this.groupBox1.Controls.Add(this.btn_KhoaTK);
            this.groupBox1.Location = new System.Drawing.Point(31, 19);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1306, 330);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin tài khoản";
            //
            // lbl_MaTKLabel
            //
            this.lbl_MaTKLabel.AutoSize = true;
            this.lbl_MaTKLabel.Location = new System.Drawing.Point(20, 42);
            this.lbl_MaTKLabel.Name = "lbl_MaTKLabel";
            this.lbl_MaTKLabel.Size = new System.Drawing.Size(120, 25);
            this.lbl_MaTKLabel.TabIndex = 0;
            this.lbl_MaTKLabel.Text = "Mã tài khoản";
            //
            // lbl_MaTK
            //
            this.lbl_MaTK.AutoSize = true;
            this.lbl_MaTK.Font = new System.Drawing.Font("Times New Roman", 13.2F, System.Drawing.FontStyle.Bold);
            this.lbl_MaTK.Location = new System.Drawing.Point(200, 42);
            this.lbl_MaTK.Name = "lbl_MaTK";
            this.lbl_MaTK.Size = new System.Drawing.Size(80, 25);
            this.lbl_MaTK.TabIndex = 1;
            this.lbl_MaTK.Text = "Mã TK";
            //
            // lbl_TenDangNhap
            //
            this.lbl_TenDangNhap.AutoSize = true;
            this.lbl_TenDangNhap.Location = new System.Drawing.Point(20, 100);
            this.lbl_TenDangNhap.Name = "lbl_TenDangNhap";
            this.lbl_TenDangNhap.Size = new System.Drawing.Size(150, 25);
            this.lbl_TenDangNhap.TabIndex = 2;
            this.lbl_TenDangNhap.Text = "Tên đăng nhập";
            //
            // txt_TenDangNhap
            //
            this.txt_TenDangNhap.Location = new System.Drawing.Point(200, 96);
            this.txt_TenDangNhap.Name = "txt_TenDangNhap";
            this.txt_TenDangNhap.Size = new System.Drawing.Size(300, 33);
            this.txt_TenDangNhap.TabIndex = 3;
            //
            // lbl_MatKhau
            //
            this.lbl_MatKhau.AutoSize = true;
            this.lbl_MatKhau.Location = new System.Drawing.Point(20, 155);
            this.lbl_MatKhau.Name = "lbl_MatKhau";
            this.lbl_MatKhau.Size = new System.Drawing.Size(95, 25);
            this.lbl_MatKhau.TabIndex = 4;
            this.lbl_MatKhau.Text = "Mật khẩu";
            //
            // txt_MatKhau
            //
            this.txt_MatKhau.Location = new System.Drawing.Point(200, 151);
            this.txt_MatKhau.Name = "txt_MatKhau";
            this.txt_MatKhau.PasswordChar = '*';
            this.txt_MatKhau.Size = new System.Drawing.Size(300, 33);
            this.txt_MatKhau.TabIndex = 5;
            //
            // lbl_NhanVien
            //
            this.lbl_NhanVien.AutoSize = true;
            this.lbl_NhanVien.Location = new System.Drawing.Point(20, 210);
            this.lbl_NhanVien.Name = "lbl_NhanVien";
            this.lbl_NhanVien.Size = new System.Drawing.Size(102, 25);
            this.lbl_NhanVien.TabIndex = 6;
            this.lbl_NhanVien.Text = "Nhân viên";
            //
            // cbo_NhanVien
            //
            this.cbo_NhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbo_NhanVien.Location = new System.Drawing.Point(200, 206);
            this.cbo_NhanVien.Name = "cbo_NhanVien";
            this.cbo_NhanVien.Size = new System.Drawing.Size(400, 33);
            this.cbo_NhanVien.TabIndex = 7;
            //
            // lbl_VaiTro
            //
            this.lbl_VaiTro.AutoSize = true;
            this.lbl_VaiTro.Location = new System.Drawing.Point(650, 100);
            this.lbl_VaiTro.Name = "lbl_VaiTro";
            this.lbl_VaiTro.Size = new System.Drawing.Size(75, 25);
            this.lbl_VaiTro.TabIndex = 8;
            this.lbl_VaiTro.Text = "Vai trò";
            //
            // cbo_VaiTro
            //
            this.cbo_VaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbo_VaiTro.Items.AddRange(new object[] { "staff", "admin" });
            this.cbo_VaiTro.Location = new System.Drawing.Point(800, 96);
            this.cbo_VaiTro.Name = "cbo_VaiTro";
            this.cbo_VaiTro.Size = new System.Drawing.Size(200, 33);
            this.cbo_VaiTro.TabIndex = 9;
            //
            // lbl_TrangThaiLabel
            //
            this.lbl_TrangThaiLabel.AutoSize = true;
            this.lbl_TrangThaiLabel.Location = new System.Drawing.Point(650, 155);
            this.lbl_TrangThaiLabel.Name = "lbl_TrangThaiLabel";
            this.lbl_TrangThaiLabel.Size = new System.Drawing.Size(98, 25);
            this.lbl_TrangThaiLabel.TabIndex = 10;
            this.lbl_TrangThaiLabel.Text = "Trạng thái";
            //
            // lbl_TrangThai
            //
            this.lbl_TrangThai.AutoSize = true;
            this.lbl_TrangThai.Font = new System.Drawing.Font("Times New Roman", 13.2F, System.Drawing.FontStyle.Bold);
            this.lbl_TrangThai.Location = new System.Drawing.Point(800, 155);
            this.lbl_TrangThai.Name = "lbl_TrangThai";
            this.lbl_TrangThai.Size = new System.Drawing.Size(80, 25);
            this.lbl_TrangThai.TabIndex = 11;
            this.lbl_TrangThai.Text = "---";
            //
            // btn_Them
            //
            this.btn_Them.Location = new System.Drawing.Point(20, 268);
            this.btn_Them.Name = "btn_Them";
            this.btn_Them.Size = new System.Drawing.Size(108, 38);
            this.btn_Them.TabIndex = 12;
            this.btn_Them.Text = "Thêm";
            this.btn_Them.UseVisualStyleBackColor = true;
            this.btn_Them.Click += new System.EventHandler(this.btn_Them_Click);
            //
            // btn_Sua
            //
            this.btn_Sua.Location = new System.Drawing.Point(143, 268);
            this.btn_Sua.Name = "btn_Sua";
            this.btn_Sua.Size = new System.Drawing.Size(108, 38);
            this.btn_Sua.TabIndex = 13;
            this.btn_Sua.Text = "Sửa";
            this.btn_Sua.UseVisualStyleBackColor = true;
            this.btn_Sua.Click += new System.EventHandler(this.btn_Sua_Click);
            //
            // btn_Luu
            //
            this.btn_Luu.Location = new System.Drawing.Point(266, 268);
            this.btn_Luu.Name = "btn_Luu";
            this.btn_Luu.Size = new System.Drawing.Size(108, 38);
            this.btn_Luu.TabIndex = 14;
            this.btn_Luu.Text = "Lưu";
            this.btn_Luu.UseVisualStyleBackColor = true;
            this.btn_Luu.Click += new System.EventHandler(this.btn_Luu_Click);
            //
            // btn_Huy
            //
            this.btn_Huy.Location = new System.Drawing.Point(389, 268);
            this.btn_Huy.Name = "btn_Huy";
            this.btn_Huy.Size = new System.Drawing.Size(108, 38);
            this.btn_Huy.TabIndex = 15;
            this.btn_Huy.Text = "Hủy";
            this.btn_Huy.UseVisualStyleBackColor = true;
            this.btn_Huy.Click += new System.EventHandler(this.btn_Huy_Click);
            //
            // btn_KhoaTK
            //
            this.btn_KhoaTK.Location = new System.Drawing.Point(512, 268);
            this.btn_KhoaTK.Name = "btn_KhoaTK";
            this.btn_KhoaTK.Size = new System.Drawing.Size(150, 38);
            this.btn_KhoaTK.TabIndex = 16;
            this.btn_KhoaTK.Text = "Khóa TK";
            this.btn_KhoaTK.UseVisualStyleBackColor = true;
            this.btn_KhoaTK.Click += new System.EventHandler(this.btn_KhoaTK_Click);
            //
            // frmTaiKhoan
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1368, 690);
            this.Controls.Add(this.dgv_TaiKhoan);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Times New Roman", 13.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmTaiKhoan";
            this.Text = "Quản lý Tài khoản";
            this.Load += new System.EventHandler(this.frmTaiKhoan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_TaiKhoan)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_TaiKhoan;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lbl_MaTKLabel;
        private System.Windows.Forms.Label lbl_MaTK;
        private System.Windows.Forms.Label lbl_TenDangNhap;
        private System.Windows.Forms.TextBox txt_TenDangNhap;
        private System.Windows.Forms.Label lbl_MatKhau;
        private System.Windows.Forms.TextBox txt_MatKhau;
        private System.Windows.Forms.Label lbl_NhanVien;
        private System.Windows.Forms.ComboBox cbo_NhanVien;
        private System.Windows.Forms.Label lbl_VaiTro;
        private System.Windows.Forms.ComboBox cbo_VaiTro;
        private System.Windows.Forms.Label lbl_TrangThaiLabel;
        private System.Windows.Forms.Label lbl_TrangThai;
        private System.Windows.Forms.Button btn_Them;
        private System.Windows.Forms.Button btn_Sua;
        private System.Windows.Forms.Button btn_Luu;
        private System.Windows.Forms.Button btn_Huy;
        private System.Windows.Forms.Button btn_KhoaTK;
    }
}