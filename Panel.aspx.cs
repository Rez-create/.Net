using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Class_Portfolio
{
    public partial class Panel : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // show login panel and registration panel
            pnlLogin.Visible = true;
            pnlRegistration.Visible = false;
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            // show registration panel and hide login panel
            pnlRegistration.Visible = true;
            pnlLogin.Visible=false;

        }
    }
}