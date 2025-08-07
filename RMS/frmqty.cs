using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace RMS
{
    public partial class frmqty : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnection dbcon = new DBConnection();
        SqlDataReader dr;
        private string pcode;
        private double price;
        private string invoiceno; 
        frmPOS fpos;
        public frmqty(frmPOS frpos)
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            fpos = frpos;
        }

        public void productDetails(string pcode, double price, string invoiceno)
        {
            this.pcode = pcode;
            this.price = price;
            this.invoiceno = invoiceno;
        }
        private void txtqty_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtqty_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 46)
            {

            }
            else if (e.KeyChar == 8)
            {

            }
            else if ((e.KeyChar < 48) || (e.KeyChar > 57) )
            {
                e.Handled = true;
                if ((e.KeyChar == 13) && txtqty.Text != string.Empty)
                {
                    cn.Open();
                    cm = new SqlCommand("insert into tblsale(invoiceno,pcode,price,qty,sdate)values(@invoiceno,@pcode,@price,@qty,@sdate)", cn);
                    cm.Parameters.AddWithValue("@invoiceno", invoiceno);
                    cm.Parameters.AddWithValue("@pcode", pcode);
                    cm.Parameters.AddWithValue("@price", price);
                    cm.Parameters.AddWithValue("@qty", int.Parse(txtqty.Text));
                    cm.Parameters.AddWithValue("@sdate", DateTime.Now);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    fpos.txtproductname.Clear();
                    fpos.txtproductname.Focus();
                    fpos.loadcart();
                    this.Dispose();
                }
            }
        }
    }
}
