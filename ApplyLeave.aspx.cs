using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace HRMS
{
    public partial class WebForm2 : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["SessionID"] == null)
            {
                Response.Redirect("Login.aspx?logout=1");
                return;
            }

            if (!IsPostBack)
            {
                LoadEmployeeInfo();
            }
        }

        private void LoadEmployeeInfo()
        {
            string sessionId = Session["SessionID"].ToString();
            string cs = ConfigurationManager.ConnectionStrings["DB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("sp_GetEmployeeSessionInfo", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SessionID", sessionId);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    lblEmpID.Text = reader["EmpID"].ToString();
                    lblFullName.Text = reader["FullName"].ToString();
                    Session["LoginID"] = reader["LoginID"];
                }
                else
                {
                    lblError.Text = "Session expired or employee not found.";
                    Session.Clear();
                    Response.Redirect("Login.aspx?logout=1");
                }
            }
        }

        protected void btnApply_Click(object sender, EventArgs e)
        {
            try
            {
                int empId = Convert.ToInt32(lblEmpID.Text);
                DateTime fromDate = Convert.ToDateTime(txtFromDate.Text);
                DateTime toDate = Convert.ToDateTime(txtToDate.Text);
                string reason = txtReason.Text.Trim();

                if (toDate < fromDate)
                {
                    lblError.Text = "To Date cannot be before From Date.";
                    return;
                }

                string cs = ConfigurationManager.ConnectionStrings["DB"].ConnectionString;

                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand("sp_ApplyLeave", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmpID", empId);
                    cmd.Parameters.AddWithValue("@FromDate", fromDate);
                    cmd.Parameters.AddWithValue("@ToDate", toDate);
                    cmd.Parameters.AddWithValue("@Reason", reason);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                lblMsg.Text = "Leave request submitted successfully.";
                lblError.Text = "";
                txtFromDate.Text = "";
                txtToDate.Text = "";
                txtReason.Text = "";
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
                lblMsg.Text = "";
            }
        }
    }
}
