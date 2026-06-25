using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace qlquantrasua2
{
    public class FormCoSo : Form
    {
        private BoCoGianGiaoDien boCoGian;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Chỉ áp dụng tự co giãn cho form cấp cao nhất (frmMain).
            // ChildForm được nhúng vào Panel với Dock=Fill nên không cần.
            if (this.TopLevel)
            {
                boCoGian = new BoCoGianGiaoDien(this);
            }
        }
    }
}
