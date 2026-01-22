using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

using BLL;

namespace ThreeLayerApp
{
    public partial class Userhome : System.Web.UI.Page
    {
        ProfileViewCls obj = new ProfileViewCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            int uid = Convert.ToInt32(Session["uid"]);
            SqlDataReader dr = obj.Fn_DataReader(uid);

            while(dr.Read())
            {
                Label5.Text = dr["Name"].ToString();
                Label6.Text = dr["Age"].ToString();
                Label7.Text = dr["Address"].ToString();
                Image1.ImageUrl = dr["Photo"].ToString();

            }
            DataSet ds = obj.Fn_GetData_dataset(uid);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }
    }
}