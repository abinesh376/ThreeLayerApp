using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BLL
{
    public class LoginCls
    {
        ConCls objdal = new ConCls();

        public string GetCountId(string una,string pwd)
        {
            string str = "select count(Id) from tab1 where Username ='" + una + "' and Password='" + pwd + "'";
            string  cid = objdal.Fn_scalar(str);
            return cid;
        }

        public string GetId(string una,string pwd)
        {
            string str1 = "select Id from tab1 where Username ='" + una + "' and Password='" + pwd + "'";
            string cid1 = objdal.Fn_scalar(str1);
            return cid1;
        }



    }
}
