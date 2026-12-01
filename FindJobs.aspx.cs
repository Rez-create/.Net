using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Class_Portfolio
{
    public partial class FindJobs : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string jCategory=DDLCategory.SelectedItem.ToString();
            string jLoaction=DDLLocation.SelectedItem.ToString();
            string jType=DDLType.SelectedItem.ToString();
            string result=" ";
            bool find=false;

            if(jCategory=="Accounting" && jLoaction=="Mombasa" && jType=="Contract")
            {
                result = "Company:\t Blue Fish \t Salary:\t 200,000";
                find = true;
            }
            else if (jCategory == "IT" && jLoaction == "" && jType == "Contract")
            {
                result = "Company:\t Safaricom \t Salary:\t 200,000";
                find = true;
            }
            else if (jCategory == "Accounting" && jLoaction == "Nairobi" && jType == "Full Time")
            {
                result = "Company:\t Pwc \t Salary:\t 350,000";
                find = true;
            }
            else
            {
                result = "Search operation did not yield any results";
                find= false;
            }
            if (find == true)
            {
                lblJobs.ForeColor = System.Drawing.Color.Green;
                lblJobs.Text = result;
            }
            else
            { 
                lblJobs.ForeColor=System.Drawing.Color.Red;
                lblJobs.Text=result;
            }

            //display output
            lblJobs.Text = result;
        }
    }
}