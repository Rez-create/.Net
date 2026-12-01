using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace Class_Portfolio
{
    public partial class student : System.Web.UI.Page
    {

        SqlCommand cmd; //can be accessed by all events in this page

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //declare local variables
            int regno = Convert.ToInt32(txtRegno.Text);
            string name = txtStdName.Text;
            string email = txtStdEmail.Text;
            string gender = rblGender.SelectedItem.Text;
            string mobile = txtMobilenum.Text;
            string password = txtPassword.Text;

            //Declare sql statement to be executed
            string sql = "INSERT INTO student(Regno,Name,Email,Gender,mobile,password) values('" + regno + "', '" + name + "', '" +email+"', '" + gender + "', '" + mobile + "', '" + password + "')";

            // create a new instance of SqlConnection
            SqlConnection con = new SqlConnection(@"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = C:\Users\Students\Desktop\ClassPortfolio1\Class_Portfolio\App_Data\cuea.mdf; Integrated Security = True");

            // open database connection
            con.Open();

            // associate sql statement with command object
            cmd = new SqlCommand(sql, con);







            //execute the query
            cmd.ExecuteNonQuery();
            lblSave.Text = "Record saved successfully in the database";
            lblSave.ForeColor = System.Drawing.Color.Green;

            // close database connection
            con.Close();

        }
    }
}