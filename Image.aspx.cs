using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Class_Portfolio
{
    public partial class image : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            if (imgPic.ImageUrl == "~/images/1.jpg")
            {
                imgPic.ImageUrl="~/images/2.jpg";
                return;
            }
            if (imgPic.ImageUrl == "~/images/2.jpg")
            {
                imgPic.ImageUrl = "~/images/3.jpg";
                return;
            }
            if (imgPic.ImageUrl == "~/images/3.jpg")
            {
                imgPic.ImageUrl = "~/images/4.jpg";
                return;
            }
            if (imgPic.ImageUrl == "~/images/4.jpg")
            {
                imgPic.ImageUrl = "~/images/1.jpg";
                return;
            }
        }

        protected void btnPrevious_Click(object sender, EventArgs e)
        {
            if (imgPic.ImageUrl == "~/images/4.jpg")
            {
                imgPic.ImageUrl = "~/images/3.jpg";
                return;
            }
            if (imgPic.ImageUrl == "~/images/3.jpg")
            {
                imgPic.ImageUrl = "~/images/2.jpg";
                return;
            }
            if (imgPic.ImageUrl == "~/images/2.jpg")
            {
                imgPic.ImageUrl = "~/images/1.jpg";
                return;
            }
            if (imgPic.ImageUrl == "~/images/1.jpg")
            {
                imgPic.ImageUrl = "~/images/4.jpg";
                return;
            }
        }
    }
}