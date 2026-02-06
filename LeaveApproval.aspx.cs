using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace HRMS
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["LoginID"] == null || Session["Role"]?.ToString() != "Manager")
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
                BindPendingLeaves();
        }

        private void BindPendingLeaves()
        {
            string cs = ConfigurationManager.ConnectionStrings["DB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_GetPendingLeavesForManager", con))
            {
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvLeaves.DataSource = dt;
                gvLeaves.DataBind();
            }
        }

        protected void gvLeaves_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Approve" || e.CommandName == "Reject")
            {
                int leaveId = Convert.ToInt32(e.CommandArgument);
                string newStatus = e.CommandName == "Approve" ? "Approved" : "Rejected";
                string approvedBy = Session["FullName"]?.ToString() ?? "Manager";

                string cs = ConfigurationManager.ConnectionStrings["DB"].ConnectionString;
                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand("sp_UpdateLeaveStatus", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@LeaveID", leaveId);
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@ApprovedBy", approvedBy);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                BindPendingLeaves();
            }
        }
    }
}