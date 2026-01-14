using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace CollegeManagement
{
    public partial class frmStudentUpdate : Form
    {
        public frmStudentUpdate(string sid)
        {
            InitializeComponent();
            SetStudentInfo(sid);
        }

        public void SetStudentInfo(string sid) 
        {
            string query = "";
            query = "SELECT * FROM Students WHERE sid="+sid;

            SqlConnection con = new SqlConnection();
            con.ConnectionString = "Integrated Security=true;"+
                                   " Initial Catalog=College;"+
                                   " Data Source='Shahzad-PC\\SQLEXPRESS';";
            SqlCommand com = new SqlCommand();
            com.Connection = con;
            com.CommandText = query;
            SqlDataAdapter DAA = new SqlDataAdapter();
            DataSet DS = new DataSet();
            DataTable DT = new DataTable();
            DAA.SelectCommand = com;
            try
            {
                con.Open();
                DAA.Fill(DS);
                DT = DS.Tables[0];
                lblSID.Text = DT.Rows[0]["sid"].ToString();
                txtSName.Text = DT.Rows[0]["sname"].ToString();
                txtSAddress.Text = DT.Rows[0]["saddress"].ToString();
                con.Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString());}
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string sqlstmt = "";
            sqlstmt = "UPDATE students SET sname = '"+ txtSName.Text +
                                        "',saddress = '" + txtSAddress.Text +
                                        "' WHERE sid=" +lblSID.Text;
            MessageBox.Show(sqlstmt);

            // This is  type (class) used to establish connection with sql server 
            SqlConnection con = new SqlConnection();

            // To set the property of connection object, ConnectionString 
            con.ConnectionString = "Integrated Security=true;" + // Windows Security 
                                   "Data Source='Shahzad-PC\\SQLEXPRESS';" + // This is the name of sql server
                                   "Initial Catalog=College;"; // This is specified the name of the database

            // To execute the sql statement against an opened connection 
            SqlCommand com = new SqlCommand();
            com.Connection = con;      // To specify the connection will be used by command object
            com.CommandText = sqlstmt; // To specify or assignment the sql statement that executed by the command object

            try
            {
                con.Open(); // to open the connection with sql server
                com.ExecuteNonQuery(); // to execute the specified sql query against opened connection
                con.Close();
                MessageBox.Show("Record is updated successfully");
                this.Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }
    }
}
