using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace RMS
{
    public partial class btnstock : Form
    {
       
        public btnstock()
        {
            InitializeComponent();
           

        }

        private void btnproduct_Click(object sender, EventArgs e)
        {
            frmprductlist fm = new frmprductlist();
            fm.TopLevel = false;
            panel3.Controls.Add(fm);
            fm.BringToFront();
            fm.LoadRecords();
            fm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmStock frm = new frmStock();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.LoadProduct();
            frm.Show();
        }

        private void btnStockinHistory_Click(object sender, EventArgs e)
        {
            stockinHistory frm = new stockinHistory();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        private void btnpos_Click(object sender, EventArgs e)
        {
            frmPOS pos = new frmPOS();
            pos.Show();
            pos.txtrole.Text = "Administrator";
            this.Close();
        }

        private void btnsale_Click(object sender, EventArgs e)
        {
            frmsolditem frm = new frmsolditem();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();

        }

        private void btnrecord_Click(object sender, EventArgs e)
        {
            FrmRecords frm = new FrmRecords();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        private void btndash_Click(object sender, EventArgs e)
        {
            frmDashboard frm = new frmDashboard();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();

        }

        private void btnstock_Load(object sender, EventArgs e)
        {
            Left = Top = 0;
            Width = Screen.PrimaryScreen.WorkingArea.Width;
            Height = Screen.PrimaryScreen.WorkingArea.Height;
            frmDashboard frm = new frmDashboard();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        private void btnuser_Click(object sender, EventArgs e)
        {

            frmUser frm = new frmUser();
            frm.TopLevel = false;
            panel3.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            IPROJECT.Log_in lg = new IPROJECT.Log_in();
            lg.Show();
            this.Dispose();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Do you want to close this?","CLOSE APPLICATION",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
                System.Environment.Exit(0);
                

            }
        }

        private void btncustomer_Click(object sender, EventArgs e)
        {
            frmPOS pos = new frmPOS();
            
            frmCustomerlist fm = new frmCustomerlist(pos);
            fm.TopLevel = false;
            panel3.Controls.Add(fm);
            fm.BringToFront();
            fm.LoadRecords();
            fm.Show();
        }
    }
}
