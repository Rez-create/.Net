using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Class_Portfolio
{
    public partial class grading : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnComputeGrade_Click(object sender, EventArgs e)
        {
            // declare variables
            double cat, attendance, project, exam, final;
            char grade=' ';

            cat = Convert.ToDouble(txtCat.Text);
            attendance = Convert.ToDouble(txtAttendance.Text);
            project = Convert.ToDouble(txtProject.Text);
            exam = Convert.ToDouble(txtExam.Text);

            final = cat + attendance + project + exam;

            if(final < 0 || final > 100)
            {
                return;
            }
            else
            {
                if (final >= 70 && final <= 100)
                    grade = 'A';
                if (final >= 60 && final <= 69)
                    grade = 'B';
                if (final >= 50 && final <= 59)
                    grade = 'C';
                if (final >= 40 && final <= 49)
                    grade = 'D';
                if (final >= 0 && final <= 39)
                    grade = 'F';
            }
            litOutput.Text = "The final score is\t" + final + "\tGrade\t" + grade;
        }
    }
}
