using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Class_Portfolio
{
    public partial class second : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        protected void btnCompute_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(basicPay.Text))
            {
                lblError.Text = "Please provide basic pay";
                lblError.ForeColor = System.Drawing.Color.Red;
                return;
            }
            else if (string.IsNullOrEmpty(comAllowance.Text))
            {
                lblError.Text = "Please provide commutter allowance";
                lblError.ForeColor = System.Drawing.Color.Red;
                return;
            }
            else if (string.IsNullOrEmpty(houseAllowance.Text))
            {
                lblError.Text = "Please provide house allowance";
                lblError.ForeColor = System.Drawing.Color.Red;
                return;
            }
            else
            { 
                //declare variables
                double bpay, callowance, hallowance, gpay, npay;
                bpay = Convert.ToSingle(basicPay.Text);
                callowance = Convert.ToSingle(comAllowance.Text);
                hallowance = Convert.ToSingle(houseAllowance.Text);

                // compute      
                gpay = bpay + callowance + hallowance;
                npay = 0.8 * gpay;

                // display outputs
                lblgrossPay.Text = "Your Gross pay is\t" + gpay;
                lblnetPay.Text = "Your Net pay is\t" + npay;
                lblError.Visible = false;
            }
        }
    }
}