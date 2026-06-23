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
    public partial class Fdieukhien : Form
    {
        public Fdieukhien()
        {
            InitializeComponent();
        }

        private void btn_moForm_Click(object sender, EventArgs e)
        {
            // Mở form đăng nhập đầu tiên
            frmDangNhap frm = new frmDangNhap();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }
    }
}
