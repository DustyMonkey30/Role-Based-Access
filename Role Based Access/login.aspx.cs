using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace Role_Based_Access
{
    public partial class login : System.Web.UI.Page
    {
        collectionclass cls = new collectionclass();
        protected void Page_Load(object sender, EventArgs e)
        {


        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string qry = $"select count(log_id) from login where username='{TextBox1.Text}' and password='{TextBox2.Text}'";
            string cnt = cls.fn_sclar(qry);
            if (cnt == "1")
            {
                string qry1 = $"select * from login where username='{TextBox1.Text}' and password='{TextBox2.Text}'";
                SqlDataReader dr = cls.Fn_datareader(qry1);
                string regid = "";
                string logtype = "";
                string status = "";
                while (dr.Read())
                {
                    regid = dr["reg_id"].ToString();
                    logtype = dr["log_type"].ToString();
                    status = dr["status"].ToString();
                }
                if (logtype == "admin")
                {
                    Session["reg_id"] = regid;
                    Response.Redirect("TeacherHome.aspx");
                }
                else if (logtype == "user")
                {
                    if (status == "active")
                    {
                        Session["reg_id"] = regid;
                        Response.Redirect("UserHome.aspx");
                    }
                    else
                    {
                        Label1.Text = "User Inactive";
                    }
                }
                   
            }
            else
            {
                Label1.Text = "Failed";
            }
        }
    }
}