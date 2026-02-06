using System;
using System.Configuration;
using System.Data.SqlClient;

namespace HRMS
{
    public partial class LeaveApply : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["LoginID"] == null) Response.Redirect("Login.aspx");
        }

        protected void btnApply_Click(object sender, EventArgs e)
        {
            // 1. Look up the real EmpID
            int loginId = Convert.ToInt32(Session["LoginID"]);
            int empId;

            using (var con0 = new SqlConnection(ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            using (var cmd0 = new SqlCommand("SELECT EmpID FROM EmployeeProfile WHERE LoginID = @LoginID", con0))
            {
                cmd0.Parameters.AddWithValue("@LoginID", loginId);
                con0.Open();
                var result = cmd0.ExecuteScalar();
                if (result == null)
                {
                    lblMsg.Text = "Employee profile not found.";
                    return;
                }
                empId = Convert.ToInt32(result);
            }

            // 2. Call stored proc with the correct EmpID
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["DB"].ConnectionString))
            using (var cmd = new SqlCommand("sp_ApplyLeave", con))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpID", empId);
                cmd.Parameters.AddWithValue("@FromDate", txtFrom.Text);
                cmd.Parameters.AddWithValue("@ToDate", txtTo.Text);
                cmd.Parameters.AddWithValue("@Reason", txtReason.Text);
                con.Open();
                cmd.ExecuteNonQuery();
                lblMsg.Text = "Leave Applied Successfully!";
            }
        }

    }
}