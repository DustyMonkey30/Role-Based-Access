using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Role_Based_Access
{
    public partial class Admin : System.Web.UI.Page
    {
        collectionclass cls = new collectionclass();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int regid;
            string qry = "select max(reg_id) from login";
            string maxregid = cls.fn_sclar(qry);
            if (maxregid =="")
            {
                regid = 1;
            }
            else
            {
                regid = Convert.ToInt32(maxregid) + 1;

            }
            string qry1 = $"insert into admin values({regid},'{TextBox1.Text}','{TextBox2.Text}')";
            int rows = cls.Fn_executeNonQuery(qry1);
            if (rows == 1)
            {
                string qry2 = $"insert into login values({regid},'{TextBox3.Text}','{TextBox4.Text}','admin','active')";
                int i = cls.Fn_executeNonQuery(qry2);
                if (i == 1)
                {
                    Label1.Text = "Success";

                }
                else
                {
                    Label1.Text = "Failed";
                }
            }
            else
            {
                Label1.Text = "Failed";

            }
        }
    }
}