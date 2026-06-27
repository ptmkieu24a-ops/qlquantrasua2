using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace qlquantrasua2
{
    public partial class frmKhachHang : FormCoSo
    {
        ketnoiDB dbConnection = new ketnoiDB();
        BindingSource bs = new BindingSource();
        bool isThem = false;
        public frmKhachHang()
        {
            InitializeComponent();
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            LoadData();
            SetupBinding();
            SetTrangThai(true);
        }
        private void LoadData()
        {
            using (MySqlConnection conn = dbConnection.getConnect())
            {
                try
                {
                    string sql = "SELECT makhachhang, tenkhachhang, sodienthoai, email, diachi, diemtichluy FROM khachhang";
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    bs.DataSource = dt;
                    dgv_KhachHang.DataSource = bs;

                    dgv_KhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgv_KhachHang.Columns["makhachhang"].HeaderText = "Mã KH";
                    dgv_KhachHang.Columns["tenkhachhang"].HeaderText = "Tên Khách Hàng";
                    dgv_KhachHang.Columns["sodienthoai"].HeaderText = "Số Điện Thoại";
                    dgv_KhachHang.Columns["email"].HeaderText = "Email";
                    dgv_KhachHang.Columns["diachi"].HeaderText = "Địa Chỉ";
                    dgv_KhachHang.Columns["diemtichluy"].HeaderText = "Điểm Tích Lũy";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải dữ liệu khách hàng: " + ex.Message, "Lỗi");
                }
            }
        }
        private void SetupBinding()
        {
            lbl_MaKH.DataBindings.Clear();
            txt_TenKH.DataBindings.Clear();
            txt_SoDienThoai.DataBindings.Clear();
            txt_Email.DataBindings.Clear();
            txt_DiaChi.DataBindings.Clear();
            txt_DiemTichLuy.DataBindings.Clear();

            lbl_MaKH.DataBindings.Add("Text", bs, "makhachhang", true, DataSourceUpdateMode.Never);
            txt_TenKH.DataBindings.Add("Text", bs, "tenkhachhang", true, DataSourceUpdateMode.Never);
            txt_SoDienThoai.DataBindings.Add("Text", bs, "sodienthoai", true, DataSourceUpdateMode.Never);
            txt_Email.DataBindings.Add("Text", bs, "email", true, DataSourceUpdateMode.Never);
            txt_DiaChi.DataBindings.Add("Text", bs, "diachi", true, DataSourceUpdateMode.Never);
            txt_DiemTichLuy.DataBindings.Add("Text", bs, "diemtichluy", true, DataSourceUpdateMode.Never);
        }
        private void SetTrangThai(bool isXem)
        {
            btn_Them.Enabled = isXem;
            btn_Sua.Enabled = isXem;
            btn_Xoa.Enabled = isXem;

            btn_Luu.Enabled = !isXem;
            btn_Huy.Enabled = !isXem;

            txt_TenKH.ReadOnly = isXem;
            txt_SoDienThoai.ReadOnly = isXem;
            txt_Email.ReadOnly = isXem;
            txt_DiaChi.ReadOnly = isXem;
            txt_DiemTichLuy.ReadOnly = true; // Luôn khóa điểm tích lũy, chỉ hệ thống mới được cộng
            dgv_KhachHang.Enabled = isXem;
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            isThem = true;
            SetTrangThai(false);
            lbl_MaKH.Text = "Tự động";
            txt_TenKH.Clear();
            txt_SoDienThoai.Clear();
            txt_Email.Clear();
            txt_DiaChi.Clear();
            txt_DiemTichLuy.Text = "0";
            txt_TenKH.Focus();
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lbl_MaKH.Text) || lbl_MaKH.Text == "Tự động")
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!");
                return;
            }
            isThem = false;
            SetTrangThai(false);
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_TenKH.Text.Trim()))
            {
                MessageBox.Show("Tên khách hàng không được để trống!", "Cảnh báo");
                return;
            }

            using (MySqlConnection conn = dbConnection.getConnect())
            {
                try
                {
                    conn.Open();
                    string sql = isThem
                        ? "INSERT INTO khachhang (tenkhachhang, sodienthoai, email, diachi, diemtichluy) VALUES (@tenkh, @sdt, @email, @diachi, 0)"
                        : "UPDATE khachhang SET tenkhachhang=@tenkh, sodienthoai=@sdt, email=@email, diachi=@diachi WHERE makhachhang=@makh";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@tenkh", txt_TenKH.Text.Trim());
                    cmd.Parameters.AddWithValue("@sdt", txt_SoDienThoai.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txt_Email.Text.Trim());
                    cmd.Parameters.AddWithValue("@diachi", txt_DiaChi.Text.Trim());

                    if (!isThem) cmd.Parameters.AddWithValue("@makh", lbl_MaKH.Text);

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Lưu thành công!", "Thông báo");
                        SetTrangThai(true);
                        LoadData();
                        SetupBinding();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu: " + ex.Message);
                }
            }
        }

        private void btn_Huy_Click(object sender, EventArgs e)
        {
            SetTrangThai(true);
            bs.ResetCurrentItem();
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lbl_MaKH.Text)) return;

            if (MessageBox.Show("Bạn có chắc muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (MySqlConnection conn = dbConnection.getConnect())
                {
                    try
                    {
                        conn.Open();
                        string sql = "DELETE FROM khachhang WHERE makhachhang=@makh";
                        MySqlCommand cmd = new MySqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@makh", lbl_MaKH.Text);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Xóa thành công!");
                        LoadData();
                        SetupBinding();
                    }
                    catch (MySqlException ex)
                    {
                        if (ex.Number == 1451)
                            MessageBox.Show("Không thể xóa vì khách hàng này đã có hóa đơn trong hệ thống!", "Lỗi ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        else
                            MessageBox.Show("Lỗi CSDL: " + ex.Message);
                    }
                }
            }
        }
    }
}
