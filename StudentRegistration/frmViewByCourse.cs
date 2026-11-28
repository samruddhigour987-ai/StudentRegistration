using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Sql;
using System.Data.SqlClient;

namespace StudentRegistration
{
    public partial class frmViewByCourse : Form
    {
        public frmViewByCourse()
        {
            InitializeComponent();
        }

        SqlConnection con;
        string constr;
        SqlDataAdapter adpt;
        string sql;
        DataSet ds = new DataSet();
        SqlCommand cmd;


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (cboCourseName.Text == "")
            {
                MessageBox.Show("Please select course name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                sql = "SELECT Sr_No,  RTRIM(LTRIM(CONCAT(COALESCE(FName + ' ', ''), COALESCE(MName + ' ', ''), COALESCE(LName, '')))) AS Name, DateOfBirth, Gender, ABCID,Class, RTRIM(LTRIM(CONCAT(COALESCE(Address + ' ', ''), COALESCE(City + ' ', ''), COALESCE(PIN, '')))) AS Address, MobNo FROM StudentDetails where CourseName = '" + cboCourseName.Text + "'";
                adpt = new SqlDataAdapter(sql, con);

                DataSet ds = new DataSet();
                adpt.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];

                int c;
                c = dataGridView1.RowCount;
                lblCount.Text = "COUNT : ";
                lblCount.Text = lblCount.Text + c;
            }
        
            }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmViewByCourse_Load(object sender, EventArgs e)
        {
            constr = "Data Source=SONI;Initial Catalog=StudentRegDetails;Integrated Security=True";
            con = new SqlConnection(constr);
            con.Open();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
