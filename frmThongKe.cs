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
    public partial class frmThongKe : FormCoSo
    {
        ketnoiDB dbConnection = new ketnoiDB();

        public frmThongKe()
        {
            InitializeComponent();
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            // Set thời gian mặc định: Từ đầu tháng đến hiện tại
            dtp_TuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtp_DenNgay.Value = DateTime.Now;
        }

        private void btn_XemThongKe_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = dtp_TuNgay.Value.Date;
            // Dùng < ngàyKếTiếp để bao phủ toàn bộ ngày cuối 
            DateTime denNgayKeTiep = dtp_DenNgay.Value.Date.AddDays(1);

            if (tuNgay >= denNgayKeTiep)
            {
                MessageBox.Show("Từ ngày không được lớn hơn hoặc bằng Đến ngày!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection conn = dbConnection.getConnect())
            {
                try
                {
                    conn.Open();

                    // TAB 1: Tổng quan toàn diện (chỉ tính hóa đơn đã thanh toán)
                    string sqlTongQuan = @"
                        SELECT
                            COUNT(CASE WHEN trangthai = 'dathanhtoan' THEN 1 END)       AS SoHoaDonThanhCong,
                            COUNT(CASE WHEN trangthai = 'dahuy'        THEN 1 END)       AS SoHoaDonDaHuy,
                            IFNULL(SUM(CASE WHEN trangthai = 'dathanhtoan' THEN tongtien ELSE 0 END), 0)
                                                                                         AS TongDoanhThu,
                            IFNULL(AVG(CASE WHEN trangthai = 'dathanhtoan' THEN tongtien END), 0)
                                                                                         AS TrungBinhHoaDon,
                            COUNT(DISTINCT CASE WHEN trangthai = 'dathanhtoan' AND makhachhang IS NOT NULL
                                               THEN makhachhang END)                     AS SoKhachThanhVien
                        FROM hoadon
                        WHERE ngaylap >= @tuNgay AND ngaylap < @denNgay";

                    MySqlCommand cmd1 = new MySqlCommand(sqlTongQuan, conn);
                    cmd1.Parameters.AddWithValue("@tuNgay", tuNgay);
                    cmd1.Parameters.AddWithValue("@denNgay", denNgayKeTiep);

                    MySqlDataAdapter da1 = new MySqlDataAdapter(cmd1);
                    DataTable dtTongQuan = new DataTable();
                    da1.Fill(dtTongQuan);

                    // Đặt tiêu đề cột 
                    dtTongQuan.Columns["SoHoaDonThanhCong"].ColumnName = "Số HĐ Thành Công";
                    dtTongQuan.Columns["SoHoaDonDaHuy"].ColumnName     = "Số HĐ Đã Hủy";
                    dtTongQuan.Columns["TongDoanhThu"].ColumnName       = "Tổng Doanh Thu (VNĐ)";
                    dtTongQuan.Columns["TrungBinhHoaDon"].ColumnName    = "Trung Bình / HĐ (VNĐ)";
                    dtTongQuan.Columns["SoKhachThanhVien"].ColumnName   = "Số Khách Thành Viên";

                    dgv_TongQuan.DataSource = dtTongQuan;

                    // Định dạng số tiền
                    dgv_TongQuan.Columns["Tổng Doanh Thu (VNĐ)"].DefaultCellStyle.Format    = "N0";
                    dgv_TongQuan.Columns["Trung Bình / HĐ (VNĐ)"].DefaultCellStyle.Format   = "N0";

                    // Thông báo nếu không có hóa đơn nào
                    if (dtTongQuan.Rows.Count == 0 ||
                        Convert.ToInt32(dtTongQuan.Rows[0]["Số HĐ Thành Công"]) == 0)
                    {
                        MessageBox.Show("Không có hóa đơn thanh toán nào trong khoảng thời gian đã chọn.",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    // TAB 2: Doanh thu theo danh mục (lọc hóa đơn hủy)
                    string sqlDoanhThuDM = @"
                        SELECT 
                            d.tendanhmuc                        AS TenDanhMuc,
                            SUM(ct.soluong * ct.dongia)         AS DoanhThu,
                            ROUND(
                                SUM(ct.soluong * ct.dongia) * 100.0 /
                                NULLIF((SELECT SUM(ct2.soluong * ct2.dongia)
                                        FROM chitiethoadon ct2
                                        JOIN hoadon hd2 ON ct2.mahoadon = hd2.mahoadon
                                        WHERE hd2.ngaylap >= @tuNgay AND hd2.ngaylap < @denNgay
                                          AND hd2.trangthai = 'dathanhtoan'), 0)
                            , 2)                                AS TyLePhanTram
                        FROM hoadon hd
                        JOIN chitiethoadon ct ON hd.mahoadon = ct.mahoadon
                        JOIN mon m            ON ct.mamon    = m.mamon
                        JOIN danhmuc d        ON m.madanhmuc = d.madanhmuc
                        WHERE hd.ngaylap >= @tuNgay AND hd.ngaylap < @denNgay
                          AND hd.trangthai = 'dathanhtoan'
                        GROUP BY d.madanhmuc, d.tendanhmuc
                        ORDER BY DoanhThu DESC";

                    MySqlCommand cmd2 = new MySqlCommand(sqlDoanhThuDM, conn);
                    cmd2.Parameters.AddWithValue("@tuNgay", tuNgay);
                    cmd2.Parameters.AddWithValue("@denNgay", denNgayKeTiep);

                    MySqlDataAdapter da2 = new MySqlDataAdapter(cmd2);
                    DataTable dtDoanhThuDM = new DataTable();
                    da2.Fill(dtDoanhThuDM);

                    dtDoanhThuDM.Columns["TenDanhMuc"].ColumnName      = "Tên Danh Mục";
                    dtDoanhThuDM.Columns["DoanhThu"].ColumnName        = "Doanh Thu (VNĐ)";
                    dtDoanhThuDM.Columns["TyLePhanTram"].ColumnName    = "Tỷ Lệ (%)";

                    dgv_DoanhThuDM.DataSource = dtDoanhThuDM;
                    dgv_DoanhThuDM.Columns["Doanh Thu (VNĐ)"].DefaultCellStyle.Format = "N0";

                    if (dtDoanhThuDM.Rows.Count == 0)
                        dgv_DoanhThuDM.DataSource = null;


                    // TAB 3: Top 5 món bán chạy (lọc hóa đơn hủy)
                    string sqlTopMon = @"
                        SELECT 
                            m.tenmon                            AS TenMon,
                            SUM(ct.soluong)                     AS SoLuongBan,
                            SUM(ct.soluong * ct.dongia)         AS TongTien
                        FROM chitiethoadon ct
                        JOIN hoadon hd ON ct.mahoadon = hd.mahoadon
                        JOIN mon m     ON ct.mamon    = m.mamon
                        WHERE hd.ngaylap >= @tuNgay AND hd.ngaylap < @denNgay
                          AND hd.trangthai = 'dathanhtoan'
                        GROUP BY m.mamon, m.tenmon
                        ORDER BY SoLuongBan DESC
                        LIMIT 5";

                    MySqlCommand cmd3 = new MySqlCommand(sqlTopMon, conn);
                    cmd3.Parameters.AddWithValue("@tuNgay", tuNgay);
                    cmd3.Parameters.AddWithValue("@denNgay", denNgayKeTiep);

                    MySqlDataAdapter da3 = new MySqlDataAdapter(cmd3);
                    DataTable dtTopMon = new DataTable();
                    da3.Fill(dtTopMon);

                    dtTopMon.Columns["TenMon"].ColumnName      = "Tên Món";
                    dtTopMon.Columns["SoLuongBan"].ColumnName  = "Số Lượng Bán";
                    dtTopMon.Columns["TongTien"].ColumnName    = "Tổng Tiền (VNĐ)";

                    dgv_TopMon.DataSource = dtTopMon;
                    dgv_TopMon.Columns["Tổng Tiền (VNĐ)"].DefaultCellStyle.Format = "N0";

                    if (dtTopMon.Rows.Count == 0)
                        dgv_TopMon.DataSource = null;

                    // TAB 4: Doanh thu theo nhân viên
                    
                    string sqlNhanVien = @"
                        SELECT 
                            nv.tennhanvien                      AS TenNhanVien,
                            COUNT(hd.mahoadon)                  AS SoHoaDon,
                            IFNULL(SUM(hd.tongtien), 0)         AS DoanhThu,
                            IFNULL(AVG(hd.tongtien), 0)         AS TrungBinhHD
                        FROM nhanvien nv
                        LEFT JOIN hoadon hd ON nv.manhanvien = hd.manhanvien
                                           AND hd.ngaylap >= @tuNgay
                                           AND hd.ngaylap  <  @denNgay
                                           AND hd.trangthai = 'dathanhtoan'
                        GROUP BY nv.manhanvien, nv.tennhanvien
                        ORDER BY DoanhThu DESC";

                    MySqlCommand cmd4 = new MySqlCommand(sqlNhanVien, conn);
                    cmd4.Parameters.AddWithValue("@tuNgay", tuNgay);
                    cmd4.Parameters.AddWithValue("@denNgay", denNgayKeTiep);

                    MySqlDataAdapter da4 = new MySqlDataAdapter(cmd4);
                    DataTable dtNhanVien = new DataTable();
                    da4.Fill(dtNhanVien);

                    dtNhanVien.Columns["TenNhanVien"].ColumnName  = "Tên Nhân Viên";
                    dtNhanVien.Columns["SoHoaDon"].ColumnName     = "Số Hóa Đơn";
                    dtNhanVien.Columns["DoanhThu"].ColumnName     = "Doanh Thu (VNĐ)";
                    dtNhanVien.Columns["TrungBinhHD"].ColumnName  = "Trung Bình / HĐ (VNĐ)";

                    dgv_NhanVien.DataSource = dtNhanVien;
                    dgv_NhanVien.Columns["Doanh Thu (VNĐ)"].DefaultCellStyle.Format    = "N0";
                    dgv_NhanVien.Columns["Trung Bình / HĐ (VNĐ)"].DefaultCellStyle.Format = "N0";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi truy xuất thống kê: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_Dong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
