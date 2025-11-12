using System;
using System.Data;
using System.Web.UI;

namespace Role_Based_Access
{
    public partial class HomepageUser : System.Web.UI.Page
    {
        collectionclass cls = new collectionclass();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int studentId = GetStudentId();
                if (studentId > 0)
                {
                    LoadStudentDetails(studentId);
                    LoadStudentMarks(studentId);
                }
                else
                {
                    lblMessage.Text = "Please login to view your details.";
                }
            }
        }

        private int GetStudentId()
        {
            // Check Session
            if (Session["StudentId"] != null)
            {
                return Convert.ToInt32(Session["StudentId"]);
            }

            // Check Query String
            if (Request.QueryString["id"] != null)
            {
                return Convert.ToInt32(Request.QueryString["id"]);
            }

            // Check RegId session
            if (Session["RegId"] != null)
            {
                return Convert.ToInt32(Session["RegId"]);
            }

            return 0;
        }

        private void LoadStudentDetails(int studentId)
        {
            try
            {
                // Check if age column exists
                string checkAgeColumn = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'users' AND COLUMN_NAME = 'age'";
                string hasAgeColumn = cls.fn_sclar(checkAgeColumn);

                string query;
                if (hasAgeColumn == "1")
                {
                    query = "SELECT name, age FROM users WHERE reg_id = " + studentId;
                }
                else
                {
                    query = "SELECT name, phone FROM users WHERE reg_id = " + studentId;
                }

                DataSet ds = cls.Fn_dataset(query);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0];

                    // Display name
                    lblName.Text = row["name"].ToString();

                    // Handle age display
                    if (hasAgeColumn == "1" && row["age"] != DBNull.Value)
                    {
                        lblAge.Text = row["age"].ToString() + " years";
                    }
                    else if (row.Table.Columns.Contains("phone"))
                    {
                        // If no age column, try to use phone field as age
                        CalculateAgeFromPhone(row["phone"].ToString());
                    }
                    else
                    {
                        lblAge.Text = "Not specified";
                    }
                }
                else
                {
                    lblMessage.Text = "Student details not found.";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading student details: " + ex.Message;
            }
        }

        private void CalculateAgeFromPhone(string phone)
        {
            try
            {
                if (!string.IsNullOrEmpty(phone) && int.TryParse(phone, out int age) && age > 5 && age < 100)
                {
                    lblAge.Text = age.ToString() + " years";
                }
                else
                {
                    lblAge.Text = "Not specified";
                }
            }
            catch
            {
                lblAge.Text = "Not specified";
            }
        }

        private void LoadStudentMarks(int studentId)
        {
            try
            {
                string query = "SELECT subject1, subject2 FROM student_marks WHERE reg_id = " + studentId;
                DataSet ds = cls.Fn_dataset(query);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    gvMarks.DataSource = ds.Tables[0];
                    gvMarks.DataBind();
                    lblMessage.Text = "";
                }
                else
                {
                    gvMarks.DataSource = null;
                    gvMarks.DataBind();
                    lblMessage.Text = "No marks have been entered for you yet.";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading marks: " + ex.Message;
            }
        }
    }
}