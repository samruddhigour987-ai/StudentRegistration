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
    public partial class frmStudentDetails : Form
    {
        public frmStudentDetails()
        {
            InitializeComponent();
        }

        SqlConnection con;
        string constr;
        SqlDataAdapter adpt;
        string sql;
        DataSet ds = new DataSet();
        SqlCommand cmd;

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFName.Text = "";
            txtMName.Text = "";
            txtLName.Text = "";
            txtMothersName.Text = "";
            cboGender.Text = "";
            cboMotherTongue.Text = "";
            cboMaritalStatus.Text = "";
            cboCourseName.Text = "";
            txtABCID.Text = "";
            cboClass.Text = "";
            txtPin.Text = "";
            txtCity.Text = "";
            txtMobNo.Text = "";
            txtAddress.Text = "";
            txtFName.Focus();
        }

        private void frmStudentDetails_Load(object sender, EventArgs e)
        {
            constr = "Data Source=SONI;Initial Catalog=StudentRegDetails;Integrated Security=True";
            con = new SqlConnection(constr);
            con.Open();

            LoadSrNo();
        }

        private void LoadSrNo()
        {
            ds = new DataSet();
            sql = "Select ISNULL(max(Sr_No)+1,1) from StudentDetails";
            adpt = new SqlDataAdapter(sql, con);

            adpt.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblSrNo.Text = ds.Tables[0].Rows[0][0].ToString();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                sql = "Insert into StudentDetails values ('" + txtFName.Text + "','" + txtMName.Text + "','" + txtLName.Text + "','" + txtMothersName.Text + "','" + dtpDOB.Value.ToString("yyyy-MM-dd") + "','" + cboGender.Text + "','" + cboMotherTongue.Text + "','" + cboMaritalStatus.Text + "','" + cboCourseName.Text + "'," + txtABCID.Text + ",'" + cboClass.Text + "'," + txtPin.Text + ",'" + txtCity.Text + "'," + txtMobNo.Text + ",'" + txtAddress.Text + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "')";
                cmd = new SqlCommand(sql, con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Student saved successfully", "Saved successfully!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnClear_Click(sender, e);
                LoadSrNo();

            }
            catch (Exception eX)
            {
                MessageBox.Show(eX.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

           
        }
    }
}
