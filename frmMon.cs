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
        string _duongDanAnhTam = ""; // Đường dẫn file ảnh gốc do user chọn (chưa copy)
        string _tenFileAnhCu = "";   // Tên file ảnh hiện tại của row đang sửa (để khôi phục khi Hủy)
        public frmMon()
        {
            InitializeComponent();
        }

        private void frmMon_Load(object sender, EventArgs e)
        {
            // Đăng ký event CellClick để click vào hàng nào thì hiện ảnh hàng đó
            dgv_hienthi.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_hienthi_CellClick);
            txt_DonGia.Leave += new System.EventHandler(this.txt_DonGia_Leave);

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
                    dgv_hienthi.Columns["dongia"].DefaultCellStyle.Format = "N0";
                    dgv_hienthi.Columns["tendanhmuc"].HeaderText = "Danh Mục";
                    dgv_hienthi.Columns["hinhanh"].Visible = false; // Ẩn cột tên hình
                    dgv_hienthi.Columns["madanhmuc"].Visible = false;

                    // Tự động chọn hàng đầu tiên và hiển thị ảnh ngay khi load
                    if (dgv_hienthi.Rows.Count > 0)
                    {
                        dgv_hienthi.CurrentCell = dgv_hienthi.Rows[0].Cells[0];
                        object cellVal = dgv_hienthi.Rows[0].Cells["hinhanh"].Value;
                        string tenfile = (cellVal != null && cellVal != DBNull.Value)
                            ? cellVal.ToString()
                            : "no-image.png";
                        if (string.IsNullOrEmpty(tenfile)) tenfile = "no-image.png";
                        ptb_HinhAnh.Tag = tenfile;
                        _tenFileAnhCu = tenfile;
                        HienThiAnh(tenfile);
                    }
                    else
                    {
                        // Danh sách trống → hiện no-image
                        HienThiAnh("no-image.png");
                    }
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
            txt_DonGia.DataBindings.Add("Text", bs, "dongia", true, DataSourceUpdateMode.Never, "", "N0");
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
            ptb_HinhAnh.Tag = "no-image.png";
            HienThiAnh("no-image.png"); // Hiển thị ảnh mặc định
        }

        // Helper: hiển thị ảnh theo tên file trong thư mục Images
        private void HienThiAnh(string tenFile)
        {
            if (string.IsNullOrEmpty(tenFile)) tenFile = "no-image.png";

            string duongDan = Path.Combine(Application.StartupPath, "Images", tenFile);
            if (File.Exists(duongDan))
            {
                // Dùng stream để không lock file trên disk
                using (var stream = new FileStream(duongDan, FileMode.Open, FileAccess.Read))
                {
                    ptb_HinhAnh.Image = Image.FromStream(stream);
                }
            }
            else
            {
                // Nếu không tìm thấy cả no-image.png thì để trống
                ptb_HinhAnh.Image = null;
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            isThem = true;
            _duongDanAnhTam = "";       // Chưa có ảnh tạm nào
            _tenFileAnhCu = "no-image.png"; // Khi hủy thêm thì trả về no-image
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
            _duongDanAnhTam = ""; // Chưa chọn ảnh mới
            // Lưu lại tên file ảnh hiện tại để khôi phục khi Hủy
            _tenFileAnhCu = ptb_HinhAnh.Tag != null ? ptb_HinhAnh.Tag.ToString() : "no-image.png";
            SetTrangThai(false);
        }

        private void btn_Huy_Click(object sender, EventArgs e)
        {
            // Xóa file ảnh tạm (nếu user đã chọn ảnh mới nhưng chưa lưu)
            if (!string.IsNullOrEmpty(_duongDanAnhTam) && File.Exists(_duongDanAnhTam))
            {
                File.Delete(_duongDanAnhTam);
            }
            _duongDanAnhTam = "";

            SetTrangThai(true);
            bs.ResetCurrentItem(); // trả lại dữ liệu cũ trên textbox

            // Khôi phục ảnh SAU khi binding đã reset — đọc thẳng từ row đang chọn trong grid
            if (dgv_hienthi.CurrentRow != null)
            {
                object cellVal = dgv_hienthi.CurrentRow.Cells["hinhanh"].Value;
                string tenfile = (cellVal != null && cellVal != DBNull.Value)
                    ? cellVal.ToString()
                    : "no-image.png";
                if (string.IsNullOrEmpty(tenfile)) tenfile = "no-image.png";
                ptb_HinhAnh.Tag = tenfile;
                _tenFileAnhCu = tenfile;
                HienThiAnh(tenfile);
            }
            else
            {
                HienThiAnh("no-image.png");
            }
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_TenMon.Text))
            {
                MessageBox.Show("Tên món không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal dgia;
            string rawDonGia = txt_DonGia.Text.Replace(",", "").Replace(".", "");
            if (!decimal.TryParse(rawDonGia, out dgia) || dgia <= 0)
            {
                MessageBox.Show("Đơn giá phải là số lớn hơn 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbo_DanhMuc.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn danh mục!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Xác định tên file ảnh sẽ lưu vào DB
            string tenFileLuu;
            if (!string.IsNullOrEmpty(_duongDanAnhTam))
            {
                // User đã chọn ảnh mới → bây giờ mới thực sự copy vào thư mục Images
                string ext = Path.GetExtension(_duongDanAnhTam);
                tenFileLuu = Guid.NewGuid().ToString() + ext;
                string destPath = Path.Combine(Application.StartupPath, "Images");
                if (!Directory.Exists(destPath)) Directory.CreateDirectory(destPath);
                File.Copy(_duongDanAnhTam, Path.Combine(destPath, tenFileLuu), true);
            }
            else
            {
                // Không chọn ảnh mới → giữ nguyên ảnh cũ
                tenFileLuu = ptb_HinhAnh.Tag != null ? ptb_HinhAnh.Tag.ToString() : "no-image.png";
            }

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
                    cmd.Parameters.AddWithValue("@hinhanh", tenFileLuu);

                    if (!isThem) cmd.Parameters.AddWithValue("@mamon", lbl_MaMon.Text);

                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Lưu dữ liệu thành công!", "Thông báo");
                        _duongDanAnhTam = ""; // Đã copy thành công, xóa đường dẫn tạm
                        ptb_HinhAnh.Tag = tenFileLuu;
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
                object cellVal = dgv_hienthi.CurrentRow.Cells["hinhanh"].Value;
                string tenfile = (cellVal != null && cellVal != DBNull.Value)
                    ? cellVal.ToString()
                    : "no-image.png";

                if (string.IsNullOrEmpty(tenfile)) tenfile = "no-image.png";

                ptb_HinhAnh.Tag = tenfile;
                _tenFileAnhCu = tenfile; // Lưu lại để khôi phục khi Hủy (mode Sửa)
                HienThiAnh(tenfile);
            }
        }

        private void btn_ChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                // Chỉ lưu đường dẫn gốc, CHƯA copy vào Images — chờ bấm Lưu mới copy
                _duongDanAnhTam = openFile.FileName;

                // Hiển thị preview trực tiếp từ đường dẫn gốc (không dùng ImageLocation để tránh lock file)
                using (var stream = new FileStream(_duongDanAnhTam, FileMode.Open, FileAccess.Read))
                {
                    ptb_HinhAnh.Image = Image.FromStream(stream);
                }
                // Tag chưa cập nhật vì chưa có tên file chính thức (sẽ đặt khi Lưu)
            }
        }

        private void txt_DonGia_Leave(object sender, EventArgs e)
        {
            decimal value;
            string raw = txt_DonGia.Text.Replace(",", "").Replace(".", "");
            if (decimal.TryParse(raw, out value))
            {
                txt_DonGia.Text = value.ToString("N0");
            }
        }
    }
}
