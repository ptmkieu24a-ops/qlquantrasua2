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
    public partial class frmBanHang : FormCoSo
    {
        ketnoiDB dbConnection = new ketnoiDB();
        DataTable dtMon = new DataTable();
        public frmBanHang()
        {
            InitializeComponent();
        }

        private void frmBanHang_Load(object sender, EventArgs e)
        {
            txt_MaHD.Text = "Tự động";
            dtp_NgayLap.Value = DateTime.Now;

            LoadKhachHang();
            LoadNhanVien();
            LoadDanhSachMonLenGrid();
        }
        private void LoadKhachHang()
        {
            using (MySqlConnection conn = dbConnection.getConnect())
            {
                try
                {
                    string sql = "SELECT makhachhang, tenkhachhang FROM khachhang";
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    DataRow dr = dt.NewRow();
                    dr["makhachhang"] = -1;
                    dr["tenkhachhang"] = "--- Khách vãng lai ---";
                    dt.Rows.InsertAt(dr, 0);

                    cbo_KhachHang.DataSource = dt;
                    cbo_KhachHang.DisplayMember = "tenkhachhang";
                    cbo_KhachHang.ValueMember = "makhachhang";
                    cbo_KhachHang.SelectedIndex = 0;
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
            }
        }
        private void LoadNhanVien()
        {
            txt_NhanVien.Text = UserSession.tennhanvien;
        }
        private void LoadDanhSachMonLenGrid()
        {
            using (MySqlConnection conn = dbConnection.getConnect())
            {
                try
                {
                    string sql = "SELECT mamon, tenmon, dongia FROM mon";
                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    da.Fill(dtMon);

                    DataGridViewComboBoxColumn colMon = (DataGridViewComboBoxColumn)dgv_ChiTiet.Columns["ColMon"];
                    colMon.DataSource = dtMon;
                    colMon.DisplayMember = "tenmon";
                    colMon.ValueMember = "mamon";
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
            }
        }

        private void btn_ThemDong_Click(object sender, EventArgs e)
        {
            dgv_ChiTiet.Rows.Add();
        }

        private void btn_XoaDong_Click(object sender, EventArgs e)
        {
            if (dgv_ChiTiet.CurrentRow != null && !dgv_ChiTiet.CurrentRow.IsNewRow)
            {
                dgv_ChiTiet.Rows.Remove(dgv_ChiTiet.CurrentRow);
                TinhTongTien();
            }
        }
        private void dgv_ChiTiet_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgv_ChiTiet.Rows[e.RowIndex];

            // --- Xử lý khi chọn món ---
            if (dgv_ChiTiet.Columns[e.ColumnIndex].Name == "ColMon" && row.Cells["ColMon"].Value != null)
            {
                int mamon = Convert.ToInt32(row.Cells["ColMon"].Value);

                // Kiểm tra trùng món ở các dòng khác
                foreach (DataGridViewRow other in dgv_ChiTiet.Rows)
                {
                    if (other.IsNewRow || other.Index == e.RowIndex) continue;
                    if (other.Cells["ColMon"].Value != null && Convert.ToInt32(other.Cells["ColMon"].Value) == mamon)
                    {
                        // Tăng số lượng dòng cũ
                        int slCu = other.Cells["ColSoLuong"].Value != null ? Convert.ToInt32(other.Cells["ColSoLuong"].Value) : 0;
                        other.Cells["ColSoLuong"].Value = slCu + 1;

                        // Tính lại thành tiền dòng cũ
                        decimal dgiaCu = 0;
                        if (other.Cells["ColDonGia"].Tag != null)
                        {
                            dgiaCu = (decimal)other.Cells["ColDonGia"].Tag;
                        }
                        else if (other.Cells["ColDonGia"].Value != null)
                        {
                            decimal.TryParse(other.Cells["ColDonGia"].Value.ToString().Replace(",", ""), out dgiaCu);
                        }
                        other.Cells["ColThanhTien"].Value = (dgiaCu * (slCu + 1)).ToString("N0");

                        // Xóa dòng trùng vừa thêm bằng BeginInvoke để tránh lỗi reentrancy (SetCurrentCellAddressCore)
                        this.BeginInvoke(new Action(() =>
                        {
                            try
                            {
                                dgv_ChiTiet.Rows.Remove(row);
                                TinhTongTien();
                            }
                            catch { }
                        }));
                        return;
                    }
                }

                // Không trùng: điền đơn giá
                DataRow[] drResult = dtMon.Select("mamon = " + mamon);
                if (drResult.Length > 0)
                {
                    decimal dgia = Convert.ToDecimal(drResult[0]["dongia"]);
                    // Lưu giá trị gốc vào Tag để tính toán sau này
                    row.Cells["ColDonGia"].Tag = dgia;
                    row.Cells["ColDonGia"].Value = dgia.ToString("N0");

                    if (row.Cells["ColSoLuong"].Value == null)
                        row.Cells["ColSoLuong"].Value = 1;
                }
            }

            // --- Tính thành tiền khi số lượng thay đổi ---
            if (row.Cells["ColDonGia"].Tag != null && row.Cells["ColSoLuong"].Value != null)
            {
                decimal dgia = (decimal)row.Cells["ColDonGia"].Tag;
                int sl;
                if (!int.TryParse(row.Cells["ColSoLuong"].Value.ToString(), out sl) || sl <= 0)
                {
                    MessageBox.Show("Số lượng phải là số nguyên dương!", "Lỗi");
                    row.Cells["ColSoLuong"].Value = 1;
                    sl = 1;
                }
                row.Cells["ColThanhTien"].Value = (dgia * sl).ToString("N0");
            }

            TinhTongTien();
        }
        private void TinhTongTien()
        {
            decimal tongTien = 0;
            foreach (DataGridViewRow row in dgv_ChiTiet.Rows)
            {
                if (!row.IsNewRow && row.Cells["ColThanhTien"].Value != null)
                {
                    tongTien += Convert.ToDecimal(row.Cells["ColThanhTien"].Value);
                }
            }
            txt_TongTien.Text = tongTien.ToString("N0");
        }

        private void btn_LuuHD_Click(object sender, EventArgs e)
        {
            if (dgv_ChiTiet.Rows.Count == 0 || (dgv_ChiTiet.Rows.Count == 1 && dgv_ChiTiet.Rows[0].IsNewRow))
            {
                MessageBox.Show("Hóa đơn chưa có món nào!", "Cảnh báo");
                return;
            }

            decimal tongtienHD = 0;
            decimal.TryParse(txt_TongTien.Text.Replace(",", "").Replace(".", ""), out tongtienHD);

            int makhachhang = Convert.ToInt32(cbo_KhachHang.SelectedValue);

            using (MySqlConnection conn = dbConnection.getConnect())
            {
                conn.Open();
                MySqlTransaction trans = conn.BeginTransaction();

                try
                {
                    string sqlHD = "INSERT INTO hoadon (ngaylap, makhachhang, manhanvien, tongtien, trangthai) VALUES (@ngaylap, @makh, @manv, @tongtien, 'dathanhtoan')";
                    MySqlCommand cmdHD = new MySqlCommand(sqlHD, conn, trans);
                    cmdHD.Parameters.AddWithValue("@ngaylap", dtp_NgayLap.Value);
                    cmdHD.Parameters.AddWithValue("@makh", makhachhang == -1 ? (object)DBNull.Value : makhachhang);

                    // Lưu đúng manhanvien (không phải mataikhoan)
                    cmdHD.Parameters.AddWithValue("@manv", UserSession.manhanvien);
                    cmdHD.Parameters.AddWithValue("@tongtien", tongtienHD);
                    cmdHD.ExecuteNonQuery();

                    long mahoadon = cmdHD.LastInsertedId;

                    string sqlCT = "INSERT INTO chitiethoadon (mahoadon, mamon, soluong, dongia) VALUES (@mahd, @mamon, @sl, @dgia)";
                    MySqlCommand cmdCT = new MySqlCommand(sqlCT, conn, trans);

                    foreach (DataGridViewRow row in dgv_ChiTiet.Rows)
                    {
                        if (!row.IsNewRow && row.Cells["ColMon"].Value != null)
                        {
                            cmdCT.Parameters.Clear();
                            cmdCT.Parameters.AddWithValue("@mahd", mahoadon);
                            cmdCT.Parameters.AddWithValue("@mamon", row.Cells["ColMon"].Value);
                            cmdCT.Parameters.AddWithValue("@sl", row.Cells["ColSoLuong"].Value);
                            // Đọc giá gốc từ Tag (tránh dữ liệu đã được format)
                            decimal dgiaLuu = row.Cells["ColDonGia"].Tag != null
                                ? (decimal)row.Cells["ColDonGia"].Tag
                                : Convert.ToDecimal(row.Cells["ColDonGia"].Value.ToString().Replace(",", ""));
                            cmdCT.Parameters.AddWithValue("@dgia", dgiaLuu);
                            cmdCT.ExecuteNonQuery();
                        }
                    }

                    if (makhachhang != -1)
                    {
                        int diemCong = (int)(tongtienHD / 10000);
                        string sqlKH = "UPDATE khachhang SET diemtichluy = diemtichluy + @diem WHERE makhachhang = @makh";
                        MySqlCommand cmdKH = new MySqlCommand(sqlKH, conn, trans);
                        cmdKH.Parameters.AddWithValue("@diem", diemCong);
                        cmdKH.Parameters.AddWithValue("@makh", makhachhang);
                        cmdKH.ExecuteNonQuery();
                    }

                    trans.Commit();
                    MessageBox.Show("Lưu hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Reset form để bán tiếp (không tự đóng form)
                    dgv_ChiTiet.Rows.Clear();
                    txt_TongTien.Text = "0";
                    cbo_KhachHang.SelectedIndex = 0;
                    dtp_NgayLap.Value = DateTime.Now;
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    MessageBox.Show("Lỗi khi lưu hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_HuyHD_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn muốn xóa trắng dữ liệu để làm hóa đơn mới?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                dgv_ChiTiet.Rows.Clear();
                txt_TongTien.Text = "0";
            }
        }

    }
}
