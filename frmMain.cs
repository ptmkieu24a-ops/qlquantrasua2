using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace qlquantrasua2
{
    public partial class frmMain : FormCoSo
    {
        // Form con hiện đang được nhúng
        private Form _formConHienTai = null;

        public frmMain()
        {
            InitializeComponent();
            // Hiển thị toàn màn hình
            this.WindowState = FormWindowState.Maximized;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // Hiển thị tên nhân viên và vai trò ở StatusStrip
            lbl_StatusTenNV.Text = "Nhân viên: " + UserSession.tennhanvien;
            lbl_StatusVaiTro.Text = "Vai trò: " + (UserSession.vaitro == "admin" ? "Quản trị viên" : "Nhân viên");

            // Phân quyền: Nếu không phải admin thì ẩn các trang dành cho quản trị viên
            if (UserSession.vaitro != "admin")
            {
                mnuNhanVien.Visible = false;
                mnuThongKe.Visible = false;
                mnuTaiKhoan.Visible = false;
            }
            OpenChildForm(new frmBanHang());
        }

        /// <summary>
        /// Mở form con và nhúng vào vùng nội dung (pnlNoiDung), 
        /// form con lấp đầy panel, không có viền và nút điều khiển cửa sổ.
        /// </summary>
        private void OpenChildForm(Form childForm)
        {
            // Nếu form cùng loại đang hiển thị thì không làm gì
            if (_formConHienTai != null && _formConHienTai.GetType() == childForm.GetType())
            {
                childForm.Dispose();
                return;
            }

            // Đóng và giải phóng form con cũ
            if (_formConHienTai != null)
            {
                _formConHienTai.Hide();
                _formConHienTai.Dispose();
                _formConHienTai = null;
            }

            // Cấu hình form con: không viền, không nút cửa sổ, dock fill
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.TopLevel = false;
            childForm.Dock = DockStyle.Fill;

            // Nhúng form con vào panel nội dung
            pnlNoiDung.Controls.Clear();
            pnlNoiDung.Controls.Add(childForm);
            childForm.Show();

            _formConHienTai = childForm;
        }

        /// <summary>
        /// Được gọi bởi ChildForm khi người dùng nhấn nút Đóng.
        /// Xóa form con khỏi panel và reset trạng thái.
        /// </summary>
        public void DongFormCon()
        {
            if (_formConHienTai != null)
            {
                pnlNoiDung.Controls.Clear();
                _formConHienTai.Dispose();
                _formConHienTai = null;
            }
        }

        private void mnuDanhMuc_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmDanhMuc());
        }

        private void mnuMon_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmMon());
        }

        private void mnuBanHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmBanHang());
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Đóng toàn bộ hệ thống hiện tại và khởi động lại luồng mới (mở lại form Đăng nhập)
                Application.Restart();
            }
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmKhachHang());
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmNhanVien());
        }



        private void mnuThongKe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmThongKe());
        }

        private void mnuTaiKhoan_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmTaiKhoan());
        }
    }
}
