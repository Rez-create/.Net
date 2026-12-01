using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Class_Portfolio
{
    public partial class RadioButtonList : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedChoice = " ";
            if(rblPayment.SelectedItem!=null)
            {
                selectedChoice = rblPayment.SelectedItem.Text;
            }

            // displaye selected choice
            lblPayment.Text = "Selected mode of payment is\t" + selectedChoice;
        }
    }
}