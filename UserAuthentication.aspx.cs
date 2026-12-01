using Class_Portfolio.DataSet1TableAdapters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Class_Portfolio
{
    public partial class UserAuthentication : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            // create login authentication code using adapter and data table
            DataTable dt = new DataTable();

            // create an instance of tableAdapter
            studentTableAdapter login = new studentTableAdapter();

            // pull records from datasource using adapter
            dt = login.GetData(Convert.ToInt32(txtRegnumber.Text), txtPassword.Text);

            if(dt.Rows.Count > 0 )
            {
                // matching password and regno found
                //redirect user to dashboard page
                string url = ResolveUrl("~/Dashboard.aspx");
                string script = @"
                var lbl = document.getElementById('" + lblLogin.ClientID + @"');
                lbl.innerHTML= 'Login Successfull. Redirecting to Dashboard shortly...'
                lbl.style.color = 'green';
                lbl.style.fontWeight = 'bold';
                setTimeout(function(){
                window.location.href='" +url+@"';
                }, 3000);
                ";
                ClientScript.RegisterStartupScript(this.GetType(), "redirect", script, true);
                // declare a session for the current user
                Session["name"] = dt.Rows[0]["name"].ToString();
            }
            else
            {
                // password and regno not matching
                // display error message
                string script = @"
                var lbl = document.getElementById('" + lblLogin.ClientID + @"');
                lbl.innerHTML= 'Login Failure. Check Reg. Number and Password'
                lbl.style.color = 'red';
                lbl.style.fontWeight = 'bold';
                ";
                ClientScript.RegisterStartupScript(this.GetType(), "redirect", script, true);
            }
        }
    }
}