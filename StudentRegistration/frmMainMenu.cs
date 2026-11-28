using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRegistration
{
    public partial class frmMainMenu : Form
    {
        public frmMainMenu()
        {
            InitializeComponent();
        }

       

        private void nEWToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStudentDetails f = new frmStudentDetails();
            f.MdiParent = this;
            f.Show();
        }

        private void eXITToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void aLLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmViewAll f = new frmViewAll();
            f.MdiParent = this;
            f.Show();
        }

        private void bYCOURSEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmViewByCourse f = new frmViewByCourse();
            f.MdiParent = this;
            f.Show();
        }

        private void bYCLASSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmViewByClass f = new frmViewByClass();
            f.MdiParent = this;
            f.Show();
        }

        private void eDITToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditStudentDetails f = new frmEditStudentDetails();
            f.MdiParent = this;
            f.Show();
        }

        //private void frmMainMenu_Load(object sender, EventArgs e)
        //{
            
        //    toolStripStatusLabel2.Text = "";
        //    //toolStripStatusLabel2.Spring = true;
        //    timer1.Start();
        //}

        //private void timer1_Tick(object sender, EventArgs e)
        //{
        //    tsslblDate.Text = DateTime.Today.ToLongDateString();
        //    tsslblTime.Text = DateTime.Now.ToShortTimeString();
        //}


       

        private void timer1_Tick(object sender, EventArgs e)
        {
            tsslblDate.Text = DateTime.Today.ToLongDateString();
            tsslblTime.Text = DateTime.Now.ToShortTimeString();
        }

        private void frmMainMenu_Load(object sender, EventArgs e)
        {
            toolStripStatusLabel2.Text = "";
            //toolStripStatusLabel2.Spring = true;
            timer1.Start();
        }

        private void aBOUTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Product is Licenced to : Central Perk Cafe\nVersion : 2.0\nRelease Date : April 19, 2026\nDesigned & Developed By : Mr. C. M. Bing\nContact : 8149090499\nAll Rights Reserved\n", "ABOUT", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        


    }
}
