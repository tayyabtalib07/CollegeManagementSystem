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
    public partial class frmStudentInsert : Form
    {
        public frmStudentInsert()
        {
            InitializeComponent();
            SetStudentID();
        }

        private void SetStudentID() 
        {
            int SID = 0;
            string sqlstmt = "";
            sqlstmt = "SELECT isnull(max(sid),0)+1 FROM students";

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
                SID = Convert.ToInt32(com.ExecuteScalar()); // To retrieve the single scaler (numeric) value
                con.Close();

                lblSID.Text = SID.ToString();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string sqlstmt = "";
            sqlstmt = "INSERT INTO students(sid,sname,saddress) VALUES(" +lblSID.Text +
                                                                    ",'" +txtSName.Text + 
                                                                    "','"+txtSAddress.Text+
                                                                    "')";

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
                MessageBox.Show("Record is save successfully");
                SetStudentID();                
                txtSName.Text = "";
                txtSAddress.Text = "";
                txtSName.Focus();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmStudentView f = new frmStudentView();
            f.Show();
        }
    }
}
