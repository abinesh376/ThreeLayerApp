using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using System.Data;
using System.Data.SqlClient;

namespace BLL
{
    public class ProfileViewCls
    {
        ConCls objdal = new ConCls();

        public SqlDataReader Fn_DataReader(int id)
        {
            string sel = "select Name,Age,Address,Photo from tab1 where Id = '" + id + "'";
            SqlDataReader dr= objdal.Fn_Reader(sel);
            return dr;



        }

        public DataSet Fn_GetData_dataset(int id)
        {
            string sel = "select Name,Age,Address,Photo from tab1 where Id = '" + id + "'";
            DataSet ds = objdal.Fn_dataSet(sel);
            return ds;

        }
    }
}
