using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Class_Portfolio
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text=="Admin" && txtPassword.Text=="12345")
            {
                //redirect the user to the dashboard
                Response.Redirect("~/Dashboard.aspx");
            }
            {
                //give the user error message
                lblLogin.Text = "Invalid Login credentials";
                lblLogin.ForeColor = System.Drawing.Color.Red;
                return; // stops the entire login operation
            }
        }
    }
}