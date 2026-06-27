using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace qlquantrasua2
{
    public partial class frmMon : FormCoSo
    {
        ketnoiDB dbConnection = new ketnoiDB();
        BindingSource bs = new BindingSource();
        bool isThem = false; // Biến logic cờ trạng thái thêm mới
        public frmMon()
        {
            InitializeComponent();
        }

        private void frmMon_Load(object sender, EventArgs e)
        {
            LoadComboBoxDanhMuc();
            LoadData("");
            SetupBinding();
            SetTrangThai(true);
        }
        private void LoadComboBoxDanhMuc()
        {
            using (MySqlConnection conn = dbConnection.getConnect())
            {
                try
                {
                    string sql = "SELECT madanhmuc, tendanhmuc FROM danhmuc";
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cbo_DanhMuc.DataSource = dt;
                    cbo_DanhMuc.DisplayMember = "tendanhmuc";
                    cbo_DanhMuc.ValueMember = "madanhmuc";

                    // Nạp cho cbo_LocDanhMuc (Thêm dòng Tất cả)
                    DataTable dtLoc = dt.Copy();
                    DataRow dr = dtLoc.NewRow();
                    dr["madanhmuc"] = -1;
                    dr["tendanhmuc"] = "--- Tất cả ---";
                    dtLoc.Rows.InsertAt(dr, 0);

                    cbo_LocDanhMuc.DataSource = dtLoc;
                    cbo_LocDanhMuc.DisplayMember = "tendanhmuc";
                    cbo_LocDanhMuc.ValueMember = "madanhmuc";
                    cbo_LocDanhMuc.SelectedIndex = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải danh mục: " + ex.Message);
                }
            }
        }
        private void LoadData(string timkiem, int madm = -1)
        {
            using (MySqlConnection conn = dbConnection.getConnect())
            {
                try
                {
                    string sql = @"SELECT m.mamon, m.tenmon, m.dongia, m.hinhanh, d.tendanhmuc, m.madanhmuc 
                                   FROM mon m 
                                   JOIN danhmuc d ON m.madanhmuc = d.madanhmuc 
                                   WHERE m.tenmon LIKE @timkiem";

                    if (madm != -1)
                    {
                        sql += " AND m.madanhmuc = @madm";
                    }

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@timkiem", "%" + timkiem + "%");
                    if (madm != -1) cmd.Parameters.AddWithValue("@madm", madm);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    bs.DataSource = dt;
                    dgv_hienthi.DataSource = bs;

                    // Định dạng hiển thị
                    dgv_hienthi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgv_hienthi.Columns["mamon"].HeaderText = "Mã Món";
                    dgv_hienthi.Columns["tenmon"].HeaderText = "Tên Món";
                    dgv_hienthi.Columns["dongia"].HeaderText = "Đơn Giá";
                    dgv_hienthi.Columns["tendanhmuc"].HeaderText = "Danh Mục";
                    dgv_hienthi.Columns["hinhanh"].Visible = false; // Ẩn cột tên hình
                    dgv_hienthi.Columns["madanhmuc"].Visible = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải dữ liệu món: " + ex.Message);
                }
            }
        }
        private void SetupBinding()
        {
            lbl_MaMon.DataBindings.Clear();
            txt_TenMon.DataBindings.Clear();
            txt_DonGia.DataBindings.Clear();
            cbo_DanhMuc.DataBindings.Clear();

            // Click vào Grid là textbox tự nhảy dữ liệu
            lbl_MaMon.DataBindings.Add("Text", bs, "mamon", true, DataSourceUpdateMode.Never);
            txt_TenMon.DataBindings.Add("Text", bs, "tenmon", true, DataSourceUpdateMode.Never);
            txt_DonGia.DataBindings.Add("Text", bs, "dongia", true, DataSourceUpdateMode.Never);
            cbo_DanhMuc.DataBindings.Add("SelectedValue", bs, "madanhmuc", true, DataSourceUpdateMode.Never);
        }
        // hàm xử lý trạng thái các nút
        private void SetTrangThai(bool isXem)
        {
            btn_Them.Enabled = isXem;
            btn_Sua.Enabled = isXem;
            btn_Xoa.Enabled = isXem;

            btn_Luu.Enabled = !isXem;
            btn_Huy.Enabled = !isXem;

            txt_TenMon.ReadOnly = isXem;
            txt_DonGia.ReadOnly = isXem;
            cbo_DanhMuc.Enabled = !isXem;
            btn_ChonAnh.Enabled = !isXem;
            dgv_hienthi.Enabled = isXem;
        }
        private void XoaTrang()
        {
            lbl_MaMon.Text = "Tự động";
            txt_TenMon.Clear();
            txt_DonGia.Clear();
            ptb_HinhAnh.Image = null; // Hoặc set ảnh mặc định
            ptb_HinhAnh.Tag = "no-image.png"; // Lưu tên file vào Tag để tái sử dụng
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            isThem = true;
            SetTrangThai(false);
            XoaTrang();
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lbl_MaMon.Text) || lbl_MaMon.Text == "Tự động")
            {
                MessageBox.Show("Vui lòng chọn món cần sửa từ danh sách!");
                return;
            }
            isThem = false;
            SetTrangThai(false);
        }

        private void btn_Huy_Click(object sender, EventArgs e)
        {
            SetTrangThai(true);
            bs.ResetCurrentItem(); // trả lại dữ liệu cũ trên textbox
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_TenMon.Text))
            {
                MessageBox.Show("Tên món không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal dgia;
            if (!decimal.TryParse(txt_DonGia.Text, out dgia) || dgia <= 0)
            {
                MessageBox.Show("Đơn giá phải là số lớn hơn 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbo_DanhMuc.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn danh mục!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tenfile = ptb_HinhAnh.Tag != null ? ptb_HinhAnh.Tag.ToString() : "no-image.png";

            using (MySqlConnection conn = dbConnection.getConnect())
            {
                try
                {
                    conn.Open();
                    string sql = "";
                    if (isThem)
                    {
                        sql = "INSERT INTO mon (tenmon, dongia, madanhmuc, hinhanh) VALUES (@tenmon, @dongia, @madanhmuc, @hinhanh)";
                    }
                    else
                    {
                        sql = "UPDATE mon SET tenmon=@tenmon, dongia=@dongia, madanhmuc=@madanhmuc, hinhanh=@hinhanh WHERE mamon=@mamon";
                    }

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@tenmon", txt_TenMon.Text);
                    cmd.Parameters.AddWithValue("@dongia", dgia);
                    cmd.Parameters.AddWithValue("@madanhmuc", cbo_DanhMuc.SelectedValue);
                    cmd.Parameters.AddWithValue("@hinhanh", tenfile);

                    if (!isThem) cmd.Parameters.AddWithValue("@mamon", lbl_MaMon.Text);

                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Lưu dữ liệu thành công!", "Thông báo");
                        SetTrangThai(true);
                        LoadData(""); // Tải lại lưới
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lbl_MaMon.Text))
            {
                MessageBox.Show("Vui lòng chọn món muốn xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa món " + txt_TenMon.Text + "?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                using (MySqlConnection conn = dbConnection.getConnect())
                {
                    try
                    {
                        conn.Open();
                        string sql = "DELETE FROM mon WHERE mamon = @mamon";
                        MySqlCommand cmd = new MySqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@mamon", lbl_MaMon.Text);

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("Đã xóa món thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData("");
                        }
                    }
                    catch (MySqlException ex)
                    {
                        // Bắt lỗi ràng buộc khóa ngoại (Mã lỗi 1451) theo đúng tài liệu thiết kế
                        if (ex.Number == 1451)
                        {
                            MessageBox.Show("Không thể xóa vì món này đã được bán (đang có trong hóa đơn)!", "Lỗi ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string tk = txt_TimKiem.Text.Trim();
            int madm = -1;
            if (cbo_LocDanhMuc.SelectedIndex > 0)
            {
                madm = Convert.ToInt32(cbo_LocDanhMuc.SelectedValue);
            }
            LoadData(tk, madm);
        }

        private void btn_Loc_Click(object sender, EventArgs e)
        {
            btn_TimKiem_Click(sender, e); // Tái sử dụng logic tìm kiếm
        }

        private void dgv_hienthi_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void dgv_hienthi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Hiển thị hình ảnh khi click vào Grid
            if (e.RowIndex >= 0 && dgv_hienthi.CurrentRow != null)
            {
                string tenfile = dgv_hienthi.CurrentRow.Cells["hinhanh"].Value.ToString();
                ptb_HinhAnh.Tag = tenfile;

                string duongdan = Path.Combine(Application.StartupPath, "Images", tenfile);
                if (File.Exists(duongdan))
                {
                    ptb_HinhAnh.ImageLocation = duongdan;
                }
                else
                {
                    ptb_HinhAnh.ImageLocation = null; // Hoặc gán hình mặc định
                }
            }
        }

        private void btn_ChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                string ext = Path.GetExtension(openFile.FileName);
                string newFileName = Guid.NewGuid().ToString() + ext; // Tên file duy nhất
                string destPath = Path.Combine(Application.StartupPath, "Images");

                if (!Directory.Exists(destPath)) Directory.CreateDirectory(destPath);

                string finalPath = Path.Combine(destPath, newFileName);
                File.Copy(openFile.FileName, finalPath, true);

                ptb_HinhAnh.ImageLocation = finalPath;
                ptb_HinhAnh.Tag = newFileName; // Lưu tên để lúc ấn Lưu sẽ Insert vào DB
            }
        }
    }
}
