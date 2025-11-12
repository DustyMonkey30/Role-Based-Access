using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace Role_Based_Access
{
    public class collectionclass
    {
        SqlConnection con;
        SqlCommand cmd;

        public collectionclass()
        {
            con = new SqlConnection(@"server=DUSTY-MONKEY30\SQLEXPRESS;database = Role_Based; integrated security = true");

        }

        public void fn_connectionclosed()
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }

        public int Fn_executeNonQuery(string qry)

        {
            fn_connectionclosed();
            cmd = new SqlCommand(qry, con);
            con.Open();
            int i = cmd.ExecuteNonQuery();
            con.Close();
            return i;

        }

        public string fn_sclar(string qry)
        {
            fn_connectionclosed();
            cmd = new SqlCommand(qry, con);
            con.Open();
            string res = cmd.ExecuteScalar().ToString();
            con.Close();
            return res;
        }

        public SqlDataReader Fn_datareader(string qry)
        {
            fn_connectionclosed();
            cmd = new SqlCommand(qry, con);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            return dr;
        }

        public DataSet Fn_dataset(string qry)
        {
            fn_connectionclosed();
            SqlDataAdapter dr = new SqlDataAdapter(qry, con);
            DataSet ds = new DataSet();
            dr.Fill(ds);
            return ds;
        }


    }
}