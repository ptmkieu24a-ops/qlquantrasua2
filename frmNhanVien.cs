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
    public partial class frmNhanVien : FormCoSo
    {
        ketnoiDB dbConnection = new ketnoiDB();
        BindingSource bs = new BindingSource();
        bool isThem = false;
        public frmNhanVien()
        {
            InitializeComponent();
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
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
                    string sql = "SELECT manhanvien, tennhanvien, ngaysinh, gioitinh, sodienthoai, email, diachi, ngayvaolam, luongcoban FROM nhanvien";
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    bs.DataSource = dt;
                    dgv_NhanVien.DataSource = bs;

                    dgv_NhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgv_NhanVien.Columns["manhanvien"].HeaderText = "Mã NV";
                    dgv_NhanVien.Columns["tennhanvien"].HeaderText = "Họ Tên";
                    dgv_NhanVien.Columns["ngaysinh"].HeaderText = "Ngày Sinh";
                    dgv_NhanVien.Columns["ngaysinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dgv_NhanVien.Columns["gioitinh"].HeaderText = "Giới Tính";
                    dgv_NhanVien.Columns["sodienthoai"].HeaderText = "Số ĐT";
                    dgv_NhanVien.Columns["email"].HeaderText = "Email";
                    dgv_NhanVien.Columns["diachi"].HeaderText = "Địa Chỉ";
                    dgv_NhanVien.Columns["ngayvaolam"].HeaderText = "Ngày Vào Làm";
                    dgv_NhanVien.Columns["ngayvaolam"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dgv_NhanVien.Columns["luongcoban"].HeaderText = "Lương Cơ Bản";
                    dgv_NhanVien.Columns["luongcoban"].DefaultCellStyle.Format = "N0";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
                }
            }
        }
        private void SetupBinding()
        {
            lbl_MaNV.DataBindings.Clear();
            txt_HoTen.DataBindings.Clear();
            dtp_NgaySinh.DataBindings.Clear();
            cbo_GioiTinh.DataBindings.Clear();
            txt_SoDienThoai.DataBindings.Clear();
            txt_Email.DataBindings.Clear();
            txt_DiaChi.DataBindings.Clear();
            dtp_NgayVaoLam.DataBindings.Clear();
            txt_Luong.DataBindings.Clear();

            lbl_MaNV.DataBindings.Add("Text", bs, "manhanvien", true, DataSourceUpdateMode.Never);
            txt_HoTen.DataBindings.Add("Text", bs, "tennhanvien", true, DataSourceUpdateMode.Never);
            dtp_NgaySinh.DataBindings.Add("Value", bs, "ngaysinh", true, DataSourceUpdateMode.Never);
            cbo_GioiTinh.DataBindings.Add("Text", bs, "gioitinh", true, DataSourceUpdateMode.Never);
            txt_SoDienThoai.DataBindings.Add("Text", bs, "sodienthoai", true, DataSourceUpdateMode.Never);
            txt_Email.DataBindings.Add("Text", bs, "email", true, DataSourceUpdateMode.Never);
            txt_DiaChi.DataBindings.Add("Text", bs, "diachi", true, DataSourceUpdateMode.Never);
            dtp_NgayVaoLam.DataBindings.Add("Value", bs, "ngayvaolam", true, DataSourceUpdateMode.Never);
            txt_Luong.DataBindings.Add("Text", bs, "luongcoban", true, DataSourceUpdateMode.Never, "", "N0");
        }
        private void SetTrangThai(bool isXem)
        {
            btn_Them.Enabled = isXem;
            btn_Sua.Enabled = isXem;
            btn_Xoa.Enabled = isXem;

            btn_Luu.Enabled = !isXem;
            btn_Huy.Enabled = !isXem;

            txt_HoTen.ReadOnly = isXem;
            cbo_GioiTinh.Enabled = !isXem;
            dtp_NgaySinh.Enabled = !isXem;
            txt_SoDienThoai.ReadOnly = isXem;
            txt_Email.ReadOnly = isXem;
            txt_DiaChi.ReadOnly = isXem;
            dtp_NgayVaoLam.Enabled = !isXem;
            txt_Luong.ReadOnly = isXem;
            dgv_NhanVien.Enabled = isXem;
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            isThem = true;
            SetTrangThai(false);
            lbl_MaNV.Text = "Tự động";
            txt_HoTen.Clear();
            dtp_NgaySinh.Value = DateTime.Now.AddYears(-20);
            cbo_GioiTinh.SelectedIndex = 0;
            txt_SoDienThoai.Clear();
            txt_Email.Clear();
            txt_DiaChi.Clear();
            dtp_NgayVaoLam.Value = DateTime.Now;
            txt_Luong.Clear();
            txt_HoTen.Focus();
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lbl_MaNV.Text) || lbl_MaNV.Text == "Tự động") return;
            isThem = false;
            SetTrangThai(false);
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_HoTen.Text.Trim()))
            {
                MessageBox.Show("Họ tên không được để trống!", "Lỗi");
                return;
            }

            string sdt = txt_SoDienThoai.Text.Trim();
            if (!System.Text.RegularExpressions.Regex.IsMatch(sdt, @"^\d{10}$"))
            {
                MessageBox.Show("Số điện thoại phải là 10 chữ số!", "Lỗi");
                txt_SoDienThoai.Focus();
                return;
            }

            decimal luong;
            string rawLuong = txt_Luong.Text.Replace(",", "").Replace(".", "");
            if (!decimal.TryParse(rawLuong, out luong) || luong < 0)
            {
                MessageBox.Show("Lương phải là số hợp lệ!", "Lỗi");
                return;
            }

            using (MySqlConnection conn = dbConnection.getConnect())
            {
                try
                {
                    conn.Open();
                    string sql = isThem
                        ? "INSERT INTO nhanvien (tennhanvien, ngaysinh, gioitinh, sodienthoai, email, diachi, ngayvaolam, luongcoban) VALUES (@tennv, @ngaysinh, @gioitinh, @sdt, @email, @diachi, @ngayvaolam, @luong)"
                        : "UPDATE nhanvien SET tennhanvien=@tennv, ngaysinh=@ngaysinh, gioitinh=@gioitinh, sodienthoai=@sdt, email=@email, diachi=@diachi, ngayvaolam=@ngayvaolam, luongcoban=@luong WHERE manhanvien=@manv";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@tennv", txt_HoTen.Text.Trim());
                    cmd.Parameters.AddWithValue("@ngaysinh", dtp_NgaySinh.Value.Date);
                    cmd.Parameters.AddWithValue("@gioitinh", cbo_GioiTinh.Text);
                    cmd.Parameters.AddWithValue("@sdt", txt_SoDienThoai.Text.Trim());
                    // Email để trống → lưu NULL để tránh lỗi UNIQUE khi nhiều nhân viên không có email
                    string emailVal = txt_Email.Text.Trim();
                    cmd.Parameters.AddWithValue("@email", string.IsNullOrEmpty(emailVal) ? (object)DBNull.Value : emailVal);
                    cmd.Parameters.AddWithValue("@diachi", txt_DiaChi.Text.Trim());
                    cmd.Parameters.AddWithValue("@ngayvaolam", dtp_NgayVaoLam.Value.Date);
                    cmd.Parameters.AddWithValue("@luong", luong);

                    if (!isThem) cmd.Parameters.AddWithValue("@manv", lbl_MaNV.Text);

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Lưu dữ liệu nhân viên thành công!", "Thông báo");
                        SetTrangThai(true);
                        LoadData();
                        SetupBinding();
                    }
                }
                catch (MySqlException ex)
                {
                    if (ex.Number == 1062)
                    {
                        // Xác định trường bị trùng
                        if (ex.Message.Contains("email"))
                            MessageBox.Show("Email này đã tồn tại, vui lòng dùng email khác!", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        else if (ex.Message.Contains("sodienthoai"))
                            MessageBox.Show("Số điện thoại này đã tồn tại, vui lòng kiểm tra lại!", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        else
                            MessageBox.Show("Dữ liệu bị trùng lặp, vui lòng kiểm tra lại!", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else if (ex.Number == 1452)
                    {
                        MessageBox.Show("Dữ liệu không hợp lệ, vui lòng kiểm tra lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi không xác định: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (string.IsNullOrEmpty(lbl_MaNV.Text)) return;

            if (MessageBox.Show("Bạn có chắc muốn xóa nhân viên?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (MySqlConnection conn = dbConnection.getConnect())
                {
                    try
                    {
                        conn.Open();
                        string sql = "DELETE FROM nhanvien WHERE manhanvien=@manv";
                        MySqlCommand cmd = new MySqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@manv", lbl_MaNV.Text);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Đã xóa nhân viên thành công!");
                        LoadData();
                        SetupBinding();
                    }
                    catch (MySqlException ex)
                    {
                        if (ex.Number == 1451)
                            MessageBox.Show("Không thể xóa do nhân viên này đang liên kết với Hóa đơn hoặc Tài khoản!", "Lỗi ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        else
                            MessageBox.Show("Lỗi CSDL: " + ex.Message);
                    }
                }
            }
        }
    }
}
