using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;


namespace qlquantrasua2
{
    public class BoCoGianGiaoDien
    {
        private readonly Form form;

        private readonly Size kichThuocFormBanDau;

        private readonly Dictionary<Control, ThongTinDieuKhien>
            danhSachDieuKhien =
                new Dictionary<Control, ThongTinDieuKhien>();

        private class ThongTinDieuKhien
        {
            public Rectangle ViTriKichThuoc { get; set; }

            public float CoChu { get; set; }
        }

        public BoCoGianGiaoDien(Form form)
        {
            this.form = form;

            kichThuocFormBanDau = form.ClientSize;

            LuuThongTinDieuKhien(form);

            form.Resize += Form_Resize;
        }

        private void LuuThongTinDieuKhien(Control cha)
        {
            foreach (Control dieuKhien in cha.Controls)
            {
                danhSachDieuKhien[dieuKhien] =
                    new ThongTinDieuKhien
                    {
                        ViTriKichThuoc = dieuKhien.Bounds,
                        CoChu = dieuKhien.Font.Size
                    };

                if (dieuKhien.Controls.Count > 0)
                {
                    LuuThongTinDieuKhien(dieuKhien);
                }
            }
        }

        private void Form_Resize(object sender, EventArgs e)
        {
            float tiLeNgang =
                (float)form.ClientSize.Width /
                kichThuocFormBanDau.Width;

            float tiLeDoc =
                (float)form.ClientSize.Height /
                kichThuocFormBanDau.Height;

            ThayDoiKichThuoc(form, tiLeNgang, tiLeDoc);
        }

        private void ThayDoiKichThuoc(
            Control cha,
            float tiLeNgang,
            float tiLeDoc)
        {
            foreach (Control dieuKhien in cha.Controls)
            {
                if (!danhSachDieuKhien.ContainsKey(dieuKhien))
                    continue;

                var thongTin =
                    danhSachDieuKhien[dieuKhien];

                dieuKhien.Left =
                    (int)(thongTin.ViTriKichThuoc.Left * tiLeNgang);

                dieuKhien.Top =
                    (int)(thongTin.ViTriKichThuoc.Top * tiLeDoc);

                dieuKhien.Width =
                    (int)(thongTin.ViTriKichThuoc.Width * tiLeNgang);

                dieuKhien.Height =
                    (int)(thongTin.ViTriKichThuoc.Height * tiLeDoc);

                float tiLeCoChu =
                    Math.Min(tiLeNgang, tiLeDoc);

                dieuKhien.Font =
                    new Font(
                        dieuKhien.Font.FontFamily,
                        thongTin.CoChu * tiLeCoChu,
                        dieuKhien.Font.Style);

                if (dieuKhien.Controls.Count > 0)
                {
                    ThayDoiKichThuoc(
                        dieuKhien,
                        tiLeNgang,
                        tiLeDoc);
                }
            }
        }
    }
}
