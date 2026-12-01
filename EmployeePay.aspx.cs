using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Class_Portfolio
{
    public partial class EmployeePay : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnEmployeePay_Click(object sender, EventArgs e)
        {
            double basic, housing, transport, gross;
            string jTitle = ddlJobTitle.SelectedItem.ToString();
            switch(jTitle)
            {
                case "Engineer":
                    basic = 150000;
                    housing = 100000;
                    transport = 80000;
                    break;
                case "Database Admin":
                    basic = 1000000;
                    housing = 200000;
                    transport = 150000;
                    break;
                case "Intern":
                    basic = 10000;
                    housing = 0;
                    transport = 0;
                    break;
                default:
                    basic = 0;
                    housing = 0;
                    transport= 0;
                    break;
            }
            //compute gross pay
            gross = basic + housing + transport;

            //display output
            lblBasic.Text = "Basic Pay:\t" + basic.ToString();
            lblHousing.Text = "Housing Allowance:\t" + housing.ToString();
            lblTransport.Text = "Transport allowance\t" + transport.ToString();
            lblGross.Text = "Gross Pay:\t" + gross.ToString();
        }
    }
}