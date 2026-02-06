using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS
{
    public partial class LeaveStatus : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Only employees/managers should see this
            if (Session["LoginID"] == null)
                Response.Redirect("Login.aspx");
                
            if (!IsPostBack)
                BindPendingLeaves();
        }

        private void BindPendingLeaves()
        {
            int loginId = Convert.ToInt32(Session["LoginID"]);
            string cs = ConfigurationManager.ConnectionStrings["DB"].ConnectionString;
            using (var con = new SqlConnection(cs))
            using (var cmd = new SqlCommand("sp_GetLeavesByEmp", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LoginID", loginId);
                con.Open();
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);

                gvLeaves.DataSource = dt;
                gvLeaves.DataBind();
            }
        }


        protected void gvLeaves_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Approve" && e.CommandName != "Reject")
                return;

            int leaveId = Convert.ToInt32(e.CommandArgument);
            string status = e.CommandName == "Approve" ? "Approved" : "Rejected";

            string cs = ConfigurationManager.ConnectionStrings["DB"].ConnectionString;
            using (var con = new SqlConnection(cs))
            using (var cmd = new SqlCommand("sp_UpdateLeaveStatus", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LeaveID", leaveId);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@ApprovedBy", Session["FullName"]?.ToString() ?? "Manager");
                con.Open();
                cmd.ExecuteNonQuery();
            }

            BindPendingLeaves();
        }
    }
}
