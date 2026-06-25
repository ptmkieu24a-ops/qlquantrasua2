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
    public partial class frmDanhMuc : FormCoSo
    {
        ketnoiDB dbConnection = new ketnoiDB();
        BindingSource bs = new BindingSource();
        bool isThem = false;
        public frmDanhMuc()
        {
            InitializeComponent();
        }

        private void frmDanhMuc_Load(object sender, EventArgs e)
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
                    string sql = "SELECT madanhmuc, tendanhmuc, mota FROM danhmuc";
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    bs.DataSource = dt;
                    dgv_DanhMuc.DataSource = bs;

                    dgv_DanhMuc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgv_DanhMuc.Columns["madanhmuc"].HeaderText = "Mã Danh Mục";
                    dgv_DanhMuc.Columns["tendanhmuc"].HeaderText = "Tên Danh Mục";
                    dgv_DanhMuc.Columns["mota"].HeaderText = "Mô Tả";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
                }
            }
        }
        private void SetupBinding()
        {
            lbl_MaDM.DataBindings.Clear();
            txt_TenDanhMuc.DataBindings.Clear();
            txt_MoTa.DataBindings.Clear();

            lbl_MaDM.DataBindings.Add("Text", bs, "madanhmuc", true, DataSourceUpdateMode.Never);
            txt_TenDanhMuc.DataBindings.Add("Text", bs, "tendanhmuc", true, DataSourceUpdateMode.Never);
            txt_MoTa.DataBindings.Add("Text", bs, "mota", true, DataSourceUpdateMode.Never);
        }
        private void SetTrangThai(bool isXem)
        {
            btn_Them.Enabled = isXem;
            btn_Sua.Enabled = isXem;
            btn_Xoa.Enabled = isXem;

            btn_Luu.Enabled = !isXem;
            btn_Huy.Enabled = !isXem;

            txt_TenDanhMuc.ReadOnly = isXem;
            txt_MoTa.ReadOnly = isXem;
            dgv_DanhMuc.Enabled = isXem;
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            isThem = true;
            SetTrangThai(false);
            lbl_MaDM.Text = "Tự động";
            txt_TenDanhMuc.Clear();
            txt_MoTa.Clear();
            txt_TenDanhMuc.Focus();
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lbl_MaDM.Text) || lbl_MaDM.Text == "Tự động")
            {
                MessageBox.Show("Vui lòng chọn danh mục cần sửa!");
                return;
            }
            isThem = false;
            SetTrangThai(false);
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_TenDanhMuc.Text.Trim()))
            {
                MessageBox.Show("Tên danh mục không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection conn = dbConnection.getConnect())
            {
                try
                {
                    conn.Open();
                    string sql = isThem
                        ? "INSERT INTO danhmuc (tendanhmuc, mota) VALUES (@tendm, @mota)"
                        : "UPDATE danhmuc SET tendanhmuc=@tendm, mota=@mota WHERE madanhmuc=@madm";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@tendm", txt_TenDanhMuc.Text.Trim());
                    cmd.Parameters.AddWithValue("@mota", txt_MoTa.Text.Trim());

                    if (!isThem) cmd.Parameters.AddWithValue("@madm", lbl_MaDM.Text);

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Lưu thành công!", "Thông báo");
                        SetTrangThai(true);
                        LoadData();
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
            if (string.IsNullOrEmpty(lbl_MaDM.Text)) return;

            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (MySqlConnection conn = dbConnection.getConnect())
                {
                    try
                    {
                        conn.Open();
                        string sql = "DELETE FROM danhmuc WHERE madanhmuc=@madm";
                        MySqlCommand cmd = new MySqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@madm", lbl_MaDM.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Xóa thành công!");
                        LoadData();
                    }
                    catch (MySqlException ex)
                    {
                        if (ex.Number == 1451)
                            MessageBox.Show("Không thể xóa vì danh mục đang chứa các món!", "Lỗi ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        else
                            MessageBox.Show("Lỗi CSDL: " + ex.Message);
                    }
                }
            }
        }

        private void btn_Dong_Click(object sender, EventArgs e)
        {
            this.Close(); // Chỉ đóng form con này, không tắt app
        }
    }
}
