using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Role_Based_Access
{
    public partial class TeacherHome : System.Web.UI.Page
    {
        collectionclass cls = new collectionclass();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStudents();
            }
        }

        private void LoadStudents()
        {
            try
            {
                string query = "SELECT u.reg_id, u.name, u.phone FROM users u INNER JOIN login l ON u.reg_id = l.reg_id WHERE l.log_type = 'user' AND l.status = 'active'";
                DataSet ds = cls.Fn_dataset(query);
                GridView1.DataSource = ds.Tables[0];
                GridView1.DataBind();

                if (ds.Tables[0].Rows.Count == 0)
                {
                    Label1.Text = "No students found.";
                }
            }
            catch (Exception ex)
            {
                Label1.Text = "Error: " + ex.Message;
            }
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "AddMarks")
            {
                int studentId = Convert.ToInt32(e.CommandArgument);
                string query = "SELECT name FROM users WHERE reg_id = " + studentId;
                string studentName = cls.fn_sclar(query);

                Panel1.Visible = true;
                Label2.Text = studentId.ToString();
                Label3.Text = studentName;

                LoadExistingMarks(studentId);
            }
        }

        private void LoadExistingMarks(int studentId)
        {
            try
            {
                string query = "SELECT subject1, subject2, total FROM student_marks WHERE reg_id = " + studentId;
                DataSet ds = cls.Fn_dataset(query);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    TextBox1.Text = ds.Tables[0].Rows[0]["subject1"].ToString();
                    TextBox2.Text = ds.Tables[0].Rows[0]["subject2"].ToString();
                    Label4.Text = ds.Tables[0].Rows[0]["total"].ToString();
                }
            }
            catch (Exception)
            {
                // Ignore errors
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            try
            {
                int studentId = Convert.ToInt32(Label2.Text);
                int subject1 = Convert.ToInt32(TextBox1.Text);
                int subject2 = Convert.ToInt32(TextBox2.Text);
                int total = subject1 + subject2;

                string checkQuery = "SELECT COUNT(*) FROM student_marks WHERE reg_id = " + studentId;
                string exists = cls.fn_sclar(checkQuery);

                if (exists == "0")
                {
                    string insertQuery = "INSERT INTO student_marks (reg_id, subject1, subject2, total) VALUES (" + studentId + ", " + subject1 + ", " + subject2 + ", " + total + ")";
                    int result = cls.Fn_executeNonQuery(insertQuery);
                    Label1.Text = result == 1 ? "Marks saved!" : "Failed to save marks.";
                }
                else
                {
                    string updateQuery = "UPDATE student_marks SET subject1 = " + subject1 + ", subject2 = " + subject2 + ", total = " + total + " WHERE reg_id = " + studentId;
                    int result = cls.Fn_executeNonQuery(updateQuery);
                    Label1.Text = result == 1 ? "Marks updated!" : "Failed to update marks.";
                }

                Panel1.Visible = false;
                LoadStudents();
            }
            catch (Exception ex)
            {
                Label1.Text = "Error: " + ex.Message;
            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            Panel1.Visible = false;
            Label1.Text = "";
        }
    }
}