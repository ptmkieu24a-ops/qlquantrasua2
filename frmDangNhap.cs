using MySql.Data.MySqlClient;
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
    public partial class frmDangNhap : FormCoSo
    {
        ketnoiDB dbConnection = new ketnoiDB();
        public frmDangNhap()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi; // tự động căn chỉnh vị trí các phần tử
            this.StartPosition = FormStartPosition.CenterScreen; // căn giữa form khi mở
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tdnhap = txtTenDangNhap.Text.Trim();
            string mkhau = txtMatKhau.Text.Trim();
            if (string.IsNullOrEmpty(tdnhap) || string.IsNullOrEmpty(mkhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (MySqlConnection conn = dbConnection.getConnect())
            {
                try
                {
                    conn.Open();
                    // Truy vấn tài khoản và lấy luôn tên + mã nhân viên
                    string sql = @"SELECT tk.mataikhoan, tk.matkhau, tk.vaitro, tk.manhanvien, nv.tennhanvien 
                                   FROM taikhoan tk 
                                   JOIN nhanvien nv ON tk.manhanvien = nv.manhanvien 
                                   WHERE tk.tendangnhap = @user AND tk.trangthai = 1";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@user", tdnhap);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string hashDB = reader["matkhau"].ToString();

                            // Kiểm tra mật khẩu bằng BCrypt
                            bool kqua = BCrypt.Net.BCrypt.Verify(mkhau, hashDB);

                            if (kqua)
                            {
                                // Lưu session (bao gồm manhanvien để dùng khi lập hóa đơn)
                                UserSession.mataikhoan = Convert.ToInt32(reader["mataikhoan"]);
                                UserSession.manhanvien = Convert.ToInt32(reader["manhanvien"]);
                                UserSession.tennhanvien = reader["tennhanvien"].ToString();
                                UserSession.vaitro = reader["vaitro"].ToString();

                                MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Mở form main
                                frmMain frm = new frmMain();
                                this.Hide();
                                frm.ShowDialog();

                                // Sau khi frmMain đóng: kiểm tra nguyên nhân
                                if (UserSession.mataikhoan == 0)
                                {
                                    // Đăng xuất → hiện lại form đăng nhập
                                    txtTenDangNhap.Clear();
                                    txtMatKhau.Clear();
                                    txtTenDangNhap.Focus();
                                    this.Show();
                                }
                                else
                                {
                                    // Thoát chương trình (Application.Exit)
                                    this.Close();
                                }
                            }
                            else
                            {
                                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
