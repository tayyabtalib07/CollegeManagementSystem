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
    public partial class frmStudentView : Form
    {
        public frmStudentView()
        {
            InitializeComponent();
            SetStudentsView();
        }
        private void SetStudentsView() {
                        
            string sqlstmt = "";
            sqlstmt = "SELECT sid as ID, sname as Name, saddress as Address FROM students WHERE sname like '"+txtSName.Text+"%'";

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

            SqlDataAdapter DAA = new SqlDataAdapter(); // To fill the required data into the dataset
            DataSet Dss = new DataSet(); // To store the relation or tables data 

            try
            {
                con.Open(); // to open the connection with sql server

                DAA.SelectCommand = com; // To set the command object used by the data adapter object
                DAA.Fill(Dss);           // Method to fill the dataset

                DataTable DT = Dss.Tables[0]; // To extract the table from the datasets 

                dataGridView1.DataSource = DT;
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        private void txtSName_TextChanged(object sender, EventArgs e)
        {
            SetStudentsView();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SetStudentsView();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string SID;
            SID = dataGridView1[0, dataGridView1.CurrentCell.RowIndex].Value.ToString();

            string sqlstmt = "";
            sqlstmt = "DELETE FROM students WHERE sid = " + SID;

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
                MessageBox.Show("Record is DELETE successfully");

                SetStudentsView(); // To reset the view to represent updated record
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            string sid = "";
            sid = dataGridView1[0, dataGridView1.CurrentCell.RowIndex].Value.ToString();
            frmStudentUpdate frm = new frmStudentUpdate(sid);
            frm.ShowDialog();
        }
    }
}
