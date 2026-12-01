using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Class_Portfolio
{
    public partial class ViewStudents : System.Web.UI.Page
    {
        SqlCommand cmd;
        protected void Page_Load(object sender, EventArgs e)
        {
            // sql statement to execute
            string sql = "SELECT * from student";

            SqlConnection con = new SqlConnection(@"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename = C:\Users\Students\Desktop\ClassPortfolio1\Class_Portfolio\App_Data\cuea.mdf; Integrated Security = True");

            // open database connection
            con.Open();

            //set up command
            cmd = new SqlCommand(sql, con);

            // create object of type SQLReader
            SqlDataReader dr = cmd.ExecuteReader();

            // pull record and display them on gridview using data reader
            while (dr.Read()) 
            {
                gvViewStudents.DataSource = dr;
                gvViewStudents.DataBind();
            
            }
            con.Close();
        }
    }
}