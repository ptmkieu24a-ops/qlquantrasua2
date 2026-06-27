using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qlquantrasua2
{
    internal class UserSession
    {
        public static int mataikhoan { get; set; }
        public static int manhanvien { get; set; } // Mã nhân viên thực sự (khác mataikhoan)
        public static string tennhanvien { get; set; }
        public static string vaitro { get; set; }
    }
}
