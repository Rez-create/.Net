using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Class_Portfolio
{
    public partial class Loops : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnForLoop_Click(object sender, EventArgs e)
        {
            //clear the list box1                                    
            lstNumbers.Items.Clear();

            //declare variables
            int i, count=0, sum = 0;
            double avg = 0;
            for(i = 0; i <= 50;i++)
            {
                if(i%2==0)
                {
                    lstNumbers.Items.Add("No:\t"+ (count+1)+ "\t\t\t" + i.ToString());
                    count += 1;
                    sum += i;
                }
            }
            //compute average of even numbers
            avg = sum / count;
            lstNumbers.Items.Add("Total even numbers:\t" + count.ToString());
            lstNumbers.Items.Add("Sum of even numbers:\t" + sum.ToString());
            lstNumbers.Items.Add("Average of even numbers:\t" + avg.ToString());
        }

        protected void btnWhileLoop_Click(object sender, EventArgs e)
        {
            //clear the list box1                                    
            lstNumbers.Items.Clear();

            //declare variables
            int i=0, count = 0, sum = 0;
            double avg = 0;
            while (i <= 50)
            {
                if (i % 2 == 0)
                {
                    lstNumbers.Items.Add("No:\t" + (count + 1) + "\t\t\t" + i.ToString());
                    count += 1;
                    sum += i;
                }
                i++;
            }
            //compute average of even numbers
            avg = sum / count;
            lstNumbers.Items.Add("Total even numbers:\t" + count.ToString());
            lstNumbers.Items.Add("Sum of even numbers:\t" + sum.ToString());
            lstNumbers.Items.Add("Average of even numbers:\t" + avg.ToString());
        }

        protected void btnDoWhileLoop_Click(object sender, EventArgs e)
        {
            //clear the list box1                                    
            lstNumbers.Items.Clear();

            //declare variables
            int i = 0, count = 0, sum = 0;
            double avg = 0;
            do
            {
                if (i % 2 == 0)
                {
                    lstNumbers.Items.Add("No:\t" + (count + 1) + "\t\t\t" + i.ToString());
                    count += 1;
                    sum += i;
                }
                i++;
            } while (i <= 50);
            //compute average of even numbers
            avg = sum / count;
            lstNumbers.Items.Add("Total even numbers:\t" + count.ToString());
            lstNumbers.Items.Add("Sum of even numbers:\t" + sum.ToString());
            lstNumbers.Items.Add("Average of even numbers:\t" + avg.ToString());
        }
    }
}