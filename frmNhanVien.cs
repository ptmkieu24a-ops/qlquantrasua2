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

        // Cờ đánh dấu đang ở chế độ Tìm kiếm (các ô nhập liệu dùng để nhập tiêu chí)
        bool isDangTimKiem = false;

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

        // Tải danh sách nhân viên, hỗ trợ lọc đa tiêu chí (bỏ trống = không lọc theo tiêu chí đó)
        private void LoadData(string hoTen = "", string sdt = "", string email = "",
                              string diaChi = "", string gioiTinh = "")
        {
            using (MySqlConnection conn = dbConnection.getConnect())
            {
                try
                {
                    // Xây dựng câu SQL động theo các tiêu chí được nhập
                    string sql = @"SELECT manhanvien, tennhanvien, ngaysinh, gioitinh,
                                          sodienthoai, email, diachi, ngayvaolam, luongcoban
                                   FROM nhanvien
                                   WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(hoTen))   sql += " AND tennhanvien  LIKE @hoTen";
                    if (!string.IsNullOrWhiteSpace(sdt))     sql += " AND sodienthoai  LIKE @sdt";
                    if (!string.IsNullOrWhiteSpace(email))   sql += " AND email        LIKE @email";
                    if (!string.IsNullOrWhiteSpace(diaChi))  sql += " AND diachi       LIKE @diaChi";
                    if (!string.IsNullOrWhiteSpace(gioiTinh) && gioiTinh != "--- Tất cả ---")
                                                              sql += " AND gioitinh     = @gioiTinh";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    if (!string.IsNullOrWhiteSpace(hoTen))   cmd.Parameters.AddWithValue("@hoTen",    "%" + hoTen.Trim()   + "%");
                    if (!string.IsNullOrWhiteSpace(sdt))     cmd.Parameters.AddWithValue("@sdt",      "%" + sdt.Trim()     + "%");
                    if (!string.IsNullOrWhiteSpace(email))   cmd.Parameters.AddWithValue("@email",    "%" + email.Trim()   + "%");
                    if (!string.IsNullOrWhiteSpace(diaChi))  cmd.Parameters.AddWithValue("@diaChi",   "%" + diaChi.Trim()  + "%");
                    if (!string.IsNullOrWhiteSpace(gioiTinh) && gioiTinh != "--- Tất cả ---")
                                                              cmd.Parameters.AddWithValue("@gioiTinh", gioiTinh);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    bs.DataSource = dt;
                    dgv_NhanVien.DataSource = bs;

                    dgv_NhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgv_NhanVien.Columns["manhanvien"].HeaderText    = "Mã NV";
                    dgv_NhanVien.Columns["tennhanvien"].HeaderText   = "Họ Tên";
                    dgv_NhanVien.Columns["ngaysinh"].HeaderText      = "Ngày Sinh";
                    dgv_NhanVien.Columns["ngaysinh"].DefaultCellStyle.Format    = "dd/MM/yyyy";
                    dgv_NhanVien.Columns["gioitinh"].HeaderText      = "Giới Tính";
                    dgv_NhanVien.Columns["sodienthoai"].HeaderText   = "Số ĐT";
                    dgv_NhanVien.Columns["email"].HeaderText         = "Email";
                    dgv_NhanVien.Columns["diachi"].HeaderText        = "Địa Chỉ";
                    dgv_NhanVien.Columns["ngayvaolam"].HeaderText    = "Ngày Vào Làm";
                    dgv_NhanVien.Columns["ngayvaolam"].DefaultCellStyle.Format  = "dd/MM/yyyy";
                    dgv_NhanVien.Columns["luongcoban"].HeaderText    = "Lương Cơ Bản";
                    dgv_NhanVien.Columns["luongcoban"].DefaultCellStyle.Format  = "N0";

                    // Thông báo nếu tìm kiếm không có kết quả
                    if (isDangTimKiem && dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Không tìm thấy nhân viên nào phù hợp với tiêu chí đã nhập.",
                            "Kết quả tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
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

            lbl_MaNV.DataBindings.Add("Text",          bs, "manhanvien",   true, DataSourceUpdateMode.Never);
            txt_HoTen.DataBindings.Add("Text",          bs, "tennhanvien",  true, DataSourceUpdateMode.Never);
            dtp_NgaySinh.DataBindings.Add("Value",      bs, "ngaysinh",     true, DataSourceUpdateMode.Never);
            cbo_GioiTinh.DataBindings.Add("Text",       bs, "gioitinh",     true, DataSourceUpdateMode.Never);
            txt_SoDienThoai.DataBindings.Add("Text",    bs, "sodienthoai",  true, DataSourceUpdateMode.Never);
            txt_Email.DataBindings.Add("Text",          bs, "email",        true, DataSourceUpdateMode.Never);
            txt_DiaChi.DataBindings.Add("Text",         bs, "diachi",       true, DataSourceUpdateMode.Never);
            dtp_NgayVaoLam.DataBindings.Add("Value",    bs, "ngayvaolam",   true, DataSourceUpdateMode.Never);
            txt_Luong.DataBindings.Add("Text",          bs, "luongcoban",   true, DataSourceUpdateMode.Never, "", "N0");
        }

        // Bật/tắt các nút và ô nhập liệu tuỳ theo chế độ: isXem=true → xem/tìm, isXem=false → nhập liệu
        private void SetTrangThai(bool isXem)
        {

            btn_Them.Enabled = isXem;
            btn_Sua.Enabled  = isXem;
            btn_Xoa.Enabled  = isXem;

            btn_Luu.Enabled = !isXem;
            btn_Huy.Enabled = !isXem;

            // Nút tìm kiếm chỉ hiển thị khi ở chế độ xem
            btn_TimKiem.Enabled = isXem;
            btn_XoaTim.Enabled  = isXem;

            txt_HoTen.ReadOnly      = isXem && !isDangTimKiem;
            cbo_GioiTinh.Enabled    = !isXem || isDangTimKiem;
            dtp_NgaySinh.Enabled    = !isXem;   // DatePicker không dùng làm tiêu chí tìm
            txt_SoDienThoai.ReadOnly = isXem && !isDangTimKiem;
            txt_Email.ReadOnly       = isXem && !isDangTimKiem;
            txt_DiaChi.ReadOnly      = isXem && !isDangTimKiem;
            dtp_NgayVaoLam.Enabled  = !isXem;   // DatePicker không dùng làm tiêu chí tìm
            txt_Luong.ReadOnly       = true;     // Luôn readonly trong tìm kiếm; chỉ mở khi Thêm/Sửa

            // Khi nhập liệu thật sự mới mở lương
            if (!isXem) txt_Luong.ReadOnly = false;

            dgv_NhanVien.Enabled = isXem;

            // Đổi màu groupBox1 để nhắc nhở mode tìm kiếm
            if (isDangTimKiem && isXem)
                groupBox1.Text = "🔍 Đang tìm kiếm – Nhập tiêu chí vào các ô bên dưới rồi bấm \"Tìm kiếm\"";
            else
                groupBox1.Text = "Thông tin nhân viên";
        }

        // Khởi tạo form trống để nhập thêm nhân viên mới
        private void btn_Them_Click(object sender, EventArgs e)
        {
            isDangTimKiem = false;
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

        // Mở khóa các ô nhập liệu để chỉnh sửa nhân viên đang được chọn trên lưới
        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(lbl_MaNV.Text) || lbl_MaNV.Text == "Tự động") return;
            isDangTimKiem = false;
            isThem = false;
            SetTrangThai(false);
        }

        // Kiểm tra hợp lệ rồi lưu (INSERT hoặc UPDATE) thông tin nhân viên vào database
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
                    cmd.Parameters.AddWithValue("@tennv",      txt_HoTen.Text.Trim());
                    cmd.Parameters.AddWithValue("@ngaysinh",   dtp_NgaySinh.Value.Date);
                    cmd.Parameters.AddWithValue("@gioitinh",   cbo_GioiTinh.Text);
                    cmd.Parameters.AddWithValue("@sdt",        txt_SoDienThoai.Text.Trim());
                    string emailVal = txt_Email.Text.Trim();
                    cmd.Parameters.AddWithValue("@email",      string.IsNullOrEmpty(emailVal) ? (object)DBNull.Value : emailVal);
                    cmd.Parameters.AddWithValue("@diachi",     txt_DiaChi.Text.Trim());
                    cmd.Parameters.AddWithValue("@ngayvaolam", dtp_NgayVaoLam.Value.Date);
                    cmd.Parameters.AddWithValue("@luong",      luong);

                    if (!isThem) cmd.Parameters.AddWithValue("@manv", lbl_MaNV.Text);

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Lưu dữ liệu nhân viên thành công!", "Thông báo");
                        isDangTimKiem = false;
                        SetTrangThai(true);
                        LoadData();
                        SetupBinding();
                    }
                }
                catch (MySqlException ex)
                {
                    if (ex.Number == 1062)
                    {
                        if (ex.Message.Contains("email"))
                            MessageBox.Show("Email này đã tồn tại, vui lòng dùng email khác!", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        else if (ex.Message.Contains("sodienthoai"))
                            MessageBox.Show("Số điện thoại này đã tồn tại, vui lòng kiểm tra lại!", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        else
                            MessageBox.Show("Dữ liệu bị trùng lặp, vui lòng kiểm tra lại!", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else if (ex.Number == 1452)
                        MessageBox.Show("Dữ liệu không hợp lệ, vui lòng kiểm tra lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else
                        MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi không xác định: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Hủy thao tác đang thực hiện, trả dữ liệu về trạng thái trước đó
        private void btn_Huy_Click(object sender, EventArgs e)
        {
            isDangTimKiem = false;
            SetTrangThai(true);
            bs.ResetCurrentItem();
        }

        // Xóa nhân viên đang được chọn, xử lý lỗi ràng buộc khóa ngoại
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
                            MessageBox.Show("Không thể xóa do nhân viên này đang liên kết với Hóa đơn hoặc Tài khoản!",
                                "Lỗi ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        else
                            MessageBox.Show("Lỗi CSDL: " + ex.Message);
                    }
                }
            }
        }

        // Bấm lần 1: bật chế độ tìm kiếm, mở các ô nhập liệu để nhập tiêu chí
        // Bấm lần 2: thực hiện truy vấn với tiêu chí đã nhập
        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            // Bật chế độ tìm kiếm: mở các ô nhập liệu để nhập tiêu chí
            if (!isDangTimKiem)
            {
                isDangTimKiem = true;

                // Xóa trắng binding để user nhập tiêu chí tự do
                txt_HoTen.DataBindings.Clear();
                txt_SoDienThoai.DataBindings.Clear();
                txt_Email.DataBindings.Clear();
                txt_DiaChi.DataBindings.Clear();
                cbo_GioiTinh.DataBindings.Clear();

                // Xóa nội dung để user dễ nhập tiêu chí
                txt_HoTen.Text       = "";
                txt_SoDienThoai.Text = "";
                txt_Email.Text       = "";
                txt_DiaChi.Text      = "";
                // Thêm lựa chọn "Tất cả" vào combobox giới tính nếu chưa có
                if (cbo_GioiTinh.Items.Count > 0 && cbo_GioiTinh.Items[0].ToString() != "--- Tất cả ---")
                    cbo_GioiTinh.Items.Insert(0, "--- Tất cả ---");
                cbo_GioiTinh.SelectedIndex = 0;

                // Cập nhật giao diện để mở các ô nhập liệu
                SetTrangThai(true);

                txt_HoTen.Focus();
                return;
            }

            // Lần bấm thứ 2 (sau khi đã nhập tiêu chí): thực hiện tìm kiếm
            string gt = cbo_GioiTinh.Text == "--- Tất cả ---" ? "" : cbo_GioiTinh.Text;

            LoadData(
                hoTen:    txt_HoTen.Text,
                sdt:      txt_SoDienThoai.Text,
                email:    txt_Email.Text,
                diaChi:   txt_DiaChi.Text,
                gioiTinh: gt
            );

            // Sau khi tìm xong, binding lại để click vào lưới thì ô nhập liệu hiện dữ liệu đúng
            SetupBinding();
        }

        // Xóa bộ lọc, tải lại toàn bộ danh sách nhân viên
        private void btn_XoaTim_Click(object sender, EventArgs e)
        {
            isDangTimKiem = false;

            // Khôi phục combobox giới tính (bỏ mục "Tất cả" nếu đã thêm)
            if (cbo_GioiTinh.Items.Count > 0 && cbo_GioiTinh.Items[0].ToString() == "--- Tất cả ---")
                cbo_GioiTinh.Items.RemoveAt(0);

            SetTrangThai(true);
            LoadData();
            SetupBinding();
        }
    }
}
