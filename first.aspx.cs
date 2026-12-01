using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Class_Portfolio
{
    public partial class first : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnFullName_Click(object sender, EventArgs e)
        {
            // declare variables
            string fname, mname, lname, fullname;

            // assigning variables values
            fname = txtFName.Text;
            mname = txtMName.Text;
            lname = txtLName.Text;
            // get fullname
            fullname = fname + "\t" + mname + "\t" + lname;

            //to display the full name
            lblResult.Text = "My full name is\t" + fullname;
        }
    }
}