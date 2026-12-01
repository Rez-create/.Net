using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Class_Portfolio
{
    public partial class CheckBoxList : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void cblKnow_SelectedIndexChanged(object sender, EventArgs e)
        {
            //clear items from the list box
            lstKnow.Items.Clear();
            // loop throgh selected item
            foreach(ListItem item in cblKnow.Items)
            {
                if(item.Selected)// user has selected item
                {
                    //add item to listbox
                    lstKnow.Items.Add(item.ToString());
                }
            }

            // display total items on list box
            lblCount.Text = "Total items added\t" + lstKnow.Items.Count;
        }
    }
}