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
    public partial class frmCustomerlist : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnection dbcon = new DBConnection();
        SqlDataReader dr;
        frmPOS fp;
        public frmCustomerlist(frmPOS fs)
        {
            InitializeComponent();

            cn = new SqlConnection(dbcon.MyConnection());
            fp = fs;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            frmCustomer f = new frmCustomer(this);
            f.btnSave.Enabled = true;
            f.btnUpdate.Enabled = false;
            f.ShowDialog();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dataGridView1.Columns[e.ColumnIndex].Name;
            if (colName == "Edit")
            {
                frmCustomer fm = new frmCustomer(this);
                fm.txtname.Enabled = false;
                fm.txtcode.Focus();
                fm.btnSave.Enabled = false;
                fm.btnUpdate.Enabled = true;
                fm.txtcode.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                fm.txtname.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                fm.txtcostprice.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                fm.txtsellprice.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();
                fm.textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();
                fm.ShowDialog();
            }
            else if (colName == "Delete")
            {
                if (MessageBox.Show("Are you sure you want to delete this record?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    
                    cn.Open();
                    cm = new SqlCommand("delete from tblCustomer where mobile like '" + dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString() + "'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();


                    LoadRecords();
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        public void LoadRecords()
        {
            int i = 0;
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("select * from tblCustomer where mobile like '%" + txtSearch.Text + "%'", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                dataGridView1.Rows.Add(i, dr[1].ToString(), dr[0].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString());
            }
            cn.Close();
        }

        public void LoadRecordsfrompos()
        {
            int i = 0;
            dataGridView1.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("select * from tblCustomer where mobile like '%" + fp.metroTextBox1.Text + "%'", cn);
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                dataGridView1.Rows.Add(i, dr[1].ToString(), dr[0].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString());
            }
            cn.Close();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadRecords();
        }
    }
}
