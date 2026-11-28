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
    public partial class frmEditStudentDetails : Form
    {
        public frmEditStudentDetails()
        {
            InitializeComponent();
        }
        SqlConnection con;
        string constr;
        SqlDataAdapter adpt;
        string sql;
        DataSet ds = new DataSet();
        SqlCommand cmd;

        int flag = 0;

        private void cboSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSearchBy.Text == "")
            {
                txtSearchBy.Visible = false;
                
            }
            else
            {
                txtSearchBy.Visible = true;
                cboSearchBy.Focus();
            }
        }

        private void frmEditStudentDetails_Load(object sender, EventArgs e)
        {
            constr = "Data Source=SONI;Initial Catalog=StudentRegDetails;Integrated Security=True";
            con = new SqlConnection(constr);
            con.Open();
            txtSearchBy.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Clear()
        {
            txtFName.Text = "";
            txtMName.Text = "";
            txtLName.Text = "";
            txtMothersName.Text = "";
            dtpDOB.Text = "";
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
            lblSrNo.Text = "";
            txtSearchBy.Text = "";
            txtSearchBy.Focus();

        }

        private void ByName()
        {
            try
            {
                sql = "select Sr_No, FName , MName , LName , MothersName , DateOfBirth , Gender , MotherTongue , MaritalStatus , CourseName , ABCID , Class , PIN , City , MobNo , Address from StudentDetails where FName = '" + txtSearchBy.Text + "'";
                adpt = new SqlDataAdapter(sql, con);
                adpt.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblSrNo.Text = ds.Tables[0].Rows[0]["Sr_No"].ToString();
                    txtFName.Text = ds.Tables[0].Rows[0]["FName"].ToString();
                    txtMName.Text = ds.Tables[0].Rows[0]["MName"].ToString();
                    txtLName.Text = ds.Tables[0].Rows[0]["LName"].ToString();
                    txtMothersName.Text = ds.Tables[0].Rows[0]["MothersName"].ToString();
                    dtpDOB.Text = ds.Tables[0].Rows[0]["DateOfBirth"].ToString();
                    cboGender.Text = ds.Tables[0].Rows[0]["Gender"].ToString();
                    cboMotherTongue.Text = ds.Tables[0].Rows[0]["MotherTongue"].ToString();
                    cboMaritalStatus.Text = ds.Tables[0].Rows[0]["MaritalStatus"].ToString();
                    cboCourseName.Text = ds.Tables[0].Rows[0]["CourseName"].ToString();
                    txtABCID.Text = ds.Tables[0].Rows[0]["ABCID"].ToString();
                    cboClass.Text = ds.Tables[0].Rows[0]["Class"].ToString();
                    txtPin.Text = ds.Tables[0].Rows[0]["PIN"].ToString();
                    txtCity.Text = ds.Tables[0].Rows[0]["City"].ToString();
                    txtMobNo.Text = ds.Tables[0].Rows[0]["MobNo"].ToString();
                    txtAddress.Text = ds.Tables[0].Rows[0]["Address"].ToString();

                    txtFName.Focus();
                    flag = 1;
                }
                else
                {
                    MessageBox.Show("No Record Found!", "No Records", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
                ds.Clear();
                con.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void ByMobileNo()
        {
            try
            {
                sql = "select Sr_No, FName , MName , LName , MothersName , DateOfBirth , Gender , MotherTongue , MaritalStatus , CourseName , ABCID , Class , PIN , City , MobNo , Address from StudentDetails where MobNo = " + txtSearchBy.Text + "";
                adpt = new SqlDataAdapter(sql, con);
                adpt.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblSrNo.Text = ds.Tables[0].Rows[0]["Sr_No"].ToString();
                    txtFName.Text = ds.Tables[0].Rows[0]["FName"].ToString();
                    txtMName.Text = ds.Tables[0].Rows[0]["MName"].ToString();
                    txtLName.Text = ds.Tables[0].Rows[0]["LName"].ToString();
                    txtMothersName.Text = ds.Tables[0].Rows[0]["MothersName"].ToString();
                    dtpDOB.Text = ds.Tables[0].Rows[0]["DateOfBirth"].ToString();
                    cboGender.Text = ds.Tables[0].Rows[0]["Gender"].ToString();
                    cboMotherTongue.Text = ds.Tables[0].Rows[0]["MotherTongue"].ToString();
                    cboMaritalStatus.Text = ds.Tables[0].Rows[0]["MaritalStatus"].ToString();
                    cboCourseName.Text = ds.Tables[0].Rows[0]["CourseName"].ToString();
                    txtABCID.Text = ds.Tables[0].Rows[0]["ABCID"].ToString();
                    cboClass.Text = ds.Tables[0].Rows[0]["Class"].ToString();
                    txtPin.Text = ds.Tables[0].Rows[0]["PIN"].ToString();
                    txtCity.Text = ds.Tables[0].Rows[0]["City"].ToString();
                    txtMobNo.Text = ds.Tables[0].Rows[0]["MobNo"].ToString();
                    txtAddress.Text = ds.Tables[0].Rows[0]["Address"].ToString();

                    txtFName.Focus();
                    flag = 1;
                }
                else
                {
                    MessageBox.Show("No Record Found!", "No Records", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
                ds.Clear();
                con.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {


            if (cboSearchBy.Text == "")
            {
                MessageBox.Show("Please Select An Option To Search!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cboSearchBy.Focus();
            }
            else
            {
                if (cboSearchBy.Text == "MOBILE NO")
                {
                    ByMobileNo();
                }
                else
                {
                    ByName();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (flag == 0)
            {
                MessageBox.Show("select value for searching", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cboSearchBy.Focus();
            }
            else
            {
                DialogResult dialogResult = MessageBox.Show("Are You Sure You Want To Delete ?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    try
                    {
                        con.Close();
                        sql = "Delete from StudentDetails where Sr_No = " + lblSrNo.Text + "";
                        con.Open();
                        cmd = new SqlCommand(sql, con);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Student Deleted!", "Successfully Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        con.Close();
                        con.Open();

                    }
                    catch (Exception e5)
                    {
                        MessageBox.Show(e5.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    Clear();
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (flag == 0)
            {
                MessageBox.Show("select value for searching", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cboSearchBy.Focus();
            }
            else
            {
                DialogResult dialogResult = MessageBox.Show("Are You Sure You Want To Update ?", "Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    try
                    {
                        con.Close();
                        sql = "Update StudentDetails set FName = '" + txtFName.Text + "', MName = '" + txtMName.Text + "', LName = '" + txtLName.Text + "', MothersName = '" + txtMothersName.Text + "', DateOfBirth = '" + dtpDOB.Value.ToString("yyyy-MM-dd") + "',Gender = '" + cboGender.Text + "', MotherTongue = '" + cboMotherTongue.Text + "',MaritalStatus = '" + cboMaritalStatus.Text + "', CourseName = '" + cboCourseName.Text + "',ABCID = " + txtABCID.Text + ", Class = '" + cboClass.Text + "',PIN = " + txtPin.Text + ", City = '" + txtCity.Text + "', MobNo = " + txtMobNo.Text + ", Address = '" + txtAddress.Text + "' where Sr_No = "+lblSrNo.Text+"";
                        con.Open();
                        cmd = new SqlCommand(sql, con);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Student Updated!", "Successfully Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        con.Close();
                        con.Open();

                    }
                    catch (Exception e5)
                    {
                        MessageBox.Show(e5.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    Clear();
                }
            }
        }

      
    }
}
