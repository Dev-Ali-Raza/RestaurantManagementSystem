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
using System.IO;

namespace RMS
{
    public partial class frmCustomer : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnection dbcon = new DBConnection();
        frmCustomerlist plist;
        SqlDataReader dr;
        public frmCustomer(frmCustomerlist fm)
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.MyConnection());
            plist = fm;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
              
                if (MessageBox.Show("Are you sure you want to add this product?", "Save Product", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    cn.Open();
                    cm = new SqlCommand("INSERT INTO tblCustomer(cname,mobile,houseno,address,nearby) VALUES (@cname,@mobile,@houseno,@address,@nearby)", cn);
                    cm.Parameters.AddWithValue("@cname", txtcode.Text);
                    cm.Parameters.AddWithValue("@mobile", txtname.Text);
                    cm.Parameters.AddWithValue("@houseno", txtcostprice.Text);
                    cm.Parameters.AddWithValue("@address", txtsellprice.Text);
                    cm.Parameters.AddWithValue("@nearby", textBox1.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Product has been Successfully Saved. ");
                    clear();
                    plist.LoadRecords();

                }
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }
        public void clear()
        {
            txtcode.Clear();
            txtname.Clear();
            txtcostprice.Clear();
            txtsellprice.Clear();
            txtcode.Focus();

            btnSave.Enabled = true;
            btnUpdate.Enabled = false;

        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
               
                if (MessageBox.Show("Are you sure you want to Update this product?", "Update Product", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    cn.Open();
                    cm = new SqlCommand("UPDATE tblCustomer SET cname=@cname,houseno=@houseno,address=@address,nearby=@nearby where mobile like @mobile", cn);
                    cm.Parameters.AddWithValue("@cname", txtcode.Text);
                    cm.Parameters.AddWithValue("@mobile", txtname.Text);
                    cm.Parameters.AddWithValue("@houseno", txtcostprice.Text);
                    cm.Parameters.AddWithValue("@address", txtsellprice.Text);
                    cm.Parameters.AddWithValue("@nearby", textBox1.Text);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Product has been Successfully Update. ");
                    clear();
                    plist.LoadRecords();
                    this.Dispose();

                }
            }
            catch (Exception ex)
            {
                cn.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            clear();
        }
    }
}
