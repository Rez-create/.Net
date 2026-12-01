using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Class_Portfolio
{
    public partial class Pay : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnComputePay_Click(object sender, EventArgs e)
        {
            // declare constants
            const double FA = 40000, PAYE = 0.3, SHA = 0.025, HL = -.015, NSSF = 0.06;

            // declare program variables
            double grossPay=0, netPay=0, overtimePay=0, overtimeHours;

            overtimeHours = Convert.ToDouble(txtOhours.Text);

            if (overtimeHours >= 0 && overtimeHours<= 5)
            {
                overtimePay = overtimeHours * 1500;
            } 
            else if(overtimeHours > 5)
            {
                overtimePay = overtimeHours * 2000;
            }

            //compute gross pay
            grossPay = FA + overtimePay;
            netPay = grossPay-((PAYE*grossPay)+(SHA*grossPay)+(HL*grossPay)+(NSSF*grossPay));

            //display program output
            litFixedAllowance.Text = "Fixed Allowamce\t" + FA;
            litOvertimePay.Text = "Overtime Pay\t" + overtimePay;
            litGrossPay.Text = "Gross pay\t" + grossPay;
            litPaye.Text = "PAYE Amount\t" + PAYE * grossPay;
            litSha.Text = "SHA amount\t" + SHA * grossPay;
            litHousingLevy.Text = "Housing Levy\t" + HL * grossPay;
            litNSSF.Text = "NSSF Amount\t" + NSSF * grossPay;
            litNetPay.Text = "Net Pay\t" + netPay; 
        }
    }
}