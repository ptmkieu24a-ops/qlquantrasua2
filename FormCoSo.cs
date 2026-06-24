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

            boCoGian = new BoCoGianGiaoDien(this);
        }
    }
}
