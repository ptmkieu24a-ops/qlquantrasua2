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
    public partial class frmTaiKhoan : FormCoSo
    {
        ketnoiDB dbConnection = new ketnoiDB();
        BindingSource bs = new BindingSource();
        bool isThem = false;

        public frmTaiKhoan()
        {
            InitializeComponent();
        }

        private void frmTaiKhoan_Load(object sender, EventArgs e)
        {
            // Nạp sẵn combobox vai trò, load dữ liệu lưới, đặt chế độ xem
            LoadData();
            SetTrangThai(true);
        }

        // Nạp danh sách nhân viên chưa có tài khoản vào combobox (dùng khi Thêm)
        // Khi Sửa sẽ nạp lại toàn bộ để hiện nhân viên hiện tại của tài khoản đó
        private void LoadDanhSachNhanVien(bool choBaoCom = false)
        {
            using (MySqlConnection conn = dbConnection.getConnect())
            {
                try
                {
                    string sql;
                    if (choBaoCom)
                    {
                        // Khi sửa: lấy tất cả nhân viên để có thể hiển thị đúng nhân viên hiện tại
                        sql = "SELECT manhanvien, tennhanvien FROM nhanvien ORDER BY tennhanvien";
                    }
                    else
                    {
                        // Khi thêm mới: chỉ lấy nhân viên chưa có tài khoản
                        sql = @"SELECT manhanvien, tennhanvien FROM nhanvien
                                WHERE manhanvien NOT IN (SELECT manhanvien FROM taikhoan)
                                ORDER BY tennhanvien";
                    }

                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cbo_NhanVien.DataSource    = dt;
                    cbo_NhanVien.DisplayMember = "tennhanvien";
                    cbo_NhanVien.ValueMember   = "manhanvien";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải danh sách nhân viên: " + ex.Message);
                }
            }
        }

        // Tải danh sách tài khoản lên lưới
        private void LoadData()
        {
            using (MySqlConnection conn = dbConnection.getConnect())
            {
                try
                {
                    string sql = @"SELECT tk.mataikhoan, tk.tendangnhap, nv.tennhanvien,
                                          tk.vaitro,
                                          CASE WHEN tk.trangthai = 1 THEN N'Hoạt động' ELSE N'Đã khóa' END AS trangthai
                                   FROM taikhoan tk
                                   JOIN nhanvien nv ON tk.manhanvien = nv.manhanvien
                                   ORDER BY tk.mataikhoan";

                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    bs.DataSource = dt;
                    dgv_TaiKhoan.DataSource = bs;

                    dgv_TaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgv_TaiKhoan.Columns["mataikhoan"].HeaderText  = "Mã TK";
                    dgv_TaiKhoan.Columns["tendangnhap"].HeaderText = "Tên Đăng Nhập";
                    dgv_TaiKhoan.Columns["tennhanvien"].HeaderText = "Nhân Viên";
                    dgv_TaiKhoan.Columns["vaitro"].HeaderText      = "Vai Trò";
                    dgv_TaiKhoan.Columns["trangthai"].HeaderText   = "Trạng Thái";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải dữ liệu tài khoản: " + ex.Message);
                }
            }
        }

        // Bật/tắt các nút và ô nhập liệu tuỳ theo chế độ: isXem=true → xem, isXem=false → nhập liệu
        private void SetTrangThai(bool isXem)
        {
            btn_Them.Enabled   = isXem;
            btn_Sua.Enabled    = isXem;
            btn_KhoaTK.Enabled = isXem;

            btn_Luu.Enabled = !isXem;
            btn_Huy.Enabled = !isXem;

            txt_TenDangNhap.ReadOnly = isXem;
            txt_MatKhau.ReadOnly     = isXem;
            cbo_NhanVien.Enabled     = !isXem;
            cbo_VaiTro.Enabled       = !isXem;

            dgv_TaiKhoan.Enabled = isXem;

            if (isXem)
                groupBox1.Text = "Thông tin tài khoản";
        }

        // Điền thông tin tài khoản từ hàng được chọn trên lưới lên các ô nhập liệu
        private void HienThiThongTinChon()
        {
            if (bs.Current == null) return;

            DataRowView row = (DataRowView)bs.Current;

            lbl_MaTK.Text        = row["mataikhoan"].ToString();
            txt_TenDangNhap.Text = row["tendangnhap"].ToString();
            txt_MatKhau.Text     = "";  // không hiện hash mật khẩu ra ngoài

            // Hiển thị trạng thái và đổi màu cho dễ nhận biết
            bool dangHoatDong       = row["trangthai"].ToString() == "Hoạt động";
            lbl_TrangThai.Text      = dangHoatDong ? "Hoạt động" : "Đã khóa";
            lbl_TrangThai.ForeColor = dangHoatDong ? System.Drawing.Color.Green : System.Drawing.Color.Red;
            btn_KhoaTK.Text         = dangHoatDong ? "Khóa TK" : "Mở khóa TK";

            cbo_VaiTro.Text = row["vaitro"].ToString();
        }

        // Cập nhật ô nhập liệu mỗi khi người dùng click chọn hàng khác trên lưới
        private void dgv_TaiKhoan_SelectionChanged(object sender, EventArgs e)
        {
            // Chỉ phản hồi khi đang ở chế độ xem (không phải đang Thêm/Sửa)
            if (btn_Them.Enabled)
                HienThiThongTinChon();
        }

        // Khởi tạo form trống để cấp tài khoản mới cho nhân viên chưa có tài khoản
        private void btn_Them_Click(object sender, EventArgs e)
        {
            isThem = true;
            lbl_MaTK.Text        = "Tự động";
            txt_TenDangNhap.Text = "";
            txt_MatKhau.Text     = "";
            lbl_TrangThai.Text   = "Hoạt động";
            lbl_TrangThai.ForeColor = System.Drawing.Color.Green;
            cbo_VaiTro.SelectedIndex = 0; // mặc định là staff

            // Nạp lại chỉ nhân viên chưa có tài khoản
            LoadDanhSachNhanVien(choBaoCom: false);

            if (cbo_NhanVien.Items.Count == 0)
            {
                MessageBox.Show("Tất cả nhân viên đã có tài khoản. Không thể thêm mới.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SetTrangThai(false);
            txt_TenDangNhap.Focus();
        }

        // Mở khóa các ô nhập liệu để chỉnh sửa tài khoản đang được chọn trên lưới
        private void btn_Sua_Click(object sender, EventArgs e)
        {
            // lbl_MaTK là "---" khi chưa chọn hàng nào trên lưới
            if (string.IsNullOrEmpty(lbl_MaTK.Text) || lbl_MaTK.Text == "---")
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa từ danh sách!", "Thông báo");
                return;
            }

            isThem = false;

            // Khi sửa, nạp toàn bộ nhân viên vào combobox để hiện đúng nhân viên hiện tại
            LoadDanhSachNhanVien(choBaoCom: true);

            // Chọn lại đúng nhân viên đang liên kết với tài khoản này
            if (bs.Current != null)
            {
                DataRowView row = (DataRowView)bs.Current;
                // Tìm manhanvien của tài khoản đang chọn trong DB
                using (MySqlConnection conn = dbConnection.getConnect())
                {
                    try
                    {
                        string sql = "SELECT manhanvien FROM taikhoan WHERE mataikhoan = @matk";
                        MySqlCommand cmd = new MySqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@matk", lbl_MaTK.Text);
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                            cbo_NhanVien.SelectedValue = Convert.ToInt32(result);
                    }
                    catch { }
                }
            }

            SetTrangThai(false);
            txt_TenDangNhap.Focus();
        }

        // Kiểm tra hợp lệ rồi lưu (INSERT hoặc UPDATE) tài khoản vào database
        private void btn_Luu_Click(object sender, EventArgs e)
        {
            string tenDN = txt_TenDangNhap.Text.Trim();
            string matKhau = txt_MatKhau.Text;

            if (string.IsNullOrWhiteSpace(tenDN))
            {
                MessageBox.Show("Tên đăng nhập không được để trống!", "Lỗi");
                txt_TenDangNhap.Focus();
                return;
            }

            if (isThem && string.IsNullOrWhiteSpace(matKhau))
            {
                MessageBox.Show("Mật khẩu không được để trống khi tạo tài khoản mới!", "Lỗi");
                txt_MatKhau.Focus();
                return;
            }

            // Khi sửa: chỉ validate độ dài nếu user có nhập mật khẩu mới
            if (!string.IsNullOrWhiteSpace(matKhau) && matKhau.Length < 6)
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự!", "Lỗi");
                txt_MatKhau.Focus();
                return;
            }

            if (cbo_NhanVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên!", "Lỗi");
                return;
            }

            int manhanvien = Convert.ToInt32(cbo_NhanVien.SelectedValue);
            string vaitro  = cbo_VaiTro.Text;

            using (MySqlConnection conn = dbConnection.getConnect())
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd;

                    if (isThem)
                    {
                        // Mã hóa mật khẩu bằng BCrypt trước khi lưu (nhất quán với frmDangNhap)
                        string hash = BCrypt.Net.BCrypt.HashPassword(matKhau);
                        string sql  = @"INSERT INTO taikhoan (tendangnhap, matkhau, manhanvien, vaitro, trangthai)
                                        VALUES (@ten, @mk, @manv, @vaitro, 1)";
                        cmd = new MySqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@ten",    tenDN);
                        cmd.Parameters.AddWithValue("@mk",     hash);
                        cmd.Parameters.AddWithValue("@manv",   manhanvien);
                        cmd.Parameters.AddWithValue("@vaitro", vaitro);
                    }
                    else
                    {
                        // Khi sửa: nếu ô mật khẩu để trống thì giữ mật khẩu cũ, không đổi
                        if (!string.IsNullOrWhiteSpace(matKhau))
                        {
                            string hash = BCrypt.Net.BCrypt.HashPassword(matKhau);
                            string sql  = @"UPDATE taikhoan SET tendangnhap=@ten, matkhau=@mk,
                                            manhanvien=@manv, vaitro=@vaitro WHERE mataikhoan=@matk";
                            cmd = new MySqlCommand(sql, conn);
                            cmd.Parameters.AddWithValue("@mk", hash);
                        }
                        else
                        {
                            // Không đổi mật khẩu
                            string sql = @"UPDATE taikhoan SET tendangnhap=@ten,
                                           manhanvien=@manv, vaitro=@vaitro WHERE mataikhoan=@matk";
                            cmd = new MySqlCommand(sql, conn);
                        }

                        cmd.Parameters.AddWithValue("@ten",    tenDN);
                        cmd.Parameters.AddWithValue("@manv",   manhanvien);
                        cmd.Parameters.AddWithValue("@vaitro", vaitro);
                        cmd.Parameters.AddWithValue("@matk",   lbl_MaTK.Text);
                    }

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("Lưu tài khoản thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        SetTrangThai(true);
                        LoadData();
                        XoaTrang();
                    }
                }
                catch (MySqlException ex)
                {
                    if (ex.Number == 1062)
                        MessageBox.Show("Tên đăng nhập này đã tồn tại, vui lòng chọn tên khác!",
                            "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    else if (ex.Number == 1452)
                        MessageBox.Show("Nhân viên không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else
                        MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Hủy thao tác đang thực hiện, trả giao diện về chế độ xem
        private void btn_Huy_Click(object sender, EventArgs e)
        {
            SetTrangThai(true);
            XoaTrang();
        }

        // Khóa hoặc mở khóa tài khoản đang được chọn (đảo trangthai 1 ↔ 0)
        private void btn_KhoaTK_Click(object sender, EventArgs e)
        {
            // lbl_MaTK là "---" khi chưa chọn hàng nào trên lưới
            if (string.IsNullOrEmpty(lbl_MaTK.Text) || lbl_MaTK.Text == "---")
            {
                MessageBox.Show("Vui lòng chọn tài khoản từ danh sách!", "Thông báo");
                return;
            }

            // Không cho khóa chính tài khoản mình đang đăng nhập
            if (lbl_MaTK.Text == UserSession.mataikhoan.ToString())
            {
                MessageBox.Show("Không thể khóa tài khoản đang đăng nhập!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool dangHoatDong = lbl_TrangThai.Text == "Hoạt động";
            string hanhDong   = dangHoatDong ? "khóa" : "mở khóa";

            if (MessageBox.Show($"Bạn có chắc muốn {hanhDong} tài khoản này?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using (MySqlConnection conn = dbConnection.getConnect())
            {
                try
                {
                    conn.Open();
                    // Đảo trangthai: 1→0 (khóa) hoặc 0→1 (mở khóa)
                    int trangthaIMoi = dangHoatDong ? 0 : 1;
                    string sql = "UPDATE taikhoan SET trangthai = @tt WHERE mataikhoan = @matk";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@tt",   trangthaIMoi);
                    cmd.Parameters.AddWithValue("@matk", lbl_MaTK.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show($"Đã {hanhDong} tài khoản thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    XoaTrang();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Reset các ô nhập liệu về trạng thái trống / mặc định
        private void XoaTrang()
        {
            lbl_MaTK.Text           = "---";
            txt_TenDangNhap.Text    = "";
            txt_MatKhau.Text        = "";
            lbl_TrangThai.Text      = "---";
            lbl_TrangThai.ForeColor = System.Drawing.SystemColors.ControlText;
            btn_KhoaTK.Text         = "Khóa TK";
            cbo_VaiTro.SelectedIndex = 0;
        }
    }
}
