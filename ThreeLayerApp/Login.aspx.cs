using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLL;

namespace ThreeLayerApp
{
    public partial class Login : System.Web.UI.Page
    {
        LoginCls ob = new LoginCls();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {

            string cid = ob.GetCountId(TextBox1.Text, TextBox2.Text);

            if(cid =="1")
            {
                string id = ob.GetId(TextBox1.Text, TextBox2.Text);
                Session["uid"] = id;
                Response.Redirect("UserProfile.aspx");
            }
            else
            {
                Response.Redirect("invalid");
            }


        }
    }
}