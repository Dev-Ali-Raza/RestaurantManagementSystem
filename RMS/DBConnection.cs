using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMS
{
    class DBConnection
    {
        public string MyConnection()
        {
            
            //string con = @"Data Source=DESKTOP-1TCFGKC;Initial Catalog=RMS;Integrated Security=True";
            string con = @"Data Source=DESKTOP-36CVN0E\SQLEXPRESS;Initial Catalog=RMS;Integrated Security=True";
            return con;
        }
    }
}
