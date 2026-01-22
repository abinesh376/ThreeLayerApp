using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;


namespace BLL
{
    public class InsertCls
    {

        ConCls objdal = new ConCls();
        public int Insert_Fn(string na,int age,string addr,string photo,string una,string pwd)
        {
            string s = "insert  into tab1 values('" + na + "','" + age + "','" + addr + "','" + photo + "','" + una + "','" + pwd + "')";
            int i = objdal.Fn_Nonquery(s);
            return i;
        }
    }
}
