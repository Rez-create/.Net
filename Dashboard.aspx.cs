using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Class_Portfolio.DataSet1TableAdapters;

namespace Class_Portfolio
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["regno"]!=null)
            {
                lblWelcome.Text = "Welcome\t" + Session["regno"].ToString() + "\t to your dashboard";
            }
            else
            {
                Response.Redirect("~/UserAuthentication.aspx");
            }
        }
        protected void ProfileInformation()
        {
            //create an instance of DataTable
            DataTable dt = new DataTable();
            student1TableAdapter viewstudents = new student1TableAdapter();
            dt = viewstudents.GetData(Convert.ToInt32(Session["regno"]));
            if (dt.Rows.Count > 0) 
            { 
                lblRegno.Text = "Regno:\t" + dt.Rows[0]["Regno"].ToString();
                lblName.Text = "Name:\t" + dt.Rows[0]["Name"].ToString();
                lblEmail.Text = "Email:\t" + dt.Rows[0]["Email"].ToString();
                lblMobile.Text = "Mobile number:\t" + dt.Rows[0]["mobile"].ToString();
                lblGender.Text = "Gender:\t" + dt.Rows[0]["Gender"].ToString();
                lblPassword.Text = "Password:\t" + dt.Rows[0]["password"].ToString();
            }
        }

        protected void lbLogin_Click(object sender, EventArgs e)
        {
            // call profile info
            ProfileInformation();
        }
    }
}