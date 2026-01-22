using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLL;

namespace ThreeLayerApp
{
    
    public partial class WebForm1 : System.Web.UI.Page
    {
        InsertCls obj = new InsertCls();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string s = "~/photo/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(s));

            
            int i = obj.Insert_Fn(TextBox1.Text,Convert.ToInt32(TextBox2.Text), TextBox3.Text, s, TextBox4.Text, TextBox5.Text);

            if (i==1)
                {
                    Label7.Text = "inserted";
                }
        }
    }
}