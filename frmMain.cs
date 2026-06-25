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
        public frmMain()
        {
            InitializeComponent();
            // Cấu hình MDI Container và hiển thị toàn màn hình
            this.IsMdiContainer = true;
            this.WindowState = FormWindowState.Maximized;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // Hiển thị tên nhân viên và vai trò ở StatusStrip
            lbl_StatusTenNV.Text = "Nhân viên: " + UserSession.tennhanvien;
            lbl_StatusVaiTro.Text = "Vai trò: " + (UserSession.vaitro == "admin" ? "Quản trị viên" : "Nhân viên");

            // Phân quyền: Nếu không phải admin thì ẩn menu Tài Khoản
            if (UserSession.vaitro != "admin")
            {
                mnuTaiKhoan.Visible = false;
            }
        }
        // Phương thức dùng chung để quản lý form con MDI
        private void OpenChildForm(Form childForm)
        {
            // Kiểm tra xem form con cùng loại đã được mở chưa
            foreach (Form frm in this.MdiChildren)
            {
                if (frm.GetType() == childForm.GetType())
                {
                    // Nếu đã mở thì kích hoạt lại (đưa lên trên cùng)
                    frm.Activate();
                    return;
                }
            }

            // Nếu chưa mở thì thiết lập Parent và Show
            childForm.MdiParent = this;
            childForm.Show();
        }

        private void mnuDanhMuc_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmDanhMuc());
        }
    }
}
