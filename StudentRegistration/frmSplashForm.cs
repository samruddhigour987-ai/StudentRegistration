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
    public partial class frmSplashForm : Form
    {
        public frmSplashForm()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            this.Hide();
            frmMainMenu f = new frmMainMenu();
            f.Show();
            
            
        }

        private void frmSplashForm_Load(object sender, EventArgs e)
        {
            timer1.Start();

        }

        
    }
}
